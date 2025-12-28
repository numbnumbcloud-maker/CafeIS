#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class SuppliersForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel topPanel = null!;
        private Button addSupplierButton = null!;
        private Button deleteSupplierButton = null!;
        private DataGridView suppliersDataGridView = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            topPanel = new Panel();
            addSupplierButton = new Button();
            deleteSupplierButton = new Button();
            suppliersDataGridView = new DataGridView();

            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)suppliersDataGridView).BeginInit();
            SuspendLayout();

            // базовые цвета "кафе"
            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F);

            // topPanel
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 60;
            topPanel.Padding = new Padding(12, 10, 12, 10);
            topPanel.BackColor = Color.FromArgb(245, 240, 232);
            topPanel.TabIndex = 0;
            topPanel.Controls.Add(deleteSupplierButton);
            topPanel.Controls.Add(addSupplierButton);

            // addSupplierButton
            addSupplierButton.Location = new Point(12, 12);
            addSupplierButton.Size = new Size(210, 34);
            addSupplierButton.Name = "addSupplierButton";
            addSupplierButton.TabIndex = 0;
            addSupplierButton.Text = "Добавить &поставщика";
            addSupplierButton.BackColor = primary;
            addSupplierButton.ForeColor = Color.White;
            addSupplierButton.FlatStyle = FlatStyle.Flat;
            addSupplierButton.FlatAppearance.BorderSize = 0;
            addSupplierButton.Font = baseFont;
            addSupplierButton.Click += addSupplierButton_Click;

            // deleteSupplierButton
            deleteSupplierButton.Location = new Point(12 + 210 + 10, 12);
            deleteSupplierButton.Size = new Size(200, 34);
            deleteSupplierButton.Name = "deleteSupplierButton";
            deleteSupplierButton.TabIndex = 1;
            deleteSupplierButton.Text = "Уда&лить поставщика";
            deleteSupplierButton.BackColor = danger;
            deleteSupplierButton.ForeColor = Color.White;
            deleteSupplierButton.FlatStyle = FlatStyle.Flat;
            deleteSupplierButton.FlatAppearance.BorderSize = 0;
            deleteSupplierButton.Font = baseFont;
            deleteSupplierButton.Click += deleteSupplierButton_Click;

            // suppliersDataGridView
            suppliersDataGridView.AllowUserToAddRows = false;
            suppliersDataGridView.AllowUserToDeleteRows = false;
            suppliersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            suppliersDataGridView.Dock = DockStyle.Fill;
            suppliersDataGridView.Margin = new Padding(3, 5, 3, 5);
            suppliersDataGridView.Name = "suppliersDataGridView";
            suppliersDataGridView.RowHeadersVisible = false;
            suppliersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            suppliersDataGridView.MultiSelect = false;
            suppliersDataGridView.ReadOnly = true;
            suppliersDataGridView.BackgroundColor = formBack;
            suppliersDataGridView.BorderStyle = BorderStyle.None;
            suppliersDataGridView.GridColor = Color.FromArgb(220, 220, 220);
            suppliersDataGridView.CellDoubleClick += suppliersDataGridView_CellDoubleClick;

            // SuppliersForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 690);
            Controls.Add(suppliersDataGridView);
            Controls.Add(topPanel);
            Font = baseFont;
            Margin = new Padding(3, 5, 3, 5);
            Name = "SuppliersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Поставщики";
            BackColor = formBack;
            ForeColor = textColor;
            Load += SuppliersForm_Load;

            topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)suppliersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
