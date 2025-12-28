#nullable enable

using System;
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label orderDateLabel = null!;
        private DateTimePicker orderDatePicker = null!;

        private Label tableNumberLabel = null!;
        private NumericUpDown tableNumberNumeric = null!;

        private Label employeeLabel = null!;
        private ComboBox employeeComboBox = null!;

        private Label statusLabel = null!;
        private ComboBox statusComboBox = null!;

        private Label paymentTypeLabel = null!;
        private ComboBox paymentTypeComboBox = null!;

        private Label totalAmountLabel = null!;
        private NumericUpDown totalAmountNumeric = null!;

        private Button okButton = null!;
        private Button cancelButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            orderDateLabel = new Label();
            orderDatePicker = new DateTimePicker();
            tableNumberLabel = new Label();
            tableNumberNumeric = new NumericUpDown();
            employeeLabel = new Label();
            employeeComboBox = new ComboBox();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            paymentTypeLabel = new Label();
            paymentTypeComboBox = new ComboBox();
            totalAmountLabel = new Label();
            totalAmountNumeric = new NumericUpDown();
            okButton = new Button();
            cancelButton = new Button();

            ((System.ComponentModel.ISupportInitialize)tableNumberNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)totalAmountNumeric).BeginInit();
            SuspendLayout();

            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

            var leftLabel = 20;
            var leftControl = 160;
            var top = 20;
            var vertStep = 36;
            var controlWidth = 230;

            // orderDateLabel
            orderDateLabel.AutoSize = true;
            orderDateLabel.Location = new Point(leftLabel, top + 4);
            orderDateLabel.Name = "orderDateLabel";
            orderDateLabel.Text = "Дата и время:";

            // orderDatePicker
            orderDatePicker.Location = new Point(leftControl, top);
            orderDatePicker.Width = controlWidth;
            orderDatePicker.Format = DateTimePickerFormat.Custom;
            orderDatePicker.CustomFormat = "dd.MM.yyyy HH:mm";
            orderDatePicker.ShowUpDown = true;
            orderDatePicker.Name = "orderDatePicker";
            orderDatePicker.TabIndex = 0;

            top += vertStep;

            // tableNumberLabel
            tableNumberLabel.AutoSize = true;
            tableNumberLabel.Location = new Point(leftLabel, top + 4);
            tableNumberLabel.Name = "tableNumberLabel";
            tableNumberLabel.Text = "Столик:";

            // tableNumberNumeric
            tableNumberNumeric.Location = new Point(leftControl, top);
            tableNumberNumeric.Minimum = 1;
            tableNumberNumeric.Maximum = 100;
            tableNumberNumeric.Width = 80;
            tableNumberNumeric.Name = "tableNumberNumeric";
            tableNumberNumeric.TabIndex = 1;

            top += vertStep;

            // employeeLabel
            employeeLabel.AutoSize = true;
            employeeLabel.Location = new Point(leftLabel, top + 4);
            employeeLabel.Name = "employeeLabel";
            employeeLabel.Text = "Сотрудник:";

            // employeeComboBox
            employeeComboBox.Location = new Point(leftControl, top);
            employeeComboBox.Width = controlWidth;
            employeeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            employeeComboBox.Name = "employeeComboBox";
            employeeComboBox.TabIndex = 2;

            top += vertStep;

            // statusLabel
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(leftLabel, top + 4);
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "Статус:";

            // statusComboBox
            statusComboBox.Location = new Point(leftControl, top);
            statusComboBox.Width = controlWidth;
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.Items.AddRange(new object[]
            {
                "Новый",
                "Принят",
                "Готовится",
                "Выполнен",
                "Оплачен",
                "Отменён"
            });
            statusComboBox.Name = "statusComboBox";
            statusComboBox.TabIndex = 3;

            top += vertStep;

            // paymentTypeLabel
            paymentTypeLabel.AutoSize = true;
            paymentTypeLabel.Location = new Point(leftLabel, top + 4);
            paymentTypeLabel.Name = "paymentTypeLabel";
            paymentTypeLabel.Text = "Тип оплаты:";

            // paymentTypeComboBox
            paymentTypeComboBox.Location = new Point(leftControl, top);
            paymentTypeComboBox.Width = controlWidth;
            paymentTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            paymentTypeComboBox.Items.AddRange(new object[]
            {
                "Наличные",
                "Банковская карта",
                "СБП",
                "Онлайн"
            });
            paymentTypeComboBox.Name = "paymentTypeComboBox";
            paymentTypeComboBox.TabIndex = 4;

            top += vertStep;

            // totalAmountLabel
            totalAmountLabel.AutoSize = true;
            totalAmountLabel.Location = new Point(leftLabel, top + 4);
            totalAmountLabel.Name = "totalAmountLabel";
            totalAmountLabel.Text = "Сумма, ₽:";

            // totalAmountNumeric
            totalAmountNumeric.Location = new Point(leftControl, top);
            totalAmountNumeric.Width = 120;
            totalAmountNumeric.DecimalPlaces = 2;
            totalAmountNumeric.Minimum = 0;
            totalAmountNumeric.Maximum = 1_000_000;
            totalAmountNumeric.ReadOnly = true;
            totalAmountNumeric.Increment = 0;
            totalAmountNumeric.Name = "totalAmountNumeric";
            totalAmountNumeric.TabIndex = 5;

            top += vertStep + 14;

            // okButton
            okButton.Text = "&Сохранить и позиции…";
            okButton.Location = new Point(leftControl, top);
            okButton.Size = new Size(190, 34);
            okButton.DialogResult = DialogResult.None;
            okButton.BackColor = primary;
            okButton.ForeColor = Color.White;
            okButton.FlatStyle = FlatStyle.Flat;
            okButton.FlatAppearance.BorderSize = 0;
            okButton.Font = baseFont;
            okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            okButton.Name = "okButton";
            okButton.TabIndex = 6;
            okButton.Click += okButton_Click;

            // cancelButton
            cancelButton.Text = "От&мена";
            cancelButton.Location = new Point(leftControl + 200, top);
            cancelButton.Size = new Size(100, 34);
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.BackColor = danger;
            cancelButton.ForeColor = Color.White;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Font = baseFont;
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 7;
            cancelButton.Click += cancelButton_Click;

            // OrderEditForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, top + 60);
            Controls.AddRange(new Control[]
            {
                orderDateLabel,     orderDatePicker,
                tableNumberLabel,   tableNumberNumeric,
                employeeLabel,      employeeComboBox,
                statusLabel,        statusComboBox,
                paymentTypeLabel,   paymentTypeComboBox,
                totalAmountLabel,   totalAmountNumeric,
                okButton,           cancelButton
            });
            Font = baseFont;
            Name = "OrderEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Заказ";
            BackColor = formBack;
            ForeColor = textColor;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = okButton;
            CancelButton = cancelButton;
            Load += OrderEditForm_Load;

            ((System.ComponentModel.ISupportInitialize)tableNumberNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)totalAmountNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
