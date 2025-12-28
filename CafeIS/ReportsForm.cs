using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace CafeIS
{
    public partial class ReportsForm : Form
    {
        // строка подключения к kafe_db
        private const string ConnString =
            "Host=localhost;Port=5432;Database=kafe_db;Username=postgres;Password=postgres";

        private readonly Color _formBack = Color.FromArgb(250, 248, 243);
        private readonly Color _headerBack = Color.FromArgb(204, 85, 0);
        private readonly Color _headerFore = Color.White;
        private readonly Color _textMain = Color.FromArgb(33, 33, 33);

        public ReportsForm()
        {
            InitializeComponent();

            ApplyCafeStyle();
            ConfigureGrid(dgvSalesByDay);
            ConfigureGrid(dgvTopDishes);

            Load += (_, _) => RefreshReports();
        }

        private void ApplyCafeStyle()
        {
            BackColor = _formBack;
            ForeColor = _textMain;
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

            // табы
            tabControlReports.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControlReports.ItemSize = new Size(140, 32);
            tabControlReports.SizeMode = TabSizeMode.Fixed;
            tabControlReports.Appearance = TabAppearance.Normal;
            tabControlReports.DrawItem += TabControlReports_DrawItem;

            // заголовки таблиц
            StyleHeader(dgvSalesByDay);
            StyleHeader(dgvTopDishes);
        }

        private void StyleHeader(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            var style = grid.ColumnHeadersDefaultCellStyle;
            style.BackColor = _headerBack;
            style.ForeColor = _headerFore;
            style.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            style.SelectionBackColor = style.BackColor;
            style.SelectionForeColor = style.ForeColor;
            grid.ColumnHeadersHeight = 40;
        }

        private void TabControlReports_DrawItem(object? sender, DrawItemEventArgs e)
        {
            var tab = tabControlReports.TabPages[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color back = selected ? _headerBack : Color.FromArgb(245, 240, 235);
            Color fore = selected ? _headerFore : Color.FromArgb(80, 40, 10);

            using var b = new SolidBrush(back);
            using var f = new SolidBrush(fore);

            e.Graphics.FillRectangle(b, e.Bounds);

            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            e.Graphics.DrawString(tab.Text,
                new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                f, e.Bounds, sf);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 249, 244);

            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 178);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.RowHeadersDefaultCellStyle.SelectionBackColor =
                grid.RowHeadersDefaultCellStyle.BackColor;
            grid.RowHeadersDefaultCellStyle.SelectionForeColor =
                grid.RowHeadersDefaultCellStyle.ForeColor;
        }

        private void RefreshReports()
        {
            LoadSalesByDay();
            LoadTopDishes();
        }

        private void LoadSalesByDay()
        {
            try
            {
                using var conn = new NpgsqlConnection(ConnString);
                conn.Open();

                const string sql = @"
                    SELECT sale_date, total_sum
                    FROM v_sales_by_day
                    ORDER BY sale_date";

                using var da = new NpgsqlDataAdapter(sql, conn);
                var table = new DataTable();
                da.Fill(table);

                dgvSalesByDay.DataSource = table;

                if (dgvSalesByDay.Columns.Contains("sale_date"))
                {
                    var col = dgvSalesByDay.Columns["sale_date"];
                    col.HeaderText = "Дата";
                    col.DefaultCellStyle.Format = "dd.MM.yyyy";
                }

                if (dgvSalesByDay.Columns.Contains("total_sum"))
                {
                    var col = dgvSalesByDay.Columns["total_sum"];
                    col.HeaderText = "Выручка, руб.";
                    col.DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке отчёта по выручке:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadTopDishes()
        {
            try
            {
                using var conn = new NpgsqlConnection(ConnString);
                conn.Open();

                const string sql = @"
                    SELECT id, name, total_qty, total_sum
                    FROM v_top_dishes
                    ORDER BY total_qty DESC";

                using var da = new NpgsqlDataAdapter(sql, conn);
                var table = new DataTable();
                da.Fill(table);

                dgvTopDishes.DataSource = table;

                if (dgvTopDishes.Columns.Contains("id"))
                    dgvTopDishes.Columns["id"].HeaderText = "Код";

                if (dgvTopDishes.Columns.Contains("name"))
                    dgvTopDishes.Columns["name"].HeaderText = "Блюдо";

                if (dgvTopDishes.Columns.Contains("total_qty"))
                {
                    var col = dgvTopDishes.Columns["total_qty"];
                    col.HeaderText = "Кол-во порций";
                    col.DefaultCellStyle.Format = "N0";
                }

                if (dgvTopDishes.Columns.Contains("total_sum"))
                {
                    var col = dgvTopDishes.Columns["total_sum"];
                    col.HeaderText = "Выручка, руб.";
                    col.DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке отчёта по блюдам:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshReports();
        }
    }
}
