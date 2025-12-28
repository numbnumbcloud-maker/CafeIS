#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace CafeIS
{
    public partial class IngredientEditForm : Form
    {
        public int? IngredientId { get; private set; }

        // создание
        public IngredientEditForm()
        {
            InitializeComponent();
            ApplyCafeStyle();

            Text = "Новый ингредиент";
            deleteButton.Enabled = false;

            InitShortcuts();
            nameTextBox.Focus();
        }

        // редактирование
        public IngredientEditForm(DataRow row)
        {
            if (row == null)
                throw new ArgumentNullException(nameof(row));

            InitializeComponent();
            ApplyCafeStyle();

            IngredientId = Convert.ToInt32(row["id"]);
            nameTextBox.Text = row["name"]?.ToString() ?? string.Empty;

            // В IngredientsForm мы оставили alias supplier_id, но на всякий случай поддержим оба варианта
            object? supplierVal =
                row.Table.Columns.Contains("supplier_id") ? row["supplier_id"] :
                row.Table.Columns.Contains("supplierid") ? row["supplierid"] :
                null;

            supplierIdTextBox.Text = supplierVal is null || supplierVal is DBNull
                ? string.Empty
                : supplierVal.ToString() ?? string.Empty;

            Text = "Изменить ингредиент";
            deleteButton.Enabled = true;

            InitShortcuts();
            nameTextBox.Focus();
        }

        private void InitShortcuts()
        {
            AcceptButton = saveButton;   // Enter
            CancelButton = cancelButton; // Esc
            KeyPreview = true;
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

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateRequired(nameTextBox, "Введите название ингредиента."))
                return;

            int? supplierId = null;
            if (!string.IsNullOrWhiteSpace(supplierIdTextBox.Text))
            {
                if (!int.TryParse(supplierIdTextBox.Text, out var sid) || sid <= 0)
                {
                    MessageBox.Show("Некорректный ID поставщика.", "Проверка данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    supplierIdTextBox.Focus();
                    supplierIdTextBox.SelectAll();
                    return;
                }

                // Необязательно, но полезно: проверить что такой поставщик существует
                if (!SupplierExists(sid))
                {
                    MessageBox.Show("Поставщик с таким ID не найден.", "Проверка данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    supplierIdTextBox.Focus();
                    supplierIdTextBox.SelectAll();
                    return;
                }

                supplierId = sid;
            }

            try
            {
                if (IngredientId == null)
                    InsertIngredient(supplierId);
                else
                    UpdateIngredient(supplierId);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения ингредиента:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool SupplierExists(int supplierId)
        {
            const string sql = "SELECT 1 FROM public.supplier WHERE id = @id;";
            try
            {
                var dt = Db.Query(sql, cmd => cmd.Parameters.AddWithValue("@id", supplierId));
                return dt.Rows.Count > 0;
            }
            catch
            {
                // если проверка не удалась — лучше не блокировать сохранение
                return true;
            }
        }

        private void InsertIngredient(int? supplierId)
        {
            // В дампе: ingredient(supplierid,name) [file:309]
            const string insertSql = @"
INSERT INTO public.ingredient (supplierid, name)
VALUES (@supplierid, @name);";

            Db.Execute(insertSql, BindCommonParameters(supplierId, includeId: false));
        }

        private void UpdateIngredient(int? supplierId)
        {
            if (IngredientId == null)
                throw new InvalidOperationException("Невозможно обновить ингредиент без идентификатора.");

            const string updateSql = @"
UPDATE public.ingredient
SET supplierid = @supplierid,
    name       = @name
WHERE id = @id;";

            Db.Execute(updateSql, BindCommonParameters(supplierId, includeId: true));
        }

        /// <summary>Общий набор параметров для INSERT/UPDATE.</summary>
        private Action<NpgsqlCommand> BindCommonParameters(int? supplierId, bool includeId)
        {
            return cmd =>
            {
                cmd.Parameters.AddWithValue("@supplierid",
                    supplierId.HasValue ? (object)supplierId.Value : DBNull.Value);

                cmd.Parameters.AddWithValue("@name", nameTextBox.Text.Trim());

                if (!includeId) return;

                if (IngredientId == null)
                    throw new InvalidOperationException("Идентификатор ингредиента не задан.");

                cmd.Parameters.AddWithValue("@id", IngredientId.Value);
            };
        }

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            if (IngredientId == null)
                return;

            var result = MessageBox.Show(
                "Удалить этот ингредиент?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string deleteSql = @"DELETE FROM public.ingredient WHERE id = @id;";

            try
            {
                Db.Execute(deleteSql, cmd => cmd.Parameters.AddWithValue("@id", IngredientId.Value));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления ингредиента:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static bool ValidateRequired(TextBox tb, string message)
        {
            if (!string.IsNullOrWhiteSpace(tb.Text))
                return true;

            MessageBox.Show(message, "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tb.Focus();
            tb.SelectAll();
            return false;
        }
    }
}
