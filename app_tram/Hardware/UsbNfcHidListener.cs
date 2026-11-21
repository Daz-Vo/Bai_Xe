using System;
using System.Text;
using System.Windows.Forms;

namespace app_tram.Hardware;

/// <summary>
/// Bộ lắng nghe và nhận diện tín hiệu quẹt thẻ NFC/RFID từ đầu đọc USB (dạng giả lập bàn phím USB HID).
/// Tự động bắt chuỗi số (ví dụ: "3201163713") được gửi từ đầu đọc USB và phát sự kiện OnTheQuet,
/// đồng thời nuốt phím Enter kết thúc từ đầu đọc để không bị kích hoạt nhầm nút Chụp ảnh hay đóng Form.
/// </summary>
public sealed class UsbNfcHidListener : IMessageFilter, IDisposable
{
    private static readonly Lazy<UsbNfcHidListener> _lazyInstance = new(() => new UsbNfcHidListener());
    public static UsbNfcHidListener Instance => _lazyInstance.Value;

    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_CHAR = 0x0102;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    private readonly StringBuilder _buffer = new();
    private DateTime _lastCharTime = DateTime.MinValue;
    private DateTime _lastCardScannedTime = DateTime.MinValue;
    private bool _dangTrongDotTruyenNfc = false;
    private readonly System.Windows.Forms.Timer _flushTimer;
    private readonly object _lock = new();
    private bool _isListening = false;

    /// <summary>
    /// Khoảng cách tối đa giữa 2 ký tự liên tiếp để được xem là cùng một đợt truyền từ máy đọc thẻ (ms).
    /// Đặt 400ms để đảm bảo ngay cả khi máy tính đang bận xử lý AI vẫn không bị rớt ký tự.
    /// </summary>
    private const double MAX_CHAR_INTERVAL_MS = 400.0;

    /// <summary>
    /// Độ dài tối thiểu của mã thẻ NFC/RFID hợp lệ (thường từ 8-12 số, ví dụ "3201163713" có 10 số).
    /// </summary>
    private const int MIN_CARD_LENGTH = 6;

    /// <summary>
    /// Sự kiện phát ra khi nhận diện thành công mã thẻ từ đầu đọc USB HID.
    /// </summary>
    public event Action<string>? OnTheQuet;

    private UsbNfcHidListener()
    {
        _flushTimer = new System.Windows.Forms.Timer
        {
            Interval = 100 // 100ms không có ký tự mới -> kiểm tra và chốt mã thẻ nếu đầu đọc không gửi Enter
        };
        _flushTimer.Tick += FlushTimer_Tick;
    }

    /// <summary>
    /// Bắt đầu lắng nghe thông điệp bàn phím toàn cục ứng dụng.
    /// </summary>
    public void BatDau()
    {
        if (!_isListening)
        {
            Application.AddMessageFilter(this);
            _isListening = true;
        }
    }

    /// <summary>
    /// Ngừng lắng nghe.
    /// </summary>
    public void Dung()
    {
        if (_isListening)
        {
            Application.RemoveMessageFilter(this);
            _isListening = false;
            _flushTimer.Stop();
            lock (_lock)
            {
                _buffer.Clear();
                _lastCharTime = DateTime.MinValue;
                _dangTrongDotTruyenNfc = false;
            }
        }
    }

    public bool PreFilterMessage(ref Message m)
    {
        // 1. Nuốt các thông điệp WM_CHAR / WM_KEYUP thừa trong đợt truyền từ đầu đọc thẻ
        if (m.Msg == WM_CHAR)
        {
            if (_dangTrongDotTruyenNfc || (DateTime.UtcNow - _lastCardScannedTime).TotalMilliseconds < 350)
            {
                return true;
            }
            return false;
        }

        if (m.Msg == WM_KEYUP || m.Msg == WM_SYSKEYUP)
        {
            if (_dangTrongDotTruyenNfc || (DateTime.UtcNow - _lastCardScannedTime).TotalMilliseconds < 350)
            {
                return true;
            }
            return false;
        }

        if (m.Msg != WM_KEYDOWN && m.Msg != WM_SYSKEYDOWN)
            return false;

        Keys keyCode = (Keys)(long)m.WParam & Keys.KeyCode;
        DateTime now = DateTime.UtcNow;

        // 2. Kiểm tra phím kết thúc (Enter, Return, Tab, LF)
        if (keyCode == Keys.Enter || keyCode == Keys.Return || keyCode == Keys.Tab || (int)keyCode == 10)
        {
            string? maThe = null;
            lock (_lock)
            {
                _flushTimer.Stop();
                _dangTrongDotTruyenNfc = false;
                double elapsed = (now - _lastCharTime).TotalMilliseconds;
                if (_buffer.Length >= MIN_CARD_LENGTH && elapsed < 800)
                {
                    maThe = _buffer.ToString().Trim();
                    _lastCardScannedTime = now;
                }
                _buffer.Clear();
                _lastCharTime = DateTime.MinValue;
            }

            if (!string.IsNullOrEmpty(maThe))
            {
                KichHoatSuKien(maThe);
                return true; // NUỐT HOÀN TOÀN phím Enter từ đầu đọc USB để không kích hoạt nút Chụp ảnh hay đóng Form!
            }

            // Nếu vừa mới quẹt thẻ xong (< 500ms) mà có phím Enter/LF gửi tới, nuốt luôn
            if ((now - _lastCardScannedTime).TotalMilliseconds < 500)
            {
                return true;
            }

            return false; // Phím Enter do con người gõ bình thường
        }

        // 3. Chuyển đổi mã phím thành ký tự số/chữ (hỗ trợ cả phím hàng trên, phím NumPad kể cả khi NumLock TẮT)
        char c = LayKyTuTuKeyCode(keyCode);
        if (c != '\0')
        {
            bool nuotPhim = false;
            lock (_lock)
            {
                double interval = (now - _lastCharTime).TotalMilliseconds;
                if (interval > MAX_CHAR_INTERVAL_MS)
                {
                    // Quá khoảng cách thời gian -> Bắt đầu dãy số mới
                    _buffer.Clear();
                    _dangTrongDotTruyenNfc = false;
                }
                else
                {
                    // Ký tự liên tiếp nhanh -> Xác định là đầu đọc USB đang bơm dữ liệu
                    _dangTrongDotTruyenNfc = true;
                    nuotPhim = true;
                }

                _buffer.Append(c);
                _lastCharTime = now;

                _flushTimer.Stop();
                _flushTimer.Start();
            }

            // Nuốt phím số từ ký tự thứ 2 trở đi để tránh văng vào màn hình
            if (nuotPhim)
            {
                return true;
            }
        }
        else
        {
            // Nếu bấm phím không phải số/chữ mà cách xa đợt quẹt thẻ thì xóa buffer
            if (keyCode != Keys.ShiftKey && keyCode != Keys.ControlKey && keyCode != Keys.Menu && keyCode != Keys.Capital)
            {
                lock (_lock)
                {
                    if ((now - _lastCharTime).TotalMilliseconds > 150)
                    {
                        _buffer.Clear();
                        _dangTrongDotTruyenNfc = false;
                    }
                }
            }
        }

        return false;
    }

    private void FlushTimer_Tick(object? sender, EventArgs e)
    {
        _flushTimer.Stop();
        string? maThe = null;
        DateTime now = DateTime.UtcNow;
        lock (_lock)
        {
            _dangTrongDotTruyenNfc = false;
            if (_buffer.Length >= MIN_CARD_LENGTH)
            {
                maThe = _buffer.ToString().Trim();
                _lastCardScannedTime = now;
            }
            _buffer.Clear();
            _lastCharTime = DateTime.MinValue;
        }

        if (!string.IsNullOrEmpty(maThe))
        {
            KichHoatSuKien(maThe);
        }
    }

    private void KichHoatSuKien(string maThe)
    {
        try
        {
            OnTheQuet?.Invoke(maThe);
        }
        catch { }
    }

    /// <summary>
    /// Chuyển đổi toàn diện các phím số kể cả bàn phím số (NumPad) khi NumLock BẬT hoặc TẮT.
    /// </summary>
    private static char LayKyTuTuKeyCode(Keys keyCode)
    {
        // 1. Phím số hàng trên (D0 - D9)
        if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
            return (char)('0' + (keyCode - Keys.D0));

        // 2. Phím số NumPad khi NumLock BẬT
        if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
            return (char)('0' + (keyCode - Keys.NumPad0));

        // 3. Phím số NumPad khi NumLock TẮT (Insert, End, Down, PageDown, Left, Clear, Right, Home, Up, PageUp)
        switch (keyCode)
        {
            case Keys.Insert: return '0';
            case Keys.End: return '1';
            case Keys.Down: return '2';
            case Keys.PageDown: return '3'; // Keys.Next
            case Keys.Left: return '4';
            case Keys.Clear: return '5';
            case Keys.Right: return '6';
            case Keys.Home: return '7';
            case Keys.Up: return '8';
            case Keys.PageUp: return '9'; // Keys.Prior
        }

        // 4. Ký tự chữ Hex (A - F)
        if (keyCode >= Keys.A && keyCode <= Keys.F)
            return (char)('A' + (keyCode - Keys.A));

        return '\0';
    }

    public void Dispose()
    {
        Dung();
        _flushTimer.Dispose();
    }
}
