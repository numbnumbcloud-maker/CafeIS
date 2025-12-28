using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace CafeIS
{
    public partial class EmployeeEditForm : Form
    {
        public int? EmployeeId { get; private set; }

        // конструктор для создания
        public EmployeeEditForm()
        {
            InitializeComponent();
            ApplyCafeStyle();

            Text = "Новый сотрудник";
            deleteButton.Enabled = false;

            InitShortcuts();
            lastNameTextBox.Focus();
        }

        // конструктор для редактирования
        public EmployeeEditForm(DataRow row)
        {
            if (row == null)
                throw new ArgumentNullException(nameof(row));

            InitializeComponent();
            ApplyCafeStyle();

            EmployeeId = Convert.ToInt32(row["id"]);
            lastNameTextBox.Text = row["last_name"]?.ToString() ?? string.Empty;
            firstNameTextBox.Text = row["first_name"]?.ToString() ?? string.Empty;
            middleNameTextBox.Text = row["middle_name"] == DBNull.Value
                ? string.Empty
                : row["middle_name"]?.ToString() ?? string.Empty;
            positionTextBox.Text = row["position"]?.ToString() ?? string.Empty;
            phoneTextBox.Text = row["phone"] == DBNull.Value
                ? string.Empty
                : row["phone"]?.ToString() ?? string.Empty;

            if (row["hire_date"] != DBNull.Value)
            {
                var value = row["hire_date"];
                if (value is DateTime dt)
                    hireDatePicker.Value = dt;
                else if (value is DateOnly d)
                    hireDatePicker.Value = d.ToDateTime(TimeOnly.MinValue);
                else
                    hireDatePicker.Value = DateTime.Parse(value.ToString()!);
            }
            else
            {
                hireDatePicker.Value = DateTime.Today;
            }

            Text = "Изменить сотрудника";
            deleteButton.Enabled = true;

            InitShortcuts();
            lastNameTextBox.Focus();
        }

        /// <summary>Горячие клавиши формы (Ctrl+S + стандартный Enter/Esc).</summary>
        private void InitShortcuts()
        {
            AcceptButton = saveButton;   // Enter
            CancelButton = cancelButton; // Esc
            KeyPreview = true;
        }

        /// <summary>Обработка ТОЛЬКО Ctrl+S и Delete.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                saveButton.PerformClick();
                return true;
            }

            if (keyData == Keys.Delete && deleteButton.Enabled)
            {
                deleteButton.PerformClick();
                return true;
            }

            // Enter/Esc — через AcceptButton/CancelButton
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>Применяем стиль «кафе» к форме.</summary>
        private void ApplyCafeStyle()
        {
            BackColor = Color.FromArgb(250, 248, 243);
            ForeColor = Color.FromArgb(33, 33, 33);

            var baseFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            Font = baseFont;

            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);

            void StyleButton(Button? b, Color c)
            {
                if (b is null) return;
                b.BackColor = c;
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = baseFont;
            }

            StyleButton(saveButton, primary);
            StyleButton(cancelButton, primary);
            StyleButton(deleteButton, danger);

            foreach (Control c in Controls)
            {
                switch (c)
                {
                    case TextBox tb:
                        tb.BorderStyle = BorderStyle.FixedSingle;
                        tb.BackColor = Color.White;
                        tb.ForeColor = ForeColor;
                        break;

                    case Label lbl:
                        lbl.ForeColor = ForeColor;
                        break;
                }
            }
        }

        // кнопка Сохранить
        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateRequired(lastNameTextBox, "Введите фамилию")) return;
            if (!ValidateRequired(firstNameTextBox, "Введите имя")) return;

            var hireDate = hireDatePicker.Value.Date;

            try
            {
                if (EmployeeId == null)
                    InsertEmployee(hireDate);
                else
                    UpdateEmployee(hireDate);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения сотрудника:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertEmployee(DateTime hireDate)
        {
            const string insertSql = @"
                INSERT INTO employee
                    (last_name, first_name, middle_name, position, hire_date, phone)
                VALUES
                    (@last_name, @first_name, @middle_name, @position, @hire_date, @phone);";

            Db.Execute(insertSql, BindCommonParameters(hireDate, includeId: false));
        }

        private void UpdateEmployee(DateTime hireDate)
        {
            if (EmployeeId == null)
                throw new InvalidOperationException("Невозможно обновить сотрудника без идентификатора.");

            const string updateSql = @"
                UPDATE employee
                SET last_name   = @last_name,
                    first_name  = @first_name,
                    middle_name = @middle_name,
                    position    = @position,
                    hire_date   = @hire_date,
                    phone       = @phone
                WHERE id = @id;";

            Db.Execute(updateSql, BindCommonParameters(hireDate, includeId: true));
        }

        /// <summary>Общий набор параметров для INSERT/UPDATE.</summary>
        private Action<NpgsqlCommand> BindCommonParameters(DateTime hireDate, bool includeId)
        {
            return cmd =>
            {
                cmd.Parameters.AddWithValue("@last_name", lastNameTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@first_name", firstNameTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@middle_name",
                    string.IsNullOrWhiteSpace(middleNameTextBox.Text)
                        ? (object)DBNull.Value
                        : middleNameTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@position", positionTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@hire_date", hireDate);
                cmd.Parameters.AddWithValue("@phone",
                    string.IsNullOrWhiteSpace(phoneTextBox.Text)
                        ? (object)DBNull.Value
                        : phoneTextBox.Text.Trim());

                if (!includeId) return;

                if (EmployeeId == null)
                    throw new InvalidOperationException("Идентификатор сотрудника не задан.");

                cmd.Parameters.AddWithValue("@id", EmployeeId.Value);
            };
        }

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            if (EmployeeId == null)
                return;

            var result = MessageBox.Show(
                "Удалить этого сотрудника?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string deleteSql = @"DELETE FROM employee WHERE id = @id;";

            try
            {
                Db.Execute(deleteSql, cmd => cmd.Parameters.AddWithValue("@id", EmployeeId.Value));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления сотрудника:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ---------- Вспомогательная валидация ----------
        private static bool ValidateRequired(TextBox tb, string message)
        {
            if (!string.IsNullOrWhiteSpace(tb.Text))
                return true;

            MessageBox.Show(message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tb.Focus();
            tb.SelectAll();
            return false;
        }
    }
}
