using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class OrdersForm : Form
    {
        private bool _columnsInitialized;

        public OrdersForm()
        {
            InitializeComponent();
            GridStyler.ApplyDefaultStyle(ordersDataGridView);

            KeyPreview = true;
            KeyDown += OrdersForm_KeyDown;

            ordersDataGridView.DataError += (_, e) => e.ThrowException = false;

            // фильтры по умолчанию
            if (fromDatePicker != null && toDatePicker != null)
            {
                fromDatePicker.Value = DateTime.Today;
                toDatePicker.Value = DateTime.Today;
            }

            if (statusFilterComboBox != null && statusFilterComboBox.Items.Count > 0)
                statusFilterComboBox.SelectedIndex = 0;
        }

        private void OrdersForm_Load(object? sender, EventArgs e)
        {
            LoadOrders();
        }

        // ---------------- ФИЛЬТРАЦИЯ ----------------

        private void LoadOrders()
        {
            var sql = @"
                SELECT oh.id,
                       oh.order_date,
                       oh.table_number,
                       e.last_name || ' ' || e.first_name AS employee,
                       oh.status,
                       oh.total_amount,
                       oh.payment_type
                FROM order_header oh
                LEFT JOIN employee e ON e.id = oh.employee_id
                WHERE 1 = 1";

            var paramActions = new List<Action<IDbCommand>>();

            // фильтр по дате
            if (fromDatePicker != null && toDatePicker != null)
            {
                var from = fromDatePicker.Value.Date;
                var to = toDatePicker.Value.Date.AddDays(1).AddTicks(-1);

                sql += " AND oh.order_date BETWEEN @from AND @to";
                paramActions.Add(cmd =>
                {
                    var pFrom = cmd.CreateParameter();
                    pFrom.ParameterName = "@from";
                    pFrom.Value = from;
                    cmd.Parameters.Add(pFrom);

                    var pTo = cmd.CreateParameter();
                    pTo.ParameterName = "@to";
                    pTo.Value = to;
                    cmd.Parameters.Add(pTo);
                });
            }

            // фильтр по статусу
            if (statusFilterComboBox is { SelectedItem: string status } &&
                !string.Equals(status, "Все", StringComparison.OrdinalIgnoreCase))
            {
                sql += " AND oh.status = @status";
                paramActions.Add(cmd =>
                {
                    var pStatus = cmd.CreateParameter();
                    pStatus.ParameterName = "@status";
                    pStatus.Value = status;
                    cmd.Parameters.Add(pStatus);
                });
            }

            sql += " ORDER BY oh.order_date DESC, oh.id DESC";

            try
            {
                var dt = Db.Query(sql, cmd =>
                {
                    foreach (var a in paramActions)
                        a(cmd);
                });

                ordersDataGridView.DataSource = dt;
                Text = $"Заказы (записей: {ordersDataGridView.Rows.Count})";

                if (!_columnsInitialized)
                {
                    SetupOrderColumns();
                    _columnsInitialized = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupOrderColumns()
        {
            var gv = ordersDataGridView;

            if (gv.Columns.Contains("id"))
                gv.Columns["id"].Visible = false;

            if (gv.Columns.Contains("order_date"))
            {
                var col = gv.Columns["order_date"];
                col.HeaderText = "Дата и время";
                col.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 20;
            }

            if (gv.Columns.Contains("table_number"))
            {
                var col = gv.Columns["table_number"];
                col.HeaderText = "Столик";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 10;
            }

            if (gv.Columns.Contains("employee"))
            {
                var col = gv.Columns["employee"];
                col.HeaderText = "Сотрудник";
                col.FillWeight = 25;
            }

            if (gv.Columns.Contains("status"))
            {
                var col = gv.Columns["status"];
                col.HeaderText = "Статус";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 15;
            }

            if (gv.Columns.Contains("total_amount"))
            {
                var col = gv.Columns["total_amount"];
                col.HeaderText = "Сумма";
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.FillWeight = 15;
            }

            if (gv.Columns.Contains("payment_type"))
            {
                var col = gv.Columns["payment_type"];
                col.HeaderText = "Оплата";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 15;
            }

            foreach (DataGridViewColumn col in gv.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gv.AutoResizeColumns();
        }

        // ---------------- БЛОКИРОВКА ПО СТАТУСУ ----------------

        private string? GetCurrentOrderStatus()
        {
            if (ordersDataGridView.CurrentRow == null)
                return null;

            var cell = ordersDataGridView.CurrentRow.Cells["status"];
            return cell?.Value?.ToString();
        }

        private static bool IsOrderLockedForEdit(string? status) =>
            status is "Выполнен" or "Оплачен" or "Отменён";

        // Горячие клавиши: Insert – добавить, Delete – удалить, Ctrl+R – обновить, Enter/двойной клик – редактировать
        private void OrdersForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                addOrderButton_Click(addOrderButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                deleteOrderButton_Click(deleteOrderButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.R)
            {
                LoadOrders();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                editOrderButton_Click(editOrderButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void addOrderButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new OrderEditForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadOrders();
        }

        private void editOrderButton_Click(object? sender, EventArgs e)
        {
            if (ordersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для редактирования.", "Редактирование",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var status = GetCurrentOrderStatus();
            if (IsOrderLockedForEdit(status))
            {
                MessageBox.Show("Нельзя редактировать заказ в данном статусе.",
                    "Редактирование запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ordersDataGridView.CurrentRow.DataBoundItem is not DataRowView rowView)
                return;

            using var dlg = new OrderEditForm(rowView.Row);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadOrders();
        }

        private void deleteOrderButton_Click(object? sender, EventArgs e)
        {
            if (ordersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var status = GetCurrentOrderStatus();
            if (IsOrderLockedForEdit(status))
            {
                MessageBox.Show("Нельзя удалять заказ в данном статусе.",
                    "Удаление запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = ordersDataGridView.CurrentRow;
            if (row?.Cells["id"].Value == null)
                return;

            var id = Convert.ToInt32(row.Cells["id"].Value);

            const string checkSql = @"
                SELECT COUNT(*)
                FROM order_item
                WHERE order_id = @id";

            try
            {
                var dt = Db.Query(checkSql, cmd => cmd.Parameters.AddWithValue("@id", id));
                var itemsCount = dt.Rows.Count > 0 ? Convert.ToInt64(dt.Rows[0][0]) : 0;

                if (itemsCount > 0)
                {
                    MessageBox.Show(
                        "Нельзя удалить заказ, у которого есть позиции.\n" +
                        "Сначала удалите позиции заказа.",
                        "Удаление запрещено",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка проверки позиций заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                "Удалить выбранный заказ?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM order_header WHERE id = @id";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ordersDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            editOrderButton_Click(editOrderButton, EventArgs.Empty);
        }

        private void orderItemsButton_Click(object? sender, EventArgs e)
        {
            if (ordersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ.", "Позиции заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = ordersDataGridView.CurrentRow;
            if (row?.Cells["id"].Value == null)
                return;

            var orderId = Convert.ToInt32(row.Cells["id"].Value);
            var status = GetCurrentOrderStatus();
            var locked = IsOrderLockedForEdit(status);

            using var dlg = new OrderItemsForm(orderId, locked);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadOrders();
        }
    }
}
