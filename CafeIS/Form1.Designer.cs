#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;
        private DataGridView dgv = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgv = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            // dgv
            dgv.Dock = DockStyle.Fill;
            dgv.Name = "dgv";
            dgv.TabIndex = 0;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgv);
            Name = "Form1";
            Text = "Тестовый грид";
            BackColor = Color.FromArgb(250, 248, 243);
            ForeColor = Color.FromArgb(33, 33, 33);
            Font = new Font("Segoe UI", 11F);
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
