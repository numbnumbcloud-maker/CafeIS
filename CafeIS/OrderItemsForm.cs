using System;
using System.Data;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class OrderItemsForm : Form
    {
        private readonly int _orderId;
        private readonly bool _locked; // true -> только просмотр
        private bool _columnsInitialized;

        public OrderItemsForm(int orderId, bool locked = false)
        {
            if (orderId <= 0)
                throw new ArgumentOutOfRangeException(nameof(orderId));

            _orderId = orderId;
            _locked = locked;

            InitializeComponent();
            GridStyler.ApplyDefaultStyle(itemsDataGridView);

            KeyPreview = true;
            KeyDown += OrderItemsForm_KeyDown;

            // CellDoubleClick подписан в designer, здесь оставляем только DataError
            itemsDataGridView.DataError += (_, e) => e.ThrowException = false;
        }

        private void OrderItemsForm_Load(object? sender, EventArgs e)
        {
            LoadItems();

            if (_locked)
            {
                addButton.Enabled = false;
                editButton.Enabled = false;
                deleteButton.Enabled = false;
                Text = "Позиции заказа (только просмотр)";
            }
        }

        private void LoadItems()
        {
            const string sql = @"
                SELECT 
                       oi.order_id,
                       oi.dish_id,
                       d.name                          AS dish,
                       oi.quantity,
                       oi.price_at_order               AS price,
                       oi.quantity * oi.price_at_order AS line_total
                FROM order_item oi
                JOIN dish d ON d.id = oi.dish_id
                WHERE oi.order_id = @order_id
                ORDER BY oi.dish_id";

            try
            {
                var dt = Db.Query(sql, cmd => cmd.Parameters.AddWithValue("@order_id", _orderId));
                itemsDataGridView.DataSource = dt;

                if (!_columnsInitialized)
                {
                    SetupColumns();
                    _columnsInitialized = true;
                }

                RecalcOrderTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void SetupColumns()
        {
            var gv = itemsDataGridView;

            if (gv.Columns.Contains("order_id"))
                gv.Columns["order_id"].Visible = false;

            if (gv.Columns.Contains("dish_id"))
                gv.Columns["dish_id"].Visible = false;

            if (gv.Columns.Contains("dish"))
            {
                var col = gv.Columns["dish"];
                col.HeaderText = "Блюдо";
                col.FillWeight = 40;
            }

            if (gv.Columns.Contains("quantity"))
            {
                var col = gv.Columns["quantity"];
                col.HeaderText = "Кол-во";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 10;
            }

            if (gv.Columns.Contains("price"))
            {
                var col = gv.Columns["price"];
                col.HeaderText = "Цена";
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.FillWeight = 15;
            }

            if (gv.Columns.Contains("line_total"))
            {
                var col = gv.Columns["line_total"];
                col.HeaderText = "Сумма";
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.FillWeight = 15;
            }

            foreach (DataGridViewColumn col in gv.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            gv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gv.AutoResizeColumns();
        }

        // горячие клавиши: Insert/Enter – добавить, F2/двойной клик – редактировать, Delete – удалить, Esc – закрыть
        private void OrderItemsForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert && !_locked)
            {
                addButton_Click(addButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F2 && !_locked)
            {
                editButton_Click(editButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete && !_locked)
            {
                deleteButton_Click(deleteButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                closeButton_Click(closeButton, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // добавление позиции
        private void addButton_Click(object? sender, EventArgs e)
        {
            if (_locked) return;

            using var dlg = new OrderItemEditForm(_orderId);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadItems();
        }

        // редактирование позиции
        private void editButton_Click(object? sender, EventArgs e)
        {
            if (_locked) return;
            if (itemsDataGridView.CurrentRow == null)
                return;

            var row = itemsDataGridView.CurrentRow;
            if (row.Cells["dish_id"].Value is null)
                return;

            var dishId = Convert.ToInt32(row.Cells["dish_id"].Value);
            var dishName = Convert.ToString(row.Cells["dish"].Value) ?? string.Empty;
            var qty = Convert.ToInt32(row.Cells["quantity"].Value);
            var price = Convert.ToDecimal(row.Cells["price"].Value);

            using var dlg = new OrderItemEditForm(_orderId, dishId, dishName, qty, price);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadItems();
        }

        private void itemsDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _locked)
                return;

            editButton_Click(editButton, EventArgs.Empty);
        }

        private void deleteButton_Click(object? sender, EventArgs e)
        {
            if (_locked) return;
            if (itemsDataGridView.CurrentRow == null)
                return;

            var row = itemsDataGridView.CurrentRow;
            if (row.Cells["dish_id"].Value is null)
                return;

            var dishId = Convert.ToInt32(row.Cells["dish_id"].Value);

            var result = MessageBox.Show(
                "Удалить выбранную позицию?",
                "Удаление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            const string sql = @"
                DELETE FROM order_item 
                WHERE order_id = @order_id AND dish_id = @dish_id";

            try
            {
                Db.Execute(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@order_id", _orderId);
                    cmd.Parameters.AddWithValue("@dish_id", dishId);
                });
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления позиции:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void closeButton_Click(object? sender, EventArgs e)
        {
            // перед закрытием пересчитываем сумму и проверяем, есть ли вообще позиции
            RecalcOrderTotal();

            const string checkSql = @"
                SELECT COUNT(*) 
                FROM order_item
                WHERE order_id = @order_id";

            try
            {
                var dt = Db.Query(checkSql, cmd => cmd.Parameters.AddWithValue("@order_id", _orderId));
                var count = Convert.ToInt32(dt.Rows[0][0]);

                if (count <= 0 && !_locked)
                {
                    // нет позиций — считаем, что пользователь отказался от заказа
                    DialogResult = DialogResult.Cancel;
                }
                else
                {
                    DialogResult = DialogResult.OK;
                }
            }
            catch
            {
                // в случае ошибки проверки — пусть будет Cancel, чтобы не пропускать мусор
                DialogResult = DialogResult.Cancel;
            }

            Close();
        }

        private void RecalcOrderTotal()
        {
            const string sql = @"
                UPDATE order_header
                SET total_amount = COALESCE((
                    SELECT SUM(quantity * price_at_order)
                    FROM order_item
                    WHERE order_id = @order_id
                ), 0)
                WHERE id = @order_id";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@order_id", _orderId));
            }
            catch
            {
                // пересчёт суммы не критичен для работы формы
            }
        }
    }
}
