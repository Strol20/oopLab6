namespace Object3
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
            lblResult = new Label();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.Dock = DockStyle.Fill;
            lblResult.Font = new Font("Segoe UI", 12F);
            lblResult.Name = "lblResult";
            lblResult.Text = "Очікування даних…";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 461);
            Controls.Add(lblResult);
            Name = "Form1";
            Text = "Object3";   // за цією назвою Lab6 знаходить вікно
            ResumeLayout(false);
        }

        #endregion

        private Label lblResult;
    }
}
