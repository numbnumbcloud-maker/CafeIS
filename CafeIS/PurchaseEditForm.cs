using System;
using System.Data;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class PurchaseEditForm : Form
    {
        private readonly DataRow? _editRow;
        private int? _purchaseId;

        public PurchaseEditForm()
        {
            InitializeComponent();
            _editRow = null;
        }

        public PurchaseEditForm(DataRow row)
        {
            InitializeComponent();
            _editRow = row;
        }

        private void PurchaseEditForm_Load(object sender, EventArgs e)
        {
            LoadLookups();

            if (_editRow != null)
                FillFromRow(_editRow);
            else
                purchaseDatePicker.Value = DateTime.Today;
        }

        private void LoadLookups()
        {
            // Ингредиенты
            var ing = Db.Query(@"
                SELECT id, name
                FROM public.ingredient
                ORDER BY name;
            ");

            ingredientComboBox.DisplayMember = "name";
            ingredientComboBox.ValueMember = "id";
            ingredientComboBox.DataSource = ing;

            // Поставщики
            var sup = Db.Query(@"
                SELECT id, company_name
                FROM public.supplier
                ORDER BY company_name;
            ");

            supplierComboBox.DisplayMember = "company_name";
            supplierComboBox.ValueMember = "id";
            supplierComboBox.DataSource = sup;
        }

        private static int ToInt(object v)
            => Convert.ToInt32(v);

        private static decimal ToDecimal(object v)
            => Convert.ToDecimal(v);

        private static DateTime ToPickerDateTime(object v)
        {
            // DateTimePicker.Value принимает DateTime [web:522]
            if (v is null || v is DBNull) return DateTime.Today;

            return v switch
            {
                DateTime dt => dt.Date,
                DateOnly d => d.ToDateTime(TimeOnly.MinValue),
                string s when DateTime.TryParse(s, out var dt2) => dt2.Date,
                _ => Convert.ToDateTime(v).Date
            };
        }

        private void FillFromRow(DataRow row)
        {
            _purchaseId = ToInt(row["id"]);

            ingredientComboBox.SelectedValue = ToInt(row["ingredient_id"]);
            supplierComboBox.SelectedValue = ToInt(row["supplier_id"]);

            // ВОТ ТУТ раньше падало: Convert.ToDateTime(DateOnly) => InvalidCastException
            purchaseDatePicker.Value = ToPickerDateTime(row["purchase_date"]);

            quantityUpDown.Value = ToDecimal(row["quantity"]);
            priceUpDown.Value = ToDecimal(row["price_per_unit"]);
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (ingredientComboBox.SelectedValue == null || supplierComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите ингредиент и поставщика.",
                    "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int ingredientId = ToInt(ingredientComboBox.SelectedValue);
            int supplierId = ToInt(supplierComboBox.SelectedValue);

            // Для PostgreSQL date лучше отправлять DateOnly [web:529]
            DateOnly purchaseDate = DateOnly.FromDateTime(purchaseDatePicker.Value);

            decimal qty = quantityUpDown.Value;
            decimal price = priceUpDown.Value;

            if (qty <= 0)
            {
                MessageBox.Show("Количество должно быть > 0.",
                    "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена должна быть > 0.",
                    "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (_purchaseId == null)
                {
                    const string ins = @"
                        INSERT INTO public.product_purchase
                            (ingredient_id, supplier_id, purchase_date, quantity, price_per_unit)
                        VALUES
                            (@ingredient_id, @supplier_id, @purchase_date, @quantity, @price_per_unit);
                    ";

                    Db.Execute(ins, cmd =>
                    {
                        cmd.Parameters.AddWithValue("@ingredient_id", ingredientId);
                        cmd.Parameters.AddWithValue("@supplier_id", supplierId);
                        cmd.Parameters.AddWithValue("@purchase_date", purchaseDate);
                        cmd.Parameters.AddWithValue("@quantity", qty);
                        cmd.Parameters.AddWithValue("@price_per_unit", price);
                    });
                }
                else
                {
                    const string upd = @"
                        UPDATE public.product_purchase
                        SET ingredient_id  = @ingredient_id,
                            supplier_id    = @supplier_id,
                            purchase_date  = @purchase_date,
                            quantity       = @quantity,
                            price_per_unit = @price_per_unit
                        WHERE id = @id;
                    ";

                    Db.Execute(upd, cmd =>
                    {
                        cmd.Parameters.AddWithValue("@id", _purchaseId.Value);
                        cmd.Parameters.AddWithValue("@ingredient_id", ingredientId);
                        cmd.Parameters.AddWithValue("@supplier_id", supplierId);
                        cmd.Parameters.AddWithValue("@purchase_date", purchaseDate);
                        cmd.Parameters.AddWithValue("@quantity", qty);
                        cmd.Parameters.AddWithValue("@price_per_unit", price);
                    });
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения закупки:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
