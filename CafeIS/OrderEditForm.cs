using System;
using System.Data;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class OrderEditForm : Form
    {
        private readonly DataRow? _row; // null = новый заказ

        public OrderEditForm()
        {
            InitializeComponent();
        }

        public OrderEditForm(DataRow row) : this()
        {
            _row = row ?? throw new ArgumentNullException(nameof(row));
        }

        private void OrderEditForm_Load(object? sender, EventArgs e)
        {
            if (!LoadEmployeesToCombo())
                return;

            if (_row != null)
                LoadFromRow();
            else
                InitDefaults();
        }

        private bool LoadEmployeesToCombo()
        {
            const string sql = @"
                SELECT id,
                       last_name || ' ' || first_name AS fullname
                FROM employee
                ORDER BY last_name, first_name";

            try
            {
                var dt = Db.Query(sql);
                employeeComboBox.DisplayMember = "fullname";
                employeeComboBox.ValueMember = "id";
                employeeComboBox.DataSource = dt;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult = DialogResult.Cancel;
                Close();
                return false;
            }
        }

        private void InitDefaults()
        {
            orderDatePicker.Value = DateTime.Now;
            tableNumberNumeric.Value = 1;
            totalAmountNumeric.Value = 0;

            if (statusComboBox.Items.Count > 0)
                statusComboBox.SelectedIndex = 0;

            if (paymentTypeComboBox.Items.Count > 0)
                paymentTypeComboBox.SelectedIndex = 0;
        }

        private void LoadFromRow()
        {
            if (_row == null)
                return;

            orderDatePicker.Value = Convert.ToDateTime(_row["order_date"]);
            tableNumberNumeric.Value = Convert.ToDecimal(_row["table_number"]);
            totalAmountNumeric.Value = Convert.ToDecimal(_row["total_amount"]);
            statusComboBox.Text = _row["status"]?.ToString() ?? string.Empty;
            paymentTypeComboBox.Text = _row["payment_type"]?.ToString() ?? string.Empty;

            const string sql = "SELECT employee_id FROM order_header WHERE id = @id";
            var id = Convert.ToInt32(_row["id"]);

            try
            {
                var dt = Db.Query(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                if (dt.Rows.Count == 1 && dt.Rows[0]["employee_id"] != DBNull.Value)
                    employeeComboBox.SelectedValue = Convert.ToInt32(dt.Rows[0]["employee_id"]);
            }
            catch
            {
                // оставляем текущий/первый выбранный сотрудник
            }
        }

        private void okButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            if (_row == null)
                InsertOrder();
            else
                UpdateOrder();
        }

        private bool ValidateInput()
        {
            if (tableNumberNumeric.Value <= 0)
            {
                MessageBox.Show("Номер столика должен быть больше 0.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // дата не может быть в будущем
            if (orderDatePicker.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Дата заказа не может быть в будущем.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (employeeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(statusComboBox.Text))
            {
                MessageBox.Show("Укажите статус заказа.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(paymentTypeComboBox.Text))
            {
                MessageBox.Show("Укажите тип оплаты.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private int GetSelectedEmployeeId()
        {
            if (employeeComboBox.SelectedValue == null)
                throw new InvalidOperationException("Сотрудник не выбран.");

            return Convert.ToInt32(employeeComboBox.SelectedValue);
        }

        private void InsertOrder()
        {
            const string sql = @"
                INSERT INTO order_header
                    (employee_id, table_number, status, order_date, total_amount, payment_type)
                VALUES
                    (@employeeid, @tablenumber, @status, @orderdate, 0, @paymenttype)
                RETURNING id;";

            try
            {
                var dt = Db.Query(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@employeeid", GetSelectedEmployeeId());
                    cmd.Parameters.AddWithValue("@tablenumber", (int)tableNumberNumeric.Value);
                    cmd.Parameters.AddWithValue("@status", statusComboBox.Text);
                    cmd.Parameters.AddWithValue("@orderdate", orderDatePicker.Value);
                    cmd.Parameters.AddWithValue("@paymenttype", paymentTypeComboBox.Text);
                });

                if (dt.Rows.Count != 1)
                    throw new InvalidOperationException("Не удалось получить идентификатор нового заказа.");

                var newOrderId = Convert.ToInt32(dt.Rows[0]["id"]);

                using (var itemsForm = new OrderItemsForm(newOrderId))
                {
                    // ждём, пока пользователь введёт позиции
                    var result = itemsForm.ShowDialog(this);

                    if (result != DialogResult.OK)
                    {
                        // пользователь передумал добавлять позиции — удаляем пустой заказ
                        Db.Execute("DELETE FROM order_header WHERE id = @id",
                            cmd => cmd.Parameters.AddWithValue("@id", newOrderId));

                        MessageBox.Show("Заказ без позиций не сохраняется.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                // перечитываем сумму после работы формы позиций
                var sumDt = Db.Query(
                    "SELECT total_amount FROM order_header WHERE id = @id",
                    cmd => cmd.Parameters.AddWithValue("@id", newOrderId));

                if (sumDt.Rows.Count != 1 ||
                    Convert.ToDecimal(sumDt.Rows[0]["total_amount"]) <= 0)
                {
                    // позиций в итоге нет — удаляем заголовок
                    Db.Execute("DELETE FROM order_header WHERE id = @id",
                        cmd => cmd.Parameters.AddWithValue("@id", newOrderId));

                    MessageBox.Show("Заказ без позиций не сохраняется.", "Проверка",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrder()
        {
            if (_row == null)
                return;

            const string sql = @"
                UPDATE order_header
                SET employee_id  = @employeeid,
                    table_number = @tablenumber,
                    status       = @status,
                    order_date   = @orderdate,
                    payment_type = @paymenttype
                WHERE id = @id;";

            try
            {
                Db.Execute(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(_row["id"]));
                    cmd.Parameters.AddWithValue("@employeeid", GetSelectedEmployeeId());
                    cmd.Parameters.AddWithValue("@tablenumber", (int)tableNumberNumeric.Value);
                    cmd.Parameters.AddWithValue("@status", statusComboBox.Text);
                    cmd.Parameters.AddWithValue("@orderdate", orderDatePicker.Value);
                    cmd.Parameters.AddWithValue("@paymenttype", paymentTypeComboBox.Text);
                });

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления заказа:\n" + ex.Message,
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
