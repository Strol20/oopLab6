namespace Lab6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            menuWork = new ToolStripMenuItem();
            menuRun = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            lblStatus = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuWork });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(700, 24);
            menuStrip1.TabIndex = 0;
            // 
            // menuWork
            // 
            menuWork.DropDownItems.AddRange(new ToolStripItem[] { menuRun, menuExit });
            menuWork.Name = "menuWork";
            menuWork.Text = "Робота";
            // 
            // menuRun
            // 
            menuRun.Name = "menuRun";
            menuRun.Text = "Виконати…";
            menuRun.Click += OnRun;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Text = "Вихід";
            menuExit.Click += OnExit;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(10);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Оберіть: Робота → Виконати…";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 130);
            Controls.Add(lblStatus);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Lab6";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuWork;
        private ToolStripMenuItem menuRun;
        private ToolStripMenuItem menuExit;
        private Label lblStatus;
    }
}
