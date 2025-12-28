using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class OrderItemEditForm : Form
    {
        private readonly int _orderId;
        private readonly int? _originalDishId; // null -> добавление, не null -> редактирование

        public OrderItemEditForm(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentOutOfRangeException(nameof(orderId));

            _orderId = orderId;
            _originalDishId = null;

            InitializeComponent();
        }

        public OrderItemEditForm(int orderId, int dishId, string dishName, int quantity, decimal price)
        {
            if (orderId <= 0)
                throw new ArgumentOutOfRangeException(nameof(orderId));
            if (dishId <= 0)
                throw new ArgumentOutOfRangeException(nameof(dishId));
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity));
            if (dishName is null)
                throw new ArgumentNullException(nameof(dishName));

            _orderId = orderId;
            _originalDishId = dishId;

            InitializeComponent();

            // режим редактирования: блюдо фиксировано
            dishComboBox.Enabled = false;

            quantityNumericUpDown.Minimum = 1;
            quantityNumericUpDown.Maximum = 1000;
            quantityNumericUpDown.Value = quantity;

            dishComboBox.DisplayMember = "Text";
            dishComboBox.ValueMember = "Value";
            dishComboBox.Items.Add(new { Text = dishName, Value = dishId });
            dishComboBox.SelectedIndex = 0;

            SetPriceAndTotal(price, quantity);
        }

        private void OrderItemEditForm_Load(object? sender, EventArgs e)
        {
            if (_originalDishId == null)
            {
                LoadDishes();

                quantityNumericUpDown.Minimum = 1;
                quantityNumericUpDown.Maximum = 1000;
                quantityNumericUpDown.Value = 1;
            }

            quantityNumericUpDown.ValueChanged += QuantityOrDishChanged;
            dishComboBox.SelectedIndexChanged += QuantityOrDishChanged;

            // первичный пересчёт, чтобы сумма соответствовала данным
            QuantityOrDishChanged(this, EventArgs.Empty);
        }

        private void LoadDishes()
        {
            const string sql = @"
                SELECT id, name, price
                FROM dish
                ORDER BY name";

            DataTable dt;
            try
            {
                dt = Db.Query(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка блюд:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            dishComboBox.DisplayMember = "name";
            dishComboBox.ValueMember = "id";
            dishComboBox.DataSource = dt;

            if (dt.Rows.Count > 0)
                dishComboBox.SelectedIndex = 0;
        }

        private void QuantityOrDishChanged(object? sender, EventArgs e)
        {
            if (dishComboBox.SelectedItem == null)
                return;

            var price = GetCurrentDishPrice();
            if (price < 0)
                price = 0;

            var qty = (int)quantityNumericUpDown.Value;
            if (qty <= 0)
                qty = 1;

            SetPriceAndTotal(price, qty);
        }

        private void SetPriceAndTotal(decimal price, int quantity)
        {
            var culture = CultureInfo.CurrentCulture;
            priceTextBox.Text = price.ToString("N2", culture);
            totalTextBox.Text = (price * quantity).ToString("N2", culture);
        }

        private decimal GetCurrentDishPrice()
        {
            if (dishComboBox.SelectedItem is DataRowView rowView)
                return Convert.ToDecimal(rowView.Row["price"]);

            if (decimal.TryParse(priceTextBox.Text, NumberStyles.Any,
                    CultureInfo.CurrentCulture, out var p))
                return p;

            return 0m;
        }

        private bool ValidateInput(out int dishId, out int quantity, out decimal price)
        {
            dishId = 0;
            quantity = 0;
            price = 0m;

            if (dishComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите блюдо.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (quantityNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // определяем блюдо и цену
            if (dishComboBox.SelectedItem is DataRowView rowView)
            {
                dishId = Convert.ToInt32(rowView.Row["id"]);
                price = Convert.ToDecimal(rowView.Row["price"]);
            }
            else
            {
                if (_originalDishId == null)
                {
                    MessageBox.Show("Не удалось определить блюдо.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                dishId = _originalDishId.Value;

                if (!decimal.TryParse(priceTextBox.Text, NumberStyles.Any,
                        CultureInfo.CurrentCulture, out price))
                {
                    MessageBox.Show("Некорректная цена блюда.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            quantity = (int)quantityNumericUpDown.Value;

            // проверка на дубликат блюда в заказе (только при добавлении или смене блюда)
            if (_originalDishId == null || _originalDishId != dishId)
            {
                const string checkSql = @"
                    SELECT COUNT(*)
                    FROM order_item
                    WHERE order_id = @order_id AND dish_id = @dish_id";

                try
                {
                    int checkDishId = dishId; // копия для замыкания

                    var dt = Db.Query(checkSql, cmd =>
                    {
                        cmd.Parameters.AddWithValue("@order_id", _orderId);
                        cmd.Parameters.AddWithValue("@dish_id", checkDishId);
                    });

                    var count = Convert.ToInt32(dt.Rows[0][0]);
                    if (count > 0)
                    {
                        MessageBox.Show("Это блюдо уже есть в заказе. Отредактируйте существующую позицию.", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка проверки дубликатов позиции:\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out var dishId, out var qty, out var price))
            {
                DialogResult = DialogResult.None;
                return;
            }

            int saveDishId = dishId;   // копии для лямбд
            int saveQty = qty;
            decimal savePrice = price;

            try
            {
                if (_originalDishId == null)
                {
                    const string insertSql = @"
                        INSERT INTO order_item (order_id, dish_id, quantity, price_at_order)
                        VALUES (@order_id, @dish_id, @quantity, @price)";

                    Db.Execute(insertSql, cmd =>
                    {
                        cmd.Parameters.AddWithValue("@order_id", _orderId);
                        cmd.Parameters.AddWithValue("@dish_id", saveDishId);
                        cmd.Parameters.AddWithValue("@quantity", saveQty);
                        cmd.Parameters.AddWithValue("@price", savePrice);
                    });
                }
                else
                {
                    const string updateSql = @"
                        UPDATE order_item
                        SET quantity       = @quantity,
                            price_at_order = @price
                        WHERE order_id = @order_id AND dish_id = @dish_id";

                    Db.Execute(updateSql, cmd =>
                    {
                        cmd.Parameters.AddWithValue("@order_id", _orderId);
                        cmd.Parameters.AddWithValue("@dish_id", saveDishId);
                        cmd.Parameters.AddWithValue("@quantity", saveQty);
                        cmd.Parameters.AddWithValue("@price", savePrice);
                    });
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения позиции:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
