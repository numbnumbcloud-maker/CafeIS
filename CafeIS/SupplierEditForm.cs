using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace CafeIS
{
    public partial class SupplierEditForm : Form
    {
        public int? SupplierId { get; private set; }

        // конструктор для создания
        public SupplierEditForm()
        {
            InitializeComponent();

            ApplyCafeStyle();
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            KeyPreview = true;

            Text = "Новый поставщик";
            deleteButton.Enabled = false;
        }

        // конструктор для редактирования
        public SupplierEditForm(DataRow row) : this()
        {
            if (row == null)
                throw new ArgumentNullException(nameof(row));
            if (!row.Table.Columns.Contains("id"))
                throw new ArgumentException("В строке поставщика нет столбца 'id'.", nameof(row));

            SupplierId = row.Field<int>("id");

            companyNameTextBox.Text = row.Field<string?>("company_name") ?? string.Empty;
            contactPersonTextBox.Text = row.Field<string?>("contact_person") ?? string.Empty;
            phoneTextBox.Text = row.Field<string?>("phone") ?? string.Empty;
            emailTextBox.Text = row.Field<string?>("email") ?? string.Empty;
            addressTextBox.Text = row.Field<string?>("address") ?? string.Empty;
            notesTextBox.Text = row.Field<string?>("notes") ?? string.Empty;

            Text = "Изменить поставщика";
            deleteButton.Enabled = true;
        }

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

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ApplyCafeStyle()
        {
            BackColor = Color.FromArgb(250, 248, 243);
            ForeColor = Color.FromArgb(33, 33, 33);

            var baseFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            Font = baseFont;

            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);

            void StyleButton(Button b, Color c)
            {
                b.BackColor = c;
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = baseFont;
            }

            if (saveButton != null) StyleButton(saveButton, primary);
            if (cancelButton != null) StyleButton(cancelButton, primary);
            if (deleteButton != null) StyleButton(deleteButton, danger);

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

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateRequired(companyNameTextBox, "Введите название компании"))
                return;

            try
            {
                if (SupplierId == null)
                    InsertSupplier();
                else
                    UpdateSupplier();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения поставщика:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertSupplier()
        {
            const string insertSql = @"
                INSERT INTO supplier
                    (company_name, contact_person, phone, email, address, notes)
                VALUES
                    (@company_name, @contact_person, @phone, @email, @address, @notes);";

            Db.Execute(insertSql, BindCommonParameters(includeId: false));
        }

        private void UpdateSupplier()
        {
            if (SupplierId == null)
                throw new InvalidOperationException("Невозможно обновить поставщика без идентификатора.");

            const string updateSql = @"
                UPDATE supplier
                SET company_name   = @company_name,
                    contact_person = @contact_person,
                    phone          = @phone,
                    email          = @email,
                    address        = @address,
                    notes          = @notes
                WHERE id = @id;";

            Db.Execute(updateSql, BindCommonParameters(includeId: true));
        }

        /// <summary>Общий набор параметров для INSERT/UPDATE.</summary>
        private Action<NpgsqlCommand> BindCommonParameters(bool includeId) =>
            cmd =>
            {
                cmd.Parameters.AddWithValue("@company_name", companyNameTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@contact_person",
                    string.IsNullOrWhiteSpace(contactPersonTextBox.Text)
                        ? (object)DBNull.Value
                        : contactPersonTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@phone",
                    string.IsNullOrWhiteSpace(phoneTextBox.Text)
                        ? (object)DBNull.Value
                        : phoneTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@email",
                    string.IsNullOrWhiteSpace(emailTextBox.Text)
                        ? (object)DBNull.Value
                        : emailTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@address",
                    string.IsNullOrWhiteSpace(addressTextBox.Text)
                        ? (object)DBNull.Value
                        : addressTextBox.Text.Trim());

                cmd.Parameters.AddWithValue("@notes",
                    string.IsNullOrWhiteSpace(notesTextBox.Text)
                        ? (object)DBNull.Value
                        : notesTextBox.Text.Trim());

                if (!includeId)
                    return;

                if (SupplierId == null)
                    throw new InvalidOperationException("Идентификатор поставщика не задан.");

                cmd.Parameters.AddWithValue("@id", SupplierId.Value);
            };

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            if (SupplierId == null)
                return;

            var result = MessageBox.Show(
                "Удалить этого поставщика?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string deleteSql = @"DELETE FROM supplier WHERE id = @id;";

            try
            {
                Db.Execute(deleteSql, cmd => cmd.Parameters.AddWithValue("@id", SupplierId.Value));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления поставщика:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // --------- Вспомогательные методы ---------

        private static bool ValidateRequired(TextBox tb, string message)
        {
            if (!string.IsNullOrWhiteSpace(tb.Text))
                return true;

            MessageBox.Show(message, "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tb.Focus();
            return false;
        }
    }
}
