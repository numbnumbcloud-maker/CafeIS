#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private MenuStrip menuStrip3 = null!;
        private ToolStripMenuItem справочникиToolStripMenuItem = null!;
        private ToolStripMenuItem сToolStripMenuItem = null!;
        private ToolStripMenuItem поставщикиToolStripMenuItem = null!;
        private ToolStripMenuItem блюдаToolStripMenuItem = null!;
        private ToolStripMenuItem ингредиентыToolStripMenuItem = null!;
        private ToolStripMenuItem заказыToolStripMenuItem = null!;
        private ToolStripMenuItem отчётыToolStripMenuItem = null!;

        private PictureBox logoPictureBox = null!;

        private Button btnDirectories = null!;
        private Button btnOrders = null!;
        private Button btnReports = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            menuStrip3 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            сToolStripMenuItem = new ToolStripMenuItem();
            поставщикиToolStripMenuItem = new ToolStripMenuItem();
            блюдаToolStripMenuItem = new ToolStripMenuItem();
            ингредиентыToolStripMenuItem = new ToolStripMenuItem();
            заказыToolStripMenuItem = new ToolStripMenuItem();
            отчётыToolStripMenuItem = new ToolStripMenuItem();
            logoPictureBox = new PictureBox();
            btnDirectories = new Button();
            btnOrders = new Button();
            btnReports = new Button();

            menuStrip3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
            SuspendLayout();
            // 
            // menuStrip3 (спрятано, только для хоткеев)
            // 
            menuStrip3.BackColor = Color.FromArgb(204, 85, 0);
            menuStrip3.ForeColor = Color.White;
            menuStrip3.ImageScalingSize = new Size(20, 20);
            menuStrip3.Items.AddRange(new ToolStripItem[]
            {
                справочникиToolStripMenuItem,
                заказыToolStripMenuItem,
                отчётыToolStripMenuItem
            });
            menuStrip3.Location = new Point(0, 0);
            menuStrip3.Name = "menuStrip3";
            menuStrip3.Size = new Size(1000, 28);
            menuStrip3.TabIndex = 0;
            menuStrip3.Text = "menuStrip3";
            menuStrip3.Visible = false;
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                сToolStripMenuItem,
                поставщикиToolStripMenuItem,
                блюдаToolStripMenuItem,
                ингредиентыToolStripMenuItem
            });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "&Справочники";
            // 
            // сToolStripMenuItem
            // 
            сToolStripMenuItem.Name = "сToolStripMenuItem";
            сToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D1;
            сToolStripMenuItem.Size = new Size(236, 26);
            сToolStripMenuItem.Text = "С&отрудники";
            сToolStripMenuItem.Click += сотрудникиToolStripMenuItem_Click;
            // 
            // поставщикиToolStripMenuItem
            // 
            поставщикиToolStripMenuItem.Name = "поставщикиToolStripMenuItem";
            поставщикиToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D2;
            поставщикиToolStripMenuItem.Size = new Size(236, 26);
            поставщикиToolStripMenuItem.Text = "Пост&авщики";
            поставщикиToolStripMenuItem.Click += поставщикиToolStripMenuItem_Click;
            // 
            // блюдаToolStripMenuItem
            // 
            блюдаToolStripMenuItem.Name = "блюдаToolStripMenuItem";
            блюдаToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D3;
            блюдаToolStripMenuItem.Size = new Size(236, 26);
            блюдаToolStripMenuItem.Text = "&Блюда";
            блюдаToolStripMenuItem.Click += блюдаToolStripMenuItem_Click;
            // 
            // ингредиентыToolStripMenuItem
            // 
            ингредиентыToolStripMenuItem.Name = "ингредиентыToolStripMenuItem";
            ингредиентыToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D4;
            ингредиентыToolStripMenuItem.Size = new Size(236, 26);
            ингредиентыToolStripMenuItem.Text = "&Ингредиенты";
            ингредиентыToolStripMenuItem.Click += ингредиентыToolStripMenuItem_Click;
            // 
            // заказыToolStripMenuItem
            // 
            заказыToolStripMenuItem.Name = "заказыToolStripMenuItem";
            заказыToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D5;
            заказыToolStripMenuItem.Size = new Size(72, 24);
            заказыToolStripMenuItem.Text = "&Заказы";
            заказыToolStripMenuItem.Click += заказыToolStripMenuItem_Click;
            // 
            // отчётыToolStripMenuItem
            // 
            отчётыToolStripMenuItem.Name = "отчётыToolStripMenuItem";
            отчётыToolStripMenuItem.Size = new Size(73, 24);
            отчётыToolStripMenuItem.Text = "О&тчёты";
            отчётыToolStripMenuItem.Click += отчётыToolStripMenuItem_Click;
            // 
            // logoPictureBox
            // 
            logoPictureBox.BackColor = Color.FromArgb(250, 248, 243);
            logoPictureBox.Dock = DockStyle.None;
            logoPictureBox.Image = Resources.CafeLogo;
            logoPictureBox.Size = new Size(220, 160);
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.TabIndex = 1;
            logoPictureBox.TabStop = false;
            // 
            // btnDirectories
            // 
            btnDirectories.BackColor = Color.FromArgb(204, 85, 0);
            btnDirectories.ForeColor = Color.White;
            btnDirectories.FlatStyle = FlatStyle.Flat;
            btnDirectories.FlatAppearance.BorderSize = 0;
            btnDirectories.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            btnDirectories.Size = new Size(280, 100);
            btnDirectories.Location = new Point(20, 20);
            btnDirectories.Text = "Справочники";
            btnDirectories.UseVisualStyleBackColor = false;
            // обработчик навешивается в MainForm.cs
            // btnDirectories.Click += BtnDirectories_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(204, 85, 0);
            btnOrders.ForeColor = Color.White;
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            btnOrders.Size = new Size(280, 100);
            btnOrders.Location = new Point(20, 140);
            btnOrders.Text = "Заказы";
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += заказыToolStripMenuItem_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(204, 85, 0);
            btnReports.ForeColor = Color.White;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            btnReports.Size = new Size(280, 100);
            btnReports.Location = new Point(20, 260);
            btnReports.Text = "Отчёты";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += отчётыToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 248, 243);
            ClientSize = new Size(1000, 600);
            Controls.Add(btnReports);
            Controls.Add(btnOrders);
            Controls.Add(btnDirectories);
            Controls.Add(logoPictureBox);
            Controls.Add(menuStrip3);
            MainMenuStrip = menuStrip3;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Информационная система кафе";
            Load += MainForm_Load;
            menuStrip3.ResumeLayout(false);
            menuStrip3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
