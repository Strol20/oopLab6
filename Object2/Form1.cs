using System.Runtime.InteropServices;
using System.Text;

namespace Object2;

partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.WM_COPYDATA)
        {
            var cds = Marshal.PtrToStructure<Native.COPYDATASTRUCT>(m.LParam);
            string data = Marshal.PtrToStringUni(cds.lpData) ?? "";
            IntPtr sender = m.WParam;      // handle вікна Lab6
            m.Result = (IntPtr)1;
            BeginInvoke(new Action(() => Generate(data, sender)));
            return;
        }
        base.WndProc(ref m);
    }

    void Generate(string data, IntPtr lab6)
    {
        var p = data.Split(';');
        int n = int.Parse(p[0]);
        int min = int.Parse(p[1]);
        int max = int.Parse(p[2]);

        var rnd = new Random();
        var matrix = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = rnd.Next(min, max + 1);

        // Показ у власному вікні (вирівняно) та формування тексту для Clipboard (через TAB)
        int w = Math.Max(min.ToString().Length, max.ToString().Length) + 2;
        var view = new StringBuilder();
        var clip = new StringBuilder();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                view.Append(matrix[i, j].ToString().PadLeft(w));
                clip.Append(matrix[i, j]);
                if (j < n - 1) clip.Append('\t');
            }
            view.AppendLine();
            clip.Append('\n');
        }
        txtMatrix.Text = view.ToString();

        // Запис у Clipboard (copy=true — дані лишаються після виходу)
        Clipboard.SetDataObject(clip.ToString(), true, 10, 100);

        // Повідомляємо Lab6, що матриця готова
        Native.PostMessage(lab6, Native.MsgObj2Done, Handle, IntPtr.Zero);
    }
}