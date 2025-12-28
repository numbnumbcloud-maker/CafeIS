using System;
using System.Data;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class SuppliersForm : Form
    {
        private bool _columnsInitialized;

        public SuppliersForm()
        {
            InitializeComponent();
            GridStyler.ApplyDefaultStyle(suppliersDataGridView);

            KeyPreview = true;
            KeyDown += SuppliersForm_KeyDown;

            // здесь ОСТАВЛЯЕМ только DataError,
            // а CellDoubleClick уже подписан в designer
            suppliersDataGridView.DataError += (_, e) => e.ThrowException = false;
        }

        private void SuppliersForm_Load(object? sender, EventArgs e)
        {
            RefreshSuppliers();
        }

        private void RefreshSuppliers()
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            const string sql = @"
                SELECT id,
                       company_name,
                       contact_person,
                       phone,
                       email,
                       address,
                       notes
                FROM supplier
                ORDER BY id";

            try
            {
                var dt = Db.Query(sql);
                suppliersDataGridView.DataSource = dt;
                Text = $"Поставщики (записей: {suppliersDataGridView.Rows.Count})";

                if (!_columnsInitialized)
                {
                    SetupSupplierColumns();
                    _columnsInitialized = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки поставщиков:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupSupplierColumns()
        {
            var gv = suppliersDataGridView;

            if (gv.Columns.Contains("id"))
                gv.Columns["id"].Visible = false;

            if (gv.Columns.Contains("company_name"))
            {
                var col = gv.Columns["company_name"];
                col.HeaderText = "Компания";
                col.FillWeight = 25;
            }

            if (gv.Columns.Contains("contact_person"))
            {
                var col = gv.Columns["contact_person"];
                col.HeaderText = "Контактное лицо";
                col.FillWeight = 20;
            }

            if (gv.Columns.Contains("phone"))
            {
                var col = gv.Columns["phone"];
                col.HeaderText = "Телефон";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 15;
            }

            if (gv.Columns.Contains("email"))
            {
                var col = gv.Columns["email"];
                col.HeaderText = "Email";
                col.FillWeight = 20;
            }

            if (gv.Columns.Contains("address"))
            {
                var col = gv.Columns["address"];
                col.HeaderText = "Адрес";
                col.FillWeight = 30;
            }

            if (gv.Columns.Contains("notes"))
            {
                var col = gv.Columns["notes"];
                col.HeaderText = "Примечания";
                col.FillWeight = 20;
            }

            foreach (DataGridViewColumn col in gv.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            gv.AutoResizeColumns();
        }

        // Горячие клавиши: Insert — добавить, Delete — удалить, F5/Ctrl+R — обновить, Enter — редактировать
        private void SuppliersForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                addSupplierButton_Click(addSupplierButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                deleteSupplierButton_Click(deleteSupplierButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F5 || (e.Control && e.KeyCode == Keys.R))
            {
                RefreshSuppliers();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                EditCurrentSupplier();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void addSupplierButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new SupplierEditForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                RefreshSuppliers();
        }

        private void deleteSupplierButton_Click(object? sender, EventArgs e)
        {
            if (suppliersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите поставщика для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (suppliersDataGridView.CurrentRow.DataBoundItem is not DataRowView rowView)
                return;

            var id = Convert.ToInt32(rowView.Row["id"]);

            var result = MessageBox.Show(
                "Удалить выбранного поставщика?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM supplier WHERE id = @id";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                RefreshSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления поставщика:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void suppliersDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            EditCurrentSupplier();
        }

        private void EditCurrentSupplier()
        {
            if (suppliersDataGridView.CurrentRow == null)
                return;

            if (suppliersDataGridView.CurrentRow.DataBoundItem is not DataRowView rowView)
                return;

            using var dlg = new SupplierEditForm(rowView.Row);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                RefreshSuppliers();
        }
    }
}
