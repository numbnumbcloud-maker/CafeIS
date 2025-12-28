#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class OrderItemsForm
    {
        private System.ComponentModel.IContainer? components = null;

        private DataGridView itemsDataGridView = null!;
        private Panel topPanel = null!;
        private Button addButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button closeButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            itemsDataGridView = new DataGridView();
            topPanel = new Panel();
            addButton = new Button();
            editButton = new Button();
            deleteButton = new Button();
            closeButton = new Button();

            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)itemsDataGridView).BeginInit();
            SuspendLayout();

            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

            // OrderItemsForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Font = baseFont;
            Name = "OrderItemsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Позиции заказа";
            BackColor = formBack;
            ForeColor = textColor;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Load += OrderItemsForm_Load;

            // topPanel
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 56;
            topPanel.Padding = new Padding(12, 10, 12, 10);
            topPanel.BackColor = formBack;

            // кнопки
            var btnTop = 12;
            var btnHeight = 30;
            var btnSpacing = 8;

            // addButton
            addButton.Location = new Point(12, btnTop);
            addButton.Size = new Size(100, btnHeight);
            addButton.Name = "addButton";
            addButton.TabIndex = 0;
            addButton.Text = "До&бавить";
            addButton.BackColor = primary;
            addButton.ForeColor = Color.White;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Font = baseFont;
            addButton.Click += addButton_Click;

            // editButton
            editButton.Location = new Point(addButton.Right + btnSpacing, btnTop);
            editButton.Size = new Size(110, btnHeight);
            editButton.Name = "editButton";
            editButton.TabIndex = 1;
            editButton.Text = "&Изменить";
            editButton.BackColor = primary;
            editButton.ForeColor = Color.White;
            editButton.FlatStyle = FlatStyle.Flat;
            editButton.FlatAppearance.BorderSize = 0;
            editButton.Font = baseFont;
            editButton.Click += editButton_Click;

            // deleteButton
            deleteButton.Location = new Point(editButton.Right + btnSpacing, btnTop);
            deleteButton.Size = new Size(100, btnHeight);
            deleteButton.Name = "deleteButton";
            deleteButton.TabIndex = 2;
            deleteButton.Text = "Уда&лить";
            deleteButton.BackColor = danger;
            deleteButton.ForeColor = Color.White;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.Font = baseFont;
            deleteButton.Click += deleteButton_Click;

            // closeButton
            closeButton.Size = new Size(100, btnHeight);
            closeButton.Name = "closeButton";
            closeButton.TabIndex = 3;
            closeButton.Text = "Зак&рыть";
            closeButton.BackColor = primary;
            closeButton.ForeColor = Color.White;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Font = baseFont;
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.Location = new Point(0, btnTop);
            closeButton.Click += closeButton_Click;

            // itemsDataGridView
            itemsDataGridView.Dock = DockStyle.Fill;
            itemsDataGridView.AllowUserToAddRows = false;
            itemsDataGridView.AllowUserToDeleteRows = false;
            itemsDataGridView.ReadOnly = true;
            itemsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            itemsDataGridView.MultiSelect = false;
            itemsDataGridView.RowHeadersVisible = false;
            itemsDataGridView.BackgroundColor = formBack;
            itemsDataGridView.BorderStyle = BorderStyle.None;
            itemsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            itemsDataGridView.Name = "itemsDataGridView";
            itemsDataGridView.CellDoubleClick += itemsDataGridView_CellDoubleClick;

            // Accept/Cancel
            AcceptButton = addButton;
            CancelButton = closeButton;

            // добавление контролов
            topPanel.Controls.Add(addButton);
            topPanel.Controls.Add(editButton);
            topPanel.Controls.Add(deleteButton);
            topPanel.Controls.Add(closeButton);

            Controls.Add(itemsDataGridView);
            Controls.Add(topPanel);

            topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)itemsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
