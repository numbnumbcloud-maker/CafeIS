using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
        {
            InitializeComponent();

            GridStyler.ApplyDefaultStyle(employeesDataGridView);

            employeesDataGridView.ReadOnly = true;
            employeesDataGridView.EditMode = DataGridViewEditMode.EditProgrammatically;
            employeesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            employeesDataGridView.MultiSelect = false;
            employeesDataGridView.AllowUserToResizeRows = false;
            employeesDataGridView.RowHeadersVisible = false;

            Load += EmployeesForm_Load;
            KeyPreview = true;
            KeyDown += EmployeesForm_KeyDown;

            employeesDataGridView.DataError += (_, e) => e.ThrowException = false;
            employeesDataGridView.CellDoubleClick += employeesDataGridView_CellDoubleClick;
        }

        private void EmployeesForm_Load(object? sender, EventArgs e) => LoadEmployees();

        private void LoadEmployees()
        {
            const string sql = @"
                SELECT id,
                       last_name,
                       first_name,
                       middle_name,
                       position,
                       hire_date,
                       phone
                FROM employee
                ORDER BY last_name, first_name";

            DataTable dt;
            try
            {
                dt = Db.Query(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            employeesDataGridView.DataSource = dt;
            SetupEmployeeColumns();
            Text = $"Сотрудники (записей: {employeesDataGridView.Rows.Count})";
        }

        private void SetupEmployeeColumns()
        {
            var gv = employeesDataGridView;

            if (gv.Columns.Contains("id"))
                gv.Columns["id"].Visible = false;

            void SetupText(string name, string header, float fill)
            {
                if (!gv.Columns.Contains(name)) return;
                var col = gv.Columns[name];
                col.HeaderText = header;
                col.FillWeight = fill;
                col.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            SetupText("last_name", "Фамилия", 25);
            SetupText("first_name", "Имя", 20);
            SetupText("middle_name", "Отчество", 20);
            SetupText("position", "Должность", 15);

            if (gv.Columns.Contains("position"))
            {
                gv.Columns["position"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (gv.Columns.Contains("hire_date"))
            {
                var col = gv.Columns["hire_date"];
                col.HeaderText = "Дата приёма";
                col.DefaultCellStyle.Format = "dd.MM.yyyy";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 12;
                col.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            if (gv.Columns.Contains("phone"))
            {
                var col = gv.Columns["phone"];
                col.HeaderText = "Телефон";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 8;
                col.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gv.AutoResizeColumns();
        }

        // Insert – добавить, Delete – удалить, Ctrl+R – обновить
        private void EmployeesForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                addEmployeeButton_Click(addEmployeeButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                deleteEmployeeButton_Click(deleteEmployeeButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.R)
            {
                LoadEmployees();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void addEmployeeButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new EmployeeEditForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadEmployees();
        }

        private void deleteEmployeeButton_Click(object? sender, EventArgs e)
        {
            if (employeesDataGridView.CurrentRow?.Cells["id"].Value is not int id)
            {
                MessageBox.Show("Выберите сотрудника для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = employeesDataGridView.CurrentRow;
            var last = row.Cells["last_name"]?.Value?.ToString() ?? string.Empty;
            var first = row.Cells["first_name"]?.Value?.ToString() ?? string.Empty;
            var name = $"{last} {first}".Trim();

            var result = MessageBox.Show(
                $"Удалить сотрудника «{name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM employee WHERE id = @id";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления сотрудника:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Двойной клик по строке — редактирование
        private void employeesDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = employeesDataGridView.Rows[e.RowIndex];
            if (row.DataBoundItem is not DataRowView rowView)
                return;

            using var dlg = new EmployeeEditForm(rowView.Row);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadEmployees();
        }
    }
}
