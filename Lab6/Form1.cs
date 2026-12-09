using System.Diagnostics;

namespace Lab6;

partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();   // елементи керування створюються в Form1.Designer.cs
    }

    void OnExit(object? sender, EventArgs e) => Close();

    async void OnRun(object? sender, EventArgs e)
    {
        using var dlg = new InputDialog();
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        lblStatus.Text = "Запуск Object2 та Object3…";
        IntPtr h2 = await EnsureStarted("Object2");
        IntPtr h3 = await EnsureStarted("Object3");
        if (h2 == IntPtr.Zero || h3 == IntPtr.Zero)
        {
            lblStatus.Text = "Не вдалося запустити Object2/Object3 (перевірте папку з .exe).";
            return;
        }

        Arrange(h2, h3);

        lblStatus.Text = "Надсилаю параметри в Object2…";
        // Крок 1: Lab6 -> Object2 (WM_COPYDATA: "n;min;max")
        Native.SendString(h2, Handle, $"{dlg.N};{dlg.Min};{dlg.Max}");
    }

    /// <summary>Якщо програма вже запущена - використовує її вікно, інакше запускає.</summary>
    async Task<IntPtr> EnsureStarted(string name)
    {
        IntPtr h = Native.FindWindow(null, name);
        if (h != IntPtr.Zero) return h;

        string path = Path.Combine(AppContext.BaseDirectory, name + ".exe");
        if (!File.Exists(path)) return IntPtr.Zero;
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

        for (int i = 0; i < 50; i++)           // чекаємо до 5 с
        {
            await Task.Delay(100);
            h = Native.FindWindow(null, name);
            if (h != IntPtr.Zero) { await Task.Delay(200); return h; }
        }
        return IntPtr.Zero;
    }

    void Arrange(IntPtr h2, IntPtr h3)
    {
        var wa = Screen.PrimaryScreen!.WorkingArea;
        int topH = 160;
        Location = wa.Location;
        Size = new System.Drawing.Size(wa.Width, topH);

        Native.ShowWindow(h2, Native.SW_RESTORE);
        Native.ShowWindow(h3, Native.SW_RESTORE);
        Native.SetWindowPos(h2, IntPtr.Zero, wa.X, wa.Y + topH, wa.Width / 2, wa.Height - topH,
                            Native.SWP_NOZORDER | Native.SWP_SHOWWINDOW);
        Native.SetWindowPos(h3, IntPtr.Zero, wa.X + wa.Width / 2, wa.Y + topH, wa.Width / 2,
                            wa.Height - topH, Native.SWP_NOZORDER | Native.SWP_SHOWWINDOW);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.MsgObj2Done)
        {
            // Крок 3: Object2 завершив -> Lab6 каже Object3 читати Clipboard
            lblStatus.Text = "Object2 записав матрицю в Clipboard. Запускаю Object3…";
            IntPtr h3 = Native.FindWindow(null, "Object3");
            if (h3 != IntPtr.Zero)
                Native.PostMessage(h3, Native.MsgReadClip, Handle, IntPtr.Zero);
        }
        else if (m.Msg == Native.MsgObj3Done)
        {
            // Крок 5: Object3 повідомив про завершення
            lblStatus.Text = "Готово. Детермінант обчислено в Object3. Можна повторити.";
        }
        base.WndProc(ref m);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Завершення Lab6 -> закриваємо Object2 і Object3
        foreach (var name in new[] { "Object2", "Object3" })
        {
            IntPtr h = Native.FindWindow(null, name);
            if (h != IntPtr.Zero)
                Native.PostMessage(h, Native.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }
        base.OnFormClosing(e);
    }
}