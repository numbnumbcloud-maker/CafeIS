#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    public partial class IngredientsForm : Form
    {
        private SplitContainer splitContainer = null!;

        private Panel topPanel = null!;
        private Button addIngredientButton = null!;
        private Button deleteIngredientButton = null!;
        private DataGridView ingredientsDataGridView = null!;

        private Panel purchasesTopPanel = null!;
        private Button addPurchaseButton = null!;
        private Button deletePurchaseButton = null!;
        private DataGridView purchasesDataGridView = null!;

        private const int DesiredTop = 330;

        public IngredientsForm()
        {
            InitializeComponent();

            BuildUi();

            Load += IngredientsForm_Load;
            Shown += IngredientsForm_Shown;
            Resize += (_, __) => ApplySafeSplitterDistance(splitContainer.SplitterDistance);

            ingredientsDataGridView.CellDoubleClick += ingredientsDataGridView_CellDoubleClick;
            purchasesDataGridView.CellDoubleClick += purchasesDataGridView_CellDoubleClick;

            KeyPreview = true;
            KeyDown += IngredientsForm_KeyDown;

            ingredientsDataGridView.DataError += (_, e) => e.ThrowException = false;
            purchasesDataGridView.DataError += (_, e) => e.ThrowException = false;

            GridStyler.ApplyDefaultStyle(ingredientsDataGridView);
            GridStyler.ApplyDefaultStyle(purchasesDataGridView);
        }

        private void BuildUi()
        {
            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var panelBack = Color.FromArgb(245, 240, 232);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);

            BackColor = formBack;
            ForeColor = textColor;

            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterWidth = 6,
                Panel1MinSize = 1,
                Panel2MinSize = 1,
                BackColor = formBack
            };

            try { splitContainer.SplitterDistance = 1; } catch { }

            // Верх (ингредиенты)
            topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(12, 10, 12, 10),
                BackColor = panelBack
            };

            addIngredientButton = new Button
            {
                Location = new Point(12, 12),
                Size = new Size(210, 34),
                Text = "Добавить &ингредиент",
                FlatStyle = FlatStyle.Flat,
                BackColor = primary,
                ForeColor = Color.White
            };
            addIngredientButton.FlatAppearance.BorderSize = 0;
            addIngredientButton.Click += addIngredientButton_Click;

            deleteIngredientButton = new Button
            {
                Location = new Point(232, 12),
                Size = new Size(210, 34),
                Text = "Уда&лить ингредиент",
                FlatStyle = FlatStyle.Flat,
                BackColor = danger,
                ForeColor = Color.White
            };
            deleteIngredientButton.FlatAppearance.BorderSize = 0;
            deleteIngredientButton.Click += deleteIngredientButton_Click;

            topPanel.Controls.Add(addIngredientButton);
            topPanel.Controls.Add(deleteIngredientButton);

            ingredientsDataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Низ (закупки)
            purchasesTopPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(12, 10, 12, 10),
                BackColor = panelBack
            };

            addPurchaseButton = new Button
            {
                Location = new Point(12, 12),
                Size = new Size(210, 34),
                Text = "Добавить &закупку",
                FlatStyle = FlatStyle.Flat,
                BackColor = primary,
                ForeColor = Color.White
            };
            addPurchaseButton.FlatAppearance.BorderSize = 0;
            addPurchaseButton.Click += addPurchaseButton_Click;

            deletePurchaseButton = new Button
            {
                Location = new Point(232, 12),
                Size = new Size(210, 34),
                Text = "Уда&лить закупку",
                FlatStyle = FlatStyle.Flat,
                BackColor = danger,
                ForeColor = Color.White
            };
            deletePurchaseButton.FlatAppearance.BorderSize = 0;
            deletePurchaseButton.Click += deletePurchaseButton_Click;

            purchasesTopPanel.Controls.Add(addPurchaseButton);
            purchasesTopPanel.Controls.Add(deletePurchaseButton);

            purchasesDataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            splitContainer.Panel1.Controls.Add(ingredientsDataGridView);
            splitContainer.Panel1.Controls.Add(topPanel);

            splitContainer.Panel2.Controls.Add(purchasesDataGridView);
            splitContainer.Panel2.Controls.Add(purchasesTopPanel);

            Controls.Add(splitContainer);
        }

        private void IngredientsForm_Shown(object? sender, EventArgs e)
        {
            splitContainer.Panel1MinSize = 180;
            splitContainer.Panel2MinSize = 180;
            ApplySafeSplitterDistance(DesiredTop);
        }

        private void ApplySafeSplitterDistance(int desired)
        {
            try
            {
                int min = splitContainer.Panel1MinSize;
                int max = splitContainer.Height - splitContainer.Panel2MinSize - splitContainer.SplitterWidth;
                if (max < min) return;

                int safe = Math.Max(min, Math.Min(desired, max));
                if (splitContainer.SplitterDistance != safe)
                    splitContainer.SplitterDistance = safe;
            }
            catch
            {
                // ignore
            }
        }

        private void IngredientsForm_Load(object? sender, EventArgs e)
        {
            LoadIngredients();
            LoadPurchases();
            ApplySafeSplitterDistance(DesiredTop);
        }

        private void LoadIngredients()
        {
            const string sql = @"
SELECT
    i.id,
    i.supplier_id AS supplier_id,
    s.company_name AS company_name,
    i.name,
    COALESCE(i.stock_qty, 0) AS stock_qty
FROM public.ingredient i
LEFT JOIN public.supplier s ON s.id = i.supplier_id
ORDER BY i.id;";

            DataTable dt;
            try { dt = Db.Query(sql); }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ингредиентов:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ingredientsDataGridView.DataSource = dt;
            SetupIngredientColumns();
            UpdateTitle();
        }



        private void LoadPurchases()
        {
            // В дампе: productpurchase(purchasedate, ingredientid, supplierid, quantity, priceperunit) [file:309]
            const string sql = @"
SELECT
    p.id,
    p.purchasedate AS purchase_date,
    p.ingredientid AS ingredient_id,
    i.name AS ingredient_name,
    p.supplierid AS supplier_id,
    s.companyname AS supplier_name,
    p.quantity,
    p.priceperunit AS price_per_unit
FROM public.productpurchase p
JOIN public.ingredient i ON i.id = p.ingredientid
JOIN public.supplier  s ON s.id = p.supplierid
ORDER BY p.purchasedate DESC, p.id DESC;";

            DataTable dt;
            try { dt = Db.Query(sql); }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки закупок:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            purchasesDataGridView.DataSource = dt;
            SetupPurchaseColumns();
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            Text = $"Ингредиенты: {ingredientsDataGridView.RowCount} | Закупки: {purchasesDataGridView.RowCount}";
        }

        private void SetupIngredientColumns()
        {
            var gv = ingredientsDataGridView;

            if (gv.Columns.Contains("id"))
                gv.Columns["id"].Visible = false;

            if (gv.Columns.Contains("supplier_id"))
            {
                var col = gv.Columns["supplier_id"];
                col.HeaderText = "Поставщик (id)";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.FillWeight = 16;
            }

            if (gv.Columns.Contains("company_name"))
            {
                var col = gv.Columns["company_name"];
                col.HeaderText = "Поставщик";
                col.FillWeight = 34;
                col.ReadOnly = true;
            }

            if (gv.Columns.Contains("name"))
            {
                var col = gv.Columns["name"];
                col.HeaderText = "Ингредиент";
                col.FillWeight = 34;
            }

            if (gv.Columns.Contains("stock_qty"))
            {
                var col = gv.Columns["stock_qty"];
                col.HeaderText = "Остаток";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Format = "N3";
                col.FillWeight = 16;
                col.ReadOnly = true;
            }

            foreach (DataGridViewColumn col in gv.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            gv.AutoResizeColumns();
        }

        private void SetupPurchaseColumns()
        {
            var gv = purchasesDataGridView;

            if (gv.Columns.Contains("id"))
                gv.Columns["id"].Visible = false;

            if (gv.Columns.Contains("ingredient_id"))
                gv.Columns["ingredient_id"].Visible = false;

            if (gv.Columns.Contains("supplier_id"))
                gv.Columns["supplier_id"].Visible = false;

            if (gv.Columns.Contains("purchase_date"))
            {
                var col = gv.Columns["purchase_date"];
                col.HeaderText = "Дата";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.DefaultCellStyle.Format = "dd.MM.yyyy";
                col.FillWeight = 18;
            }

            if (gv.Columns.Contains("ingredient_name"))
            {
                var col = gv.Columns["ingredient_name"];
                col.HeaderText = "Ингредиент";
                col.FillWeight = 28;
            }

            if (gv.Columns.Contains("supplier_name"))
            {
                var col = gv.Columns["supplier_name"];
                col.HeaderText = "Поставщик";
                col.FillWeight = 28;
            }

            if (gv.Columns.Contains("quantity"))
            {
                var col = gv.Columns["quantity"];
                col.HeaderText = "Кол-во";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Format = "N2";
                col.FillWeight = 13;
            }

            if (gv.Columns.Contains("price_per_unit"))
            {
                var col = gv.Columns["price_per_unit"];
                col.HeaderText = "Цена/ед.";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Format = "N2";
                col.FillWeight = 13;
            }

            foreach (DataGridViewColumn col in gv.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            gv.AutoResizeColumns();
        }

        private void IngredientsForm_KeyDown(object? sender, KeyEventArgs e)
        {
            bool purchasesFocused = purchasesDataGridView.Focused || purchasesDataGridView.ContainsFocus;

            if (e.KeyCode == Keys.Insert)
            {
                if (purchasesFocused) addPurchaseButton_Click(addPurchaseButton, EventArgs.Empty);
                else addIngredientButton_Click(addIngredientButton, EventArgs.Empty);

                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Delete)
            {
                if (purchasesFocused) deletePurchaseButton_Click(deletePurchaseButton, EventArgs.Empty);
                else deleteIngredientButton_Click(deleteIngredientButton, EventArgs.Empty);

                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.R)
            {
                LoadIngredients();
                LoadPurchases();
                ApplySafeSplitterDistance(DesiredTop);

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void addIngredientButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new IngredientEditForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadIngredients();
        }

        private void deleteIngredientButton_Click(object? sender, EventArgs e)
        {
            if (ingredientsDataGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                MessageBox.Show("Выберите ингредиент для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(rowView.Row["id"]);

            if (MessageBox.Show("Удалить выбранный ингредиент?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM public.ingredient WHERE id = @id;";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                LoadIngredients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления ингредиента:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ingredientsDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (ingredientsDataGridView.Rows[e.RowIndex].DataBoundItem is not DataRowView rowView) return;

            using var dlg = new IngredientEditForm(rowView.Row);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadIngredients();
        }

        private void addPurchaseButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new PurchaseEditForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadPurchases();
        }

        private void deletePurchaseButton_Click(object? sender, EventArgs e)
        {
            if (purchasesDataGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                MessageBox.Show("Выберите закупку для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(rowView.Row["id"]);

            if (MessageBox.Show("Удалить выбранную закупку?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM public.productpurchase WHERE id = @id;";

            try
            {
                Db.Execute(sql, cmd => cmd.Parameters.AddWithValue("@id", id));
                LoadPurchases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления закупки:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void purchasesDataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (purchasesDataGridView.Rows[e.RowIndex].DataBoundItem is not DataRowView rowView) return;

            using var dlg = new PurchaseEditForm(rowView.Row);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                LoadPurchases();
        }
    }
}
