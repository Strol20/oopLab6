using System;
using System.Runtime.InteropServices;

static class Native
{
    public const int WM_COPYDATA = 0x004A;
    public const uint WM_CLOSE = 0x0010;
    public const int SW_RESTORE = 9;
    public const uint SWP_NOZORDER = 0x0004;
    public const uint SWP_SHOWWINDOW = 0x0040;

    // Зареєстровані повідомлення (однакові ID у всіх процесах)
    public static readonly uint MsgObj2Done = RegisterWindowMessage("OOP_Lab6_Obj2_Done");
    public static readonly uint MsgReadClip = RegisterWindowMessage("OOP_Lab6_ReadClipboard");
    public static readonly uint MsgObj3Done = RegisterWindowMessage("OOP_Lab6_Obj3_Done");

    [StructLayout(LayoutKind.Sequential)]
    public struct COPYDATASTRUCT
    {
        public IntPtr dwData;
        public int cbData;
        public IntPtr lpData;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr FindWindow(string? cls, string? title);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern uint RegisterWindowMessage(string name);

    [DllImport("user32.dll")]
    public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref COPYDATASTRUCT lParam);

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int cmd);

    /// <summary>Надсилає рядок іншій програмі через WM_COPYDATA.</summary>
    public static void SendString(IntPtr target, IntPtr sender, string text)
    {
        IntPtr mem = Marshal.StringToHGlobalUni(text);
        try
        {
            var cds = new COPYDATASTRUCT
            {
                dwData = IntPtr.Zero,
                cbData = (text.Length + 1) * 2,
                lpData = mem
            };
            SendMessage(target, WM_COPYDATA, sender, ref cds);
        }
        finally { Marshal.FreeHGlobal(mem); }
    }
}