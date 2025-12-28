#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class OrderItemEditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label dishLabel = null!;
        private ComboBox dishComboBox = null!;
        private Label quantityLabel = null!;
        private NumericUpDown quantityNumericUpDown = null!;
        private Label priceLabel = null!;
        private TextBox priceTextBox = null!;
        private Label totalLabel = null!;
        private TextBox totalTextBox = null!;
        private Button saveButton = null!;
        private Button cancelButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dishLabel = new Label();
            dishComboBox = new ComboBox();
            quantityLabel = new Label();
            quantityNumericUpDown = new NumericUpDown();
            priceLabel = new Label();
            priceTextBox = new TextBox();
            totalLabel = new Label();
            totalTextBox = new TextBox();
            saveButton = new Button();
            cancelButton = new Button();

            ((System.ComponentModel.ISupportInitialize)quantityNumericUpDown).BeginInit();
            SuspendLayout();

            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

            var leftLabel = 12;
            var leftControl = 90;

            // dishLabel
            dishLabel.AutoSize = true;
            dishLabel.Location = new Point(leftLabel, 18);
            dishLabel.Name = "dishLabel";
            dishLabel.Text = "Блюдо:";

            // dishComboBox
            dishComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            dishComboBox.FormattingEnabled = true;
            dishComboBox.Location = new Point(leftControl, 15);
            dishComboBox.Name = "dishComboBox";
            dishComboBox.Size = new Size(260, 28);
            dishComboBox.TabIndex = 0;

            // quantityLabel
            quantityLabel.AutoSize = true;
            quantityLabel.Location = new Point(leftLabel, 55);
            quantityLabel.Name = "quantityLabel";
            quantityLabel.Text = "Кол-во:";

            // quantityNumericUpDown
            quantityNumericUpDown.Location = new Point(leftControl, 52);
            quantityNumericUpDown.Minimum = 1;
            quantityNumericUpDown.Maximum = 1000;
            quantityNumericUpDown.Name = "quantityNumericUpDown";
            quantityNumericUpDown.Size = new Size(80, 27);
            quantityNumericUpDown.TabIndex = 1;
            quantityNumericUpDown.Value = 1;

            // priceLabel
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(185, 55);
            priceLabel.Name = "priceLabel";
            priceLabel.Text = "Цена:";

            // priceTextBox
            priceTextBox.Location = new Point(235, 52);
            priceTextBox.Name = "priceTextBox";
            priceTextBox.ReadOnly = true;
            priceTextBox.Size = new Size(115, 27);
            priceTextBox.TabIndex = 2;
            priceTextBox.TextAlign = HorizontalAlignment.Right;

            // totalLabel
            totalLabel.AutoSize = true;
            totalLabel.Location = new Point(leftLabel, 92);
            totalLabel.Name = "totalLabel";
            totalLabel.Text = "Сумма:";

            // totalTextBox
            totalTextBox.Location = new Point(leftControl, 89);
            totalTextBox.Name = "totalTextBox";
            totalTextBox.ReadOnly = true;
            totalTextBox.Size = new Size(260, 27);
            totalTextBox.TabIndex = 3;
            totalTextBox.TextAlign = HorizontalAlignment.Right;

            // saveButton
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.Location = new Point(185, 130);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(110, 32);
            saveButton.TabIndex = 4;
            saveButton.Text = "&Сохранить";
            saveButton.BackColor = primary;
            saveButton.ForeColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Font = baseFont;
            saveButton.Click += saveButton_Click;

            // cancelButton
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(300, 130);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(90, 32);
            cancelButton.TabIndex = 5;
            cancelButton.Text = "От&мена";
            cancelButton.BackColor = danger;
            cancelButton.ForeColor = Color.White;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Font = baseFont;
            cancelButton.Click += cancelButton_Click;

            // OrderItemEditForm
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 180);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            Controls.Add(totalTextBox);
            Controls.Add(totalLabel);
            Controls.Add(priceTextBox);
            Controls.Add(priceLabel);
            Controls.Add(quantityNumericUpDown);
            Controls.Add(quantityLabel);
            Controls.Add(dishComboBox);
            Controls.Add(dishLabel);
            Font = baseFont;
            BackColor = formBack;
            ForeColor = textColor;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderItemEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Позиция заказа";
            Load += OrderItemEditForm_Load;

            ((System.ComponentModel.ISupportInitialize)quantityNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
