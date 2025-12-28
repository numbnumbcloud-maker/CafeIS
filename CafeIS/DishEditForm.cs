#nullable enable

using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class DishEditForm : Form
    {
        private readonly DataRow? _row; // null = новое блюдо

        public DishEditForm()
        {
            InitializeComponent();
            Load += DishEditForm_Load;
        }

        public DishEditForm(DataRow row) : this()
        {
            _row = row ?? throw new ArgumentNullException(nameof(row));
        }

        private void DishEditForm_Load(object? sender, EventArgs e)
        {
            if (_row == null)
                InitDefaults();
            else
                LoadFromRow();
        }

        private void InitDefaults()
        {
            Text = "Новое блюдо";
            availableCheckBox.Checked = true;
        }

        private void LoadFromRow()
        {
            if (_row == null)
                return;

            Text = "Редактирование блюда";

            nameTextBox.Text = _row["name"]?.ToString() ?? string.Empty;
            categoryTextBox.Text = _row["category"]?.ToString() ?? string.Empty;
            descriptionTextBox.Text = _row["description"]?.ToString() ?? string.Empty;
            notesTextBox.Text = _row["notes"]?.ToString() ?? string.Empty;

            if (decimal.TryParse(_row["price"]?.ToString(), NumberStyles.Any,
                    CultureInfo.CurrentCulture, out var price))
                priceTextBox.Text = price.ToString("N2", CultureInfo.CurrentCulture);

            if (int.TryParse(_row["portion_weight"]?.ToString(), out var portion))
                portionTextBox.Text = portion.ToString(CultureInfo.CurrentCulture);

            if (int.TryParse(_row["cooking_time"]?.ToString(), out var time))
                cookingTimeTextBox.Text = time.ToString(CultureInfo.CurrentCulture);

            if (bool.TryParse(_row["available"]?.ToString(), out var avail))
                availableCheckBox.Checked = avail;
            else
                availableCheckBox.Checked = true;
        }

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            if (_row == null)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            var name = _row["name"]?.ToString() ?? "?";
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
                var id = Convert.ToInt32(_row["id"]);
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления блюда:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out var name, out var category,
                               out var description, out var notes,
                               out var price, out var portion,
                               out var cookingTime, out var available))
            {
                DialogResult = DialogResult.None;
                return;
            }

            try
            {
                if (_row == null)
                    InsertDish(name, category, description, notes, price, portion, cookingTime, available);
                else
                    UpdateDish(name, category, description, notes, price, portion, cookingTime, available);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения блюда:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput(
            out string name,
            out string category,
            out string description,
            out string notes,
            out decimal price,
            out int portion,
            out int cookingTime,
            out bool available)
        {
            name = nameTextBox.Text.Trim();
            category = categoryTextBox.Text.Trim();
            description = descriptionTextBox.Text.Trim();
            notes = notesTextBox.Text.Trim();
            available = availableCheckBox.Checked;

            price = 0m;
            portion = 0;
            cookingTime = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название блюда.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return false;
            }

            if (!decimal.TryParse(priceTextBox.Text.Trim(),
                    NumberStyles.Any, CultureInfo.CurrentCulture, out price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть положительным числом.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                priceTextBox.Focus();
                return false;
            }

            if (!int.TryParse(portionTextBox.Text.Trim(), out portion) || portion <= 0)
            {
                MessageBox.Show("Выход (г) должен быть положительным целым числом.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                portionTextBox.Focus();
                return false;
            }

            if (!int.TryParse(cookingTimeTextBox.Text.Trim(), out cookingTime) || cookingTime <= 0)
            {
                MessageBox.Show("Время (мин) должно быть положительным целым числом.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cookingTimeTextBox.Focus();
                return false;
            }

            return true;
        }

        private void InsertDish(
            string name,
            string category,
            string description,
            string notes,
            decimal price,
            int portion,
            int cookingTime,
            bool available)
        {
            const string sql = @"
                INSERT INTO dish
                    (name, category, description, notes, price, portion_weight, cooking_time, available)
                VALUES
                    (@name, @category, @description, @notes, @price, @portion, @cooking_time, @available);";

            Db.Execute(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@category", category);
                cmd.Parameters.AddWithValue("@description", description);
                cmd.Parameters.AddWithValue("@notes", notes);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@portion", portion);
                cmd.Parameters.AddWithValue("@cooking_time", cookingTime);
                cmd.Parameters.AddWithValue("@available", available);
            });
        }

        private void UpdateDish(
            string name,
            string category,
            string description,
            string notes,
            decimal price,
            int portion,
            int cookingTime,
            bool available)
        {
            if (_row == null)
                return;

            const string sql = @"
                UPDATE dish
                SET name           = @name,
                    category       = @category,
                    description    = @description,
                    notes          = @notes,
                    price          = @price,
                    portion_weight = @portion,
                    cooking_time   = @cooking_time,
                    available      = @available
                WHERE id = @id;";

            Db.Execute(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(_row["id"]));
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@category", category);
                cmd.Parameters.AddWithValue("@description", description);
                cmd.Parameters.AddWithValue("@notes", notes);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@portion", portion);
                cmd.Parameters.AddWithValue("@cooking_time", cookingTime);
                cmd.Parameters.AddWithValue("@available", available);
            });
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
