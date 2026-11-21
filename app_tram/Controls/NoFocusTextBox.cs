using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace app_tram.Controls;

/// <summary>
/// Ô hiển thị dữ liệu dạng hộp (giống TextBox) nhưng ngăn chặn hoàn toàn việc nhận trỏ chuột:
/// 1. Không đổi con trỏ chuột thành hình chữ I (I-Beam) khi di chuột qua.
/// 2. Bỏ qua sự kiện click chuột, không nhận Focus và không hiển thị con trỏ nhấp nháy (Caret).
/// 3. Giữ nguyên toàn bộ màu sắc nền, màu chữ rực rỡ và PlaceholderText.
/// </summary>
public class NoFocusTextBox : TextBox
{
    [DllImport("user32.dll")]
    private static extern bool HideCaret(IntPtr hWnd);

    public NoFocusTextBox()
    {
        this.ReadOnly = true;
        this.TabStop = false;
        this.Cursor = Cursors.Default;
        this.ShortcutsEnabled = false;
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        HideCaret(this.Handle);
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_SETFOCUS = 0x0007;
        const int WM_SETCURSOR = 0x0020;
        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_LBUTTONUP = 0x0202;
        const int WM_LBUTTONDBLCLK = 0x0203;
        const int WM_RBUTTONDOWN = 0x0204;
        const int WM_MBUTTONDOWN = 0x0207;

        // Chặn tất cả các sự kiện nhấn chuột để không đặt con trỏ nhấp nháy vào ô
        if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONUP ||
            m.Msg == WM_LBUTTONDBLCLK || m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MBUTTONDOWN)
        {
            return;
        }

        // Giữ nguyên con trỏ chuột mũi tên mặc định, không đổi thành con trỏ chữ I
        if (m.Msg == WM_SETCURSOR)
        {
            Cursor.Current = Cursors.Default;
            m.Result = (IntPtr)1;
            return;
        }

        base.WndProc(ref m);

        if (m.Msg == WM_SETFOCUS)
        {
            HideCaret(this.Handle);
        }
    }
}
