#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class DishesForm : Form
    {
        public DishesForm()
        {
            InitializeComponent();
            ApplyCafeStyle();

            Load += DishesForm_Load;
            KeyPreview = true;
            KeyDown += DishesForm_KeyDown;

            dishDataGridView.CellValueChanged += dishDataGridView_CellValueChanged;
            dishDataGridView.CellDoubleClick += dishDataGridView_CellDoubleClick;
        }

        private void ApplyCafeStyle()
        {
            BackColor = Color.FromArgb(250, 248, 243);
            ForeColor = Color.FromArgb(33, 33, 33);
            Font = new Font("Segoe UI", 11F);

            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);

            void StyleButton(Button? b, Color c)
            {
                if (b is null) return;
                b.BackColor = c;
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = Font;
            }

            StyleButton(addDishButton, primary);
            StyleButton(deleteDishButton, danger);

            var gv = dishDataGridView;

            // базовая настройка грида
            gv.BackgroundColor = BackColor;
            gv.BorderStyle = BorderStyle.None;
            gv.EnableHeadersVisualStyles = false;
            gv.AllowUserToAddRows = false;
            gv.AllowUserToDeleteRows = false;
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.MultiSelect = false;
            gv.AutoGenerateColumns = true;
            gv.ReadOnly = false;
            gv.RowHeadersVisible = false;
            gv.EditMode = DataGridViewEditMode.EditOnEnter;
            gv.AllowUserToResizeRows = false;

            // DoubleBuffered
            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(gv, true, null);

            // заголовок
            gv.ColumnHeadersDefaultCellStyle.BackColor = primary;
            gv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.SelectionBackColor = primary;
            gv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            gv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            gv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // строки
            gv.DefaultCellStyle.BackColor = Color.White;
            gv.DefaultCellStyle.ForeColor = ForeColor;
            gv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 178);
            gv.DefaultCellStyle.SelectionForeColor = Color.Black;
            gv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            gv.GridColor = Color.FromArgb(220, 220, 220);
            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            gv.DataError += (_, e) => e.ThrowException = false;
        }

        private void DishesForm_Load(object? sender, EventArgs e) => LoadDishes();

        private void LoadDishes()
        {
            const string sql = "SELECT * FROM dish ORDER BY name";

            DataTable table;
            try
            {
                table = Db.Query(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки блюд:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dishDataGridView.DataSource = table;
            SetupDishColumns();

            // только available редактируем
            foreach (DataGridViewColumn col in dishDataGridView.Columns)
                col.ReadOnly = col.Name != "available";
        }

        private void SetupDishColumns()
        {
            var gv = dishDataGridView;

            if (gv.Columns.Contains("id"))
                gv.Columns["id"].Visible = false;
            if (gv.Columns.Contains("is_available"))
                gv.Columns["is_available"].Visible = false;
            void SetupText(string name, string header, float fill)
            {
                if (!gv.Columns.Contains(name)) return;
                var c = gv.Columns[name];
                c.HeaderText = header;
                c.FillWeight = fill;
                c.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            SetupText("name", "Блюдо", 200);
            SetupText("category", "Категория", 130);
            SetupText("description", "Описание", 160);
            SetupText("notes", "Примечание", 160);

            if (gv.Columns.Contains("price"))
            {
                var c = gv.Columns["price"];
                c.HeaderText = "Цена, ₽";
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.DefaultCellStyle.Format = "N2";
                c.FillWeight = 90;
                c.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            if (gv.Columns.Contains("portion_weight"))
            {
                var c = gv.Columns["portion_weight"];
                c.HeaderText = "Выход, г";
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.DefaultCellStyle.Format = "N0";
                c.FillWeight = 90;
                c.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            if (gv.Columns.Contains("cooking_time"))
            {
                var c = gv.Columns["cooking_time"];
                c.HeaderText = "Время, мин";
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.DefaultCellStyle.Format = "N0";
                c.FillWeight = 80;
                c.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            if (gv.Columns.Contains("available"))
            {
                var c = gv.Columns["available"];
                c.HeaderText = "В наличии";
                c.FillWeight = 80;
            }

            gv.AutoResizeColumns();
        }

        // горячие клавиши: Insert – добавить, Delete – удалить, Ctrl+R – обновить
        private void DishesForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                addDishButton_Click(addDishButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                deleteDishButton_Click(deleteDishButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.R)
            {
                LoadDishes();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void addDishButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new DishEditForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadDishes();
        }

        private void deleteDishButton_Click(object? sender, EventArgs e)
        {
            if (dishDataGridView.CurrentRow?.Cells["id"].Value is not int id)
            {
                MessageBox.Show("Выберите блюдо для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var name = dishDataGridView.CurrentRow.Cells["name"]?.Value?.ToString() ?? "?";

            var result = MessageBox.Show(
                $"Удалить блюдо «{name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM dish WHERE id = @id";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                LoadDishes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // изменение "В наличии"
        private void dishDataGridView_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var gv = dishDataGridView;
            if (gv.Columns[e.ColumnIndex].Name != "available")
                return;

            if (gv.Rows[e.RowIndex].Cells["id"].Value is not int id)
                return;

            var available = Convert.ToBoolean(gv.Rows[e.RowIndex].Cells["available"].Value ?? false);

            const string sql = "UPDATE dish SET available = @available WHERE id = @id";

            try
            {
                Db.Execute(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@available", available);
                    cmd.Parameters.AddWithValue("@id", id);
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения статуса:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                gv.Rows[e.RowIndex].Cells["available"].Value = !available;
                LoadDishes();
            }
        }

        // двойной клик по строке — редактирование
        private void dishDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dishDataGridView.Rows[e.RowIndex];
            if (row.DataBoundItem is not DataRowView view)
                return;

            using var dlg = new DishEditForm(view.Row);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadDishes();
        }
    }
}
