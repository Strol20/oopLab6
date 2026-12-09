using System;
using System.Drawing;
using System.Numerics;
using System.Threading;
using System.Windows.Forms;

class Form1 : Form
{
    readonly Label lbl = new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 12), Text = "Очікування даних…"
    };

    public Form1()
    {
        Text = "Object3";   // за цією назвою Lab6 знаходить вікно
        Width = 600; Height = 500;
        Controls.Add(lbl);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.MsgReadClip)
        {
            IntPtr lab6 = m.WParam;
            BeginInvoke(new Action(() => ReadAndCompute(lab6)));
            return;
        }
        base.WndProc(ref m);
    }

    void ReadAndCompute(IntPtr lab6)
    {
        string text = "";
        for (int i = 0; i < 10 && text == ""; i++)   // Clipboard може бути ненадовго зайнятий
        {
            try { if (Clipboard.ContainsText()) text = Clipboard.GetText(); }
            catch { }
            if (text == "") Thread.Sleep(50);
        }

        try
        {
            var lines = text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
            int n = lines.Length;
            var a = new BigInteger[n, n];
            for (int i = 0; i < n; i++)
            {
                var cells = lines[i].Split('\t');
                for (int j = 0; j < n; j++) a[i, j] = BigInteger.Parse(cells[j]);
            }

            BigInteger det = Determinant(a, n);
            lbl.Text = $"Розмір матриці: {n}×{n}\n\nДетермінант = {det}";
        }
        catch
        {
            lbl.Text = "Не вдалося прочитати матрицю з Clipboard.";
        }

        Native.PostMessage(lab6, Native.MsgObj3Done, Handle, IntPtr.Zero);
    }

    /// <summary>Точний детермінант цілочисельної матриці (алгоритм Бареісса).</summary>
    static BigInteger Determinant(BigInteger[,] a, int n)
    {
        int sign = 1;
        BigInteger prev = 1;
        for (int k = 0; k < n - 1; k++)
        {
            if (a[k, k].IsZero)
            {
                int swap = -1;
                for (int i = k + 1; i < n; i++)
                    if (!a[i, k].IsZero) { swap = i; break; }
                if (swap == -1) return 0;
                for (int j = 0; j < n; j++)
                    (a[k, j], a[swap, j]) = (a[swap, j], a[k, j]);
                sign = -sign;
            }
            for (int i = k + 1; i < n; i++)
                for (int j = k + 1; j < n; j++)
                    a[i, j] = (a[i, j] * a[k, k] - a[i, k] * a[k, j]) / prev;
            prev = a[k, k];
        }
        return sign * a[n - 1, n - 1];
    }
}