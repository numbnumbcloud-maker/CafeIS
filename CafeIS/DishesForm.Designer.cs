#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class DishesForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel topPanel = null!;
        private Button addDishButton = null!;
        private Button deleteDishButton = null!;
        private DataGridView dishDataGridView = null!;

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
            addDishButton = new Button();
            deleteDishButton = new Button();
            dishDataGridView = new DataGridView();

            SuspendLayout();

            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F);

            // topPanel
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 60;
            topPanel.Padding = new Padding(16, 12, 16, 12);
            topPanel.BackColor = Color.FromArgb(245, 240, 232);
            topPanel.TabIndex = 0;

            // addDishButton
            addDishButton.Location = new Point(16, 12);
            addDishButton.Size = new Size(160, 36);
            addDishButton.Name = "addDishButton";
            addDishButton.TabIndex = 0;
            addDishButton.Text = "&Добавить блюдо";
            addDishButton.FlatStyle = FlatStyle.Flat;
            addDishButton.FlatAppearance.BorderSize = 0;
            addDishButton.BackColor = primary;
            addDishButton.ForeColor = Color.White;
            addDishButton.Font = baseFont;
            addDishButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            addDishButton.Click += addDishButton_Click;

            // deleteDishButton
            deleteDishButton.Location = new Point(addDishButton.Right + 16, 12);
            deleteDishButton.Size = new Size(160, 36);
            deleteDishButton.Name = "deleteDishButton";
            deleteDishButton.TabIndex = 1;
            deleteDishButton.Text = "&Удалить блюдо";
            deleteDishButton.FlatStyle = FlatStyle.Flat;
            deleteDishButton.FlatAppearance.BorderSize = 0;
            deleteDishButton.BackColor = danger;
            deleteDishButton.ForeColor = Color.White;
            deleteDishButton.Font = baseFont;
            deleteDishButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            deleteDishButton.Click += deleteDishButton_Click;

            topPanel.Controls.Add(addDishButton);
            topPanel.Controls.Add(deleteDishButton);

            // dishDataGridView
            dishDataGridView.Dock = DockStyle.Fill;
            dishDataGridView.AllowUserToAddRows = false;
            dishDataGridView.AllowUserToDeleteRows = false;
            dishDataGridView.ReadOnly = false;
            dishDataGridView.EditMode = DataGridViewEditMode.EditOnEnter;
            dishDataGridView.MultiSelect = false;
            dishDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dishDataGridView.RowHeadersVisible = false;
            dishDataGridView.AutoGenerateColumns = true;
            dishDataGridView.BackgroundColor = formBack;
            dishDataGridView.BorderStyle = BorderStyle.None;
            dishDataGridView.GridColor = Color.FromArgb(220, 220, 220);
            dishDataGridView.AllowUserToResizeRows = false;
            dishDataGridView.Name = "dishDataGridView";
            dishDataGridView.TabIndex = 1;

            // DishesForm
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(dishDataGridView);
            Controls.Add(topPanel);
            Font = baseFont;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Справочник блюд";
            BackColor = formBack;
            ForeColor = textColor;

            ResumeLayout(false);
        }

        #endregion
    }
}
