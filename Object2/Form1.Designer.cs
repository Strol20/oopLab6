namespace Object2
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
            txtMatrix = new TextBox();
            SuspendLayout();
            // 
            // txtMatrix
            // 
            txtMatrix.Dock = DockStyle.Fill;
            txtMatrix.Font = new Font("Consolas", 10F);
            txtMatrix.Multiline = true;
            txtMatrix.Name = "txtMatrix";
            txtMatrix.ReadOnly = true;
            txtMatrix.ScrollBars = ScrollBars.Both;
            txtMatrix.WordWrap = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 461);
            Controls.Add(txtMatrix);
            Name = "Form1";
            Text = "Object2";   // за цією назвою Lab6 знаходить вікно
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMatrix;
    }
}
