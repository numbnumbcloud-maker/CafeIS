#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class OrdersForm
    {
        private System.ComponentModel.IContainer? components = null;

        private DataGridView ordersDataGridView = null!;
        private Panel topPanel = null!;
        private Button addOrderButton = null!;
        private Button editOrderButton = null!;
        private Button deleteOrderButton = null!;
        private Button refreshButton = null!;
        private Button orderItemsButton = null!;

        // фильтры
        private Label fromLabel = null!;
        private Label toLabel = null!;
        private Label statusFilterLabel = null!;
        private DateTimePicker fromDatePicker = null!;
        private DateTimePicker toDatePicker = null!;
        private ComboBox statusFilterComboBox = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ordersDataGridView = new DataGridView();
            topPanel = new Panel();
            addOrderButton = new Button();
            editOrderButton = new Button();
            deleteOrderButton = new Button();
            refreshButton = new Button();
            orderItemsButton = new Button();
            fromLabel = new Label();
            fromDatePicker = new DateTimePicker();
            toLabel = new Label();
            toDatePicker = new DateTimePicker();
            statusFilterLabel = new Label();
            statusFilterComboBox = new ComboBox();

            ((System.ComponentModel.ISupportInitialize)ordersDataGridView).BeginInit();
            topPanel.SuspendLayout();
            SuspendLayout();

            // базовые цвета
            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

            // topPanel
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 80;
            topPanel.BackColor = formBack;
            topPanel.Padding = new Padding(10);
            topPanel.TabIndex = 0;

            // --- кнопки действий ---
            var btnTop = 10;
            var btnHeight = 34;
            var btnSpacing = 8;

            // addOrderButton
            addOrderButton.Location = new Point(10, btnTop);
            addOrderButton.Size = new Size(150, btnHeight);
            addOrderButton.Name = "addOrderButton";
            addOrderButton.Text = "До&бавить (Ins)";
            addOrderButton.BackColor = primary;
            addOrderButton.ForeColor = Color.White;
            addOrderButton.FlatStyle = FlatStyle.Flat;
            addOrderButton.FlatAppearance.BorderSize = 0;
            addOrderButton.Font = baseFont;
            addOrderButton.TabIndex = 0;
            addOrderButton.Click += addOrderButton_Click;

            // editOrderButton
            editOrderButton.Location = new Point(addOrderButton.Right + btnSpacing, btnTop);
            editOrderButton.Size = new Size(120, btnHeight);
            editOrderButton.Name = "editOrderButton";
            editOrderButton.Text = "&Изменить";
            editOrderButton.BackColor = primary;
            editOrderButton.ForeColor = Color.White;
            editOrderButton.FlatStyle = FlatStyle.Flat;
            editOrderButton.FlatAppearance.BorderSize = 0;
            editOrderButton.Font = baseFont;
            editOrderButton.TabIndex = 1;
            editOrderButton.Click += editOrderButton_Click;

            // deleteOrderButton
            deleteOrderButton.Location = new Point(editOrderButton.Right + btnSpacing, btnTop);
            deleteOrderButton.Size = new Size(130, btnHeight);
            deleteOrderButton.Name = "deleteOrderButton";
            deleteOrderButton.Text = "Уда&лить (Del)";
            deleteOrderButton.BackColor = danger;
            deleteOrderButton.ForeColor = Color.White;
            deleteOrderButton.FlatStyle = FlatStyle.Flat;
            deleteOrderButton.FlatAppearance.BorderSize = 0;
            deleteOrderButton.Font = baseFont;
            deleteOrderButton.TabIndex = 2;
            deleteOrderButton.Click += deleteOrderButton_Click;

            // orderItemsButton
            orderItemsButton.Location = new Point(deleteOrderButton.Right + btnSpacing, btnTop);
            orderItemsButton.Size = new Size(110, btnHeight);
            orderItemsButton.Name = "orderItemsButton";
            orderItemsButton.Text = "П&озиции…";
            orderItemsButton.BackColor = primary;
            orderItemsButton.ForeColor = Color.White;
            orderItemsButton.FlatStyle = FlatStyle.Flat;
            orderItemsButton.FlatAppearance.BorderSize = 0;
            orderItemsButton.Font = baseFont;
            orderItemsButton.TabIndex = 3;
            orderItemsButton.Click += orderItemsButton_Click;

            // refreshButton
            refreshButton.Location = new Point(orderItemsButton.Right + btnSpacing, btnTop);
            refreshButton.Size = new Size(170, btnHeight);
            refreshButton.Name = "refreshButton";
            refreshButton.Text = "Обновить (Ctrl+R)";
            refreshButton.BackColor = primary;
            refreshButton.ForeColor = Color.White;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderSize = 0;
            refreshButton.Font = baseFont;
            refreshButton.TabIndex = 4;
            refreshButton.Click += refreshButton_Click;

            var filtersTop = 45;

            // fromLabel
            fromLabel.AutoSize = true;
            fromLabel.Location = new Point(10, filtersTop + 3);
            fromLabel.Name = "fromLabel";
            fromLabel.Text = "С:";

            // fromDatePicker
            fromDatePicker.Format = DateTimePickerFormat.Short;
            fromDatePicker.Location = new Point(35, filtersTop);
            fromDatePicker.Width = 120;
            fromDatePicker.Name = "fromDatePicker";
            fromDatePicker.TabIndex = 5;
            fromDatePicker.ValueChanged += (_, _) => LoadOrders();

            // toLabel
            toLabel.AutoSize = true;
            toLabel.Location = new Point(170, filtersTop + 3);
            toLabel.Name = "toLabel";
            toLabel.Text = "По:";

            // toDatePicker
            toDatePicker.Format = DateTimePickerFormat.Short;
            toDatePicker.Location = new Point(205, filtersTop);
            toDatePicker.Width = 120;
            toDatePicker.Name = "toDatePicker";
            toDatePicker.TabIndex = 6;
            toDatePicker.ValueChanged += (_, _) => LoadOrders();

            // statusFilterLabel
            statusFilterLabel.AutoSize = true;
            statusFilterLabel.Location = new Point(340, filtersTop + 3);
            statusFilterLabel.Name = "statusFilterLabel";
            statusFilterLabel.Text = "Статус:";

            // statusFilterComboBox
            statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilterComboBox.Location = new Point(400, filtersTop);
            statusFilterComboBox.Width = 180;
            statusFilterComboBox.Name = "statusFilterComboBox";
            statusFilterComboBox.TabIndex = 7;
            statusFilterComboBox.Items.AddRange(new object[]
            {
                "Все",
                "Новый",
                "Принят",
                "Готовится",
                "Выполнен",
                "Оплачен",
                "Отменён"
            });
            statusFilterComboBox.SelectedIndexChanged += (_, _) => LoadOrders();

            // ordersDataGridView
            ordersDataGridView.AllowUserToAddRows = false;
            ordersDataGridView.AllowUserToDeleteRows = false;
            ordersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersDataGridView.Dock = DockStyle.Fill;
            ordersDataGridView.Margin = new Padding(0);
            ordersDataGridView.Name = "ordersDataGridView";
            ordersDataGridView.RowHeadersVisible = false;
            ordersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersDataGridView.MultiSelect = false;
            ordersDataGridView.ReadOnly = true;
            ordersDataGridView.BackgroundColor = formBack;
            ordersDataGridView.BorderStyle = BorderStyle.None;
            ordersDataGridView.GridColor = Color.FromArgb(220, 220, 220);
            ordersDataGridView.CellDoubleClick += ordersDataGridView_CellDoubleClick;

            // OrdersForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 690);
            Controls.Add(ordersDataGridView);
            Controls.Add(topPanel);
            Font = baseFont;
            Margin = new Padding(3, 5, 3, 5);
            Name = "OrdersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Заказы";
            BackColor = formBack;
            ForeColor = textColor;
            Load += OrdersForm_Load;

            // наполнение панели
            topPanel.Controls.Add(addOrderButton);
            topPanel.Controls.Add(editOrderButton);
            topPanel.Controls.Add(deleteOrderButton);
            topPanel.Controls.Add(orderItemsButton);
            topPanel.Controls.Add(refreshButton);
            topPanel.Controls.Add(fromLabel);
            topPanel.Controls.Add(fromDatePicker);
            topPanel.Controls.Add(toLabel);
            topPanel.Controls.Add(toDatePicker);
            topPanel.Controls.Add(statusFilterLabel);
            topPanel.Controls.Add(statusFilterComboBox);

            ((System.ComponentModel.ISupportInitialize)ordersDataGridView).EndInit();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }

        private void refreshButton_Click(object? sender, System.EventArgs e) => LoadOrders();

        #endregion
    }
}
