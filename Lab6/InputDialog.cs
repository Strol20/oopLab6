using System;
using System.Drawing;
using System.Windows.Forms;

class InputDialog : Form
{
    NumericUpDown nudN = new() { Minimum = 1, Maximum = 100, Value = 5 };
    NumericUpDown nudMin = new() { Minimum = -1000000, Maximum = 1000000, Value = -10 };
    NumericUpDown nudMax = new() { Minimum = -1000000, Maximum = 1000000, Value = 10 };

    public int N => (int)nudN.Value;
    public int Min => (int)nudMin.Value;
    public int Max => (int)nudMax.Value;

    public InputDialog()
    {
        Text = "Параметри матриці";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ClientSize = new Size(260, 160);

        AddRow("n (розмір):", nudN, 15);
        AddRow("Min:", nudMin, 50);
        AddRow("Max:", nudMax, 85);

        var ok = new Button { Text = "Так", Left = 40, Top = 120, Width = 80 };
        var cancel = new Button
        {
            Text = "Відміна",
            Left = 140,
            Top = 120,
            Width = 80,
            DialogResult = DialogResult.Cancel
        };
        ok.Click += (s, e) =>
        {
            if (Min > Max)
            {
                MessageBox.Show("Min не може бути більшим за Max.");
                return;
            }
            DialogResult = DialogResult.OK;
        };
        AcceptButton = ok;
        CancelButton = cancel;
        Controls.Add(ok);
        Controls.Add(cancel);
    }

    void AddRow(string text, NumericUpDown nud, int top)
    {
        Controls.Add(new Label { Text = text, Left = 15, Top = top + 3, Width = 90 });
        nud.Left = 110; nud.Top = top; nud.Width = 130;
        Controls.Add(nud);
    }
}