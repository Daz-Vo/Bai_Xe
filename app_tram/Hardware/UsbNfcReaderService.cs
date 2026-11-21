using System;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace app_tram.Hardware;

/// <summary>
/// Quản lý giao tiếp với module đọc thẻ RFID/NFC kết nối qua cổng USB COM (Serial Port).
/// Tự động lắng nghe và trích xuất mã thẻ (UID) khi người dùng quẹt thẻ.
/// </summary>
public class UsbNfcReaderService : IDisposable
{
    private SerialPort? _serialPort;
    private readonly StringBuilder _buffer = new();
    private readonly object _lock = new();
    private System.Threading.Timer? _timerTuDongDoc;

    /// <summary>
    /// Sự kiện phát ra khi nhận diện được một mã thẻ quẹt từ cổng USB COM.
    /// Tham số string: Mã thẻ (UID) đã chuẩn hóa.
    /// </summary>
    public event Action<string>? OnTheQuet;

    /// <summary>
    /// Tên cổng USB COM đang được kết nối (ví dụ: "COM3").
    /// </summary>
    public string CongHienTai { get; private set; } = string.Empty;

    /// <summary>
    /// Trạng thái cổng nối tiếp có đang mở và sẵn sàng hay không.
    /// </summary>
    public bool DangKetNoi => _serialPort != null && _serialPort.IsOpen;

    /// <summary>
    /// Lấy danh sách toàn bộ các cổng USB COM đang kết nối với máy tính.
    /// </summary>
    public static string[] LayDanhSachCongCom()
    {
        try
        {
            return SerialPort.GetPortNames().Distinct().OrderBy(p => p).ToArray();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    /// <summary>
    /// Bắt đầu kết nối và lắng nghe dữ liệu quẹt thẻ từ cổng USB COM chỉ định.
    /// </summary>
    public bool BatDauDoc(string tenCong, int baudRate = 9600)
    {
        DungDoc();

        if (string.IsNullOrWhiteSpace(tenCong)) return false;

        try
        {
            _serialPort = new SerialPort(tenCong.Trim(), baudRate, Parity.None, 8, StopBits.One)
            {
                ReadTimeout = 1000,
                WriteTimeout = 1000,
                DtrEnable = true,
                RtsEnable = true
            };

            _serialPort.DataReceived += SerialPort_DataReceived;
            _serialPort.Open();

            CongHienTai = tenCong.Trim();
            return true;
        }
        catch
        {
            DungDoc();
            return false;
        }
    }

    /// <summary>
    /// Ngắt kết nối và giải phóng cổng USB COM.
    /// </summary>
    public void DungDoc()
    {
        try
        {
            if (_serialPort != null)
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                if (_serialPort.IsOpen)
                {
                    _serialPort.Close();
                }
                _serialPort.Dispose();
                _serialPort = null;
            }
        }
        catch { }
        finally
        {
            CongHienTai = string.Empty;
            lock (_lock)
            {
                _timerTuDongDoc?.Dispose();
                _timerTuDongDoc = null;
                _buffer.Clear();
            }
        }
    }

    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (_serialPort == null || !_serialPort.IsOpen) return;

        try
        {
            string duLieu = _serialPort.ReadExisting();
            if (string.IsNullOrEmpty(duLieu)) return;

            lock (_lock)
            {
                foreach (char c in duLieu)
                {
                    if (c == '\r' || c == '\n' || c == '\x03')
                    {
                        KichHoatDocTheTuBuffer();
                    }
                    else if (!char.IsControl(c))
                    {
                        _buffer.Append(c);
                    }
                }

                // Nếu trong buffer có dữ liệu (>= 4 ký tự) mà không có ký tự ngắt dòng kết thúc,
                // tự động lên lịch đọc sau 70ms không có ký tự mới
                if (_buffer.Length >= 4)
                {
                    HenGioTuDongDocBuffer();
                }
            }
        }
        catch { }
    }

    private void KichHoatDocTheTuBuffer()
    {
        lock (_lock)
        {
            _timerTuDongDoc?.Dispose();
            _timerTuDongDoc = null;

            if (_buffer.Length > 0)
            {
                string rawId = _buffer.ToString();
                _buffer.Clear();

                string maTheChuan = ChuanHoaMaThe(rawId);
                if (!string.IsNullOrEmpty(maTheChuan))
                {
                    OnTheQuet?.Invoke(maTheChuan);
                }
            }
        }
    }

    private void HenGioTuDongDocBuffer()
    {
        _timerTuDongDoc?.Dispose();
        _timerTuDongDoc = new System.Threading.Timer(_ =>
        {
            KichHoatDocTheTuBuffer();
        }, null, 70, System.Threading.Timeout.Infinite);
    }

    /// <summary>
    /// Chuẩn hóa mã thẻ đọc được từ module (chỉ giữ ký tự chữ, số và dấu gạch nối, loại bỏ ký tự rác).
    /// </summary>
    private static string ChuanHoaMaThe(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

        var sb = new StringBuilder();
        foreach (char c in raw.Trim())
        {
            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
            {
                sb.Append(c);
            }
        }
        return sb.ToString().ToUpper();
    }

    public void Dispose()
    {
        DungDoc();
    }
}
