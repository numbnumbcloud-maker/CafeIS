using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class MainForm : Form
    {
        private const float LogoAlpha = 0.5f; // 0..1

        // контекстное меню для кнопки "Справочники"
        private readonly ContextMenuStrip _directoriesMenu = new();

        public MainForm()
        {
            InitializeComponent();

            ApplyCafeStyle();
            KeyPreview = true;

            InitDirectoriesContextMenu();   // собрать контекстное меню

            Load += MainForm_Load;
            Resize += MainForm_Resize;

            btnDirectories.Click += BtnDirectories_Click;
        }

        private void ApplyCafeStyle()
        {
            BackColor = Color.FromArgb(250, 248, 243);
            ForeColor = Color.FromArgb(33, 33, 33);
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            MakeLogoSemiTransparent(LogoAlpha);
            MainForm_Resize(sender, e);
        }

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            int spacing = 20;

            int totalHeight = btnDirectories.Height + btnOrders.Height + btnReports.Height + 2 * spacing;

            int centerX = ClientSize.Width / 2;
            int centerY = ClientSize.Height / 2;

            int startY = centerY - totalHeight / 2;
            int x = centerX - btnDirectories.Width / 2;

            btnDirectories.Location = new Point(x, startY);
            btnOrders.Location = new Point(x, startY + btnDirectories.Height + spacing);
            btnReports.Location = new Point(x, startY + btnDirectories.Height + spacing + btnOrders.Height + spacing);

            int logoX = ClientSize.Width - logoPictureBox.Width - 20;
            int logoY = ClientSize.Height - logoPictureBox.Height - 20;
            logoPictureBox.Location = new Point(Math.Max(0, logoX), Math.Max(0, logoY));
        }

        // собрали элементы контекстного меню из уже существующих обработчиков
        private void InitDirectoriesContextMenu()
        {
            _directoriesMenu.Items.Clear();

            _directoriesMenu.Items.Add("Сотрудники", null,
                (s, e) => сотрудникиToolStripMenuItem_Click(s, e));
            _directoriesMenu.Items.Add("Поставщики", null,
                (s, e) => поставщикиToolStripMenuItem_Click(s, e));
            _directoriesMenu.Items.Add("Блюда", null,
                (s, e) => блюдаToolStripMenuItem_Click(s, e));
            _directoriesMenu.Items.Add("Ингредиенты", null,
                (s, e) => ингредиентыToolStripMenuItem_Click(s, e));
        }

        /// <summary>Показать меню "Справочники" под кнопкой.</summary>
        private void BtnDirectories_Click(object? sender, EventArgs e)
        {
            Point screenPoint = btnDirectories.PointToScreen(new Point(0, btnDirectories.Height));
            _directoriesMenu.Show(screenPoint);
        }

        private void MakeLogoSemiTransparent(float alpha)
        {
            if (logoPictureBox.Image is not Bitmap src)
                return;

            alpha = Math.Clamp(alpha, 0f, 1f);

            var bmp = new Bitmap(src.Width, src.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                var cm = new ColorMatrix
                {
                    Matrix00 = 1f,
                    Matrix11 = 1f,
                    Matrix22 = 1f,
                    Matrix33 = alpha,
                    Matrix44 = 1f
                };

                using var ia = new ImageAttributes();
                ia.SetColorMatrix(cm);

                g.DrawImage(
                    src,
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, src.Width, src.Height,
                    GraphicsUnit.Pixel,
                    ia);
            }

            logoPictureBox.Image = bmp;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.D1:
                    сотрудникиToolStripMenuItem_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Control | Keys.D2:
                    блюдаToolStripMenuItem_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Control | Keys.D3:
                    ингредиентыToolStripMenuItem_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Control | Keys.D4:
                    поставщикиToolStripMenuItem_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Control | Keys.D5:
                    заказыToolStripMenuItem_Click(this, EventArgs.Empty);
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void сотрудникиToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var f = new EmployeesForm();
            f.ShowDialog(this);
        }

        private void блюдаToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var f = new DishesForm();
            f.ShowDialog(this);
        }

        private void ингредиентыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var f = new IngredientsForm();
            f.ShowDialog(this);
        }

        private void поставщикиToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var f = new SuppliersForm();
            f.ShowDialog(this);
        }

        private void заказыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var f = new OrdersForm();
            f.ShowDialog(this);
        }

        private void отчётыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var f = new ReportsForm();
            f.ShowDialog(this);
        }
    }
}
