#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class EmployeeEditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lastNameLabel = null!;
        private Label firstNameLabel = null!;
        private Label middleNameLabel = null!;
        private Label positionLabel = null!;
        private Label hireDateLabel = null!;
        private Label phoneLabel = null!;

        private TextBox lastNameTextBox = null!;
        private TextBox firstNameTextBox = null!;
        private TextBox middleNameTextBox = null!;
        private TextBox positionTextBox = null!;
        private TextBox phoneTextBox = null!;
        private DateTimePicker hireDatePicker = null!;

        private Button saveButton = null!;
        private Button cancelButton = null!;
        private Button deleteButton = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lastNameLabel = new Label();
            firstNameLabel = new Label();
            middleNameLabel = new Label();
            positionLabel = new Label();
            hireDateLabel = new Label();
            phoneLabel = new Label();

            lastNameTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            middleNameTextBox = new TextBox();
            positionTextBox = new TextBox();
            phoneTextBox = new TextBox();
            hireDatePicker = new DateTimePicker();

            saveButton = new Button();
            cancelButton = new Button();
            deleteButton = new Button();

            SuspendLayout();

            var baseFont = new Font("Segoe UI", 11F);
            Font = baseFont;

            int leftMargin = 16;
            int labelWidth = 130;
            int controlLeft = leftMargin + labelWidth + 8;
            int textWidth = 260;
            int rowHeight = 34;
            int curTop = 16;

            // Фамилия
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(leftMargin, curTop + 6);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Text = "&Фамилия:";
            lastNameLabel.TabIndex = 0;
            lastNameLabel.Font = baseFont;

            lastNameTextBox.Location = new Point(controlLeft, curTop);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(textWidth, 29);
            lastNameTextBox.TabIndex = 1;

            curTop += rowHeight;

            // Имя
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(leftMargin, curTop + 6);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Text = "&Имя:";
            firstNameLabel.TabIndex = 2;
            firstNameLabel.Font = baseFont;

            firstNameTextBox.Location = new Point(controlLeft, curTop);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(textWidth, 29);
            firstNameTextBox.TabIndex = 3;

            curTop += rowHeight;

            // Отчество
            middleNameLabel.AutoSize = true;
            middleNameLabel.Location = new Point(leftMargin, curTop + 6);
            middleNameLabel.Name = "middleNameLabel";
            middleNameLabel.Text = "Отче&ство:";
            middleNameLabel.TabIndex = 4;
            middleNameLabel.Font = baseFont;

            middleNameTextBox.Location = new Point(controlLeft, curTop);
            middleNameTextBox.Name = "middleNameTextBox";
            middleNameTextBox.Size = new Size(textWidth, 29);
            middleNameTextBox.TabIndex = 5;

            curTop += rowHeight;

            // Должность
            positionLabel.AutoSize = true;
            positionLabel.Location = new Point(leftMargin, curTop + 6);
            positionLabel.Name = "positionLabel";
            positionLabel.Text = "До&лжность:";
            positionLabel.TabIndex = 6;
            positionLabel.Font = baseFont;

            positionTextBox.Location = new Point(controlLeft, curTop);
            positionTextBox.Name = "positionTextBox";
            positionTextBox.Size = new Size(textWidth, 29);
            positionTextBox.TabIndex = 7;

            curTop += rowHeight;

            // Дата приёма
            hireDateLabel.AutoSize = true;
            hireDateLabel.Location = new Point(leftMargin, curTop + 6);
            hireDateLabel.Name = "hireDateLabel";
            hireDateLabel.Text = "Дата при&ёма:";
            hireDateLabel.TabIndex = 8;
            hireDateLabel.Font = baseFont;

            hireDatePicker.Location = new Point(controlLeft, curTop);
            hireDatePicker.Name = "hireDatePicker";
            hireDatePicker.Size = new Size(160, 29);
            hireDatePicker.Format = DateTimePickerFormat.Short;
            hireDatePicker.TabIndex = 9;

            curTop += rowHeight;

            // Телефон
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(leftMargin, curTop + 6);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Text = "Те&лефон:";
            phoneLabel.TabIndex = 10;
            phoneLabel.Font = baseFont;

            phoneTextBox.Location = new Point(controlLeft, curTop);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(200, 29);
            phoneTextBox.TabIndex = 11;

            // Кнопки
            ClientSize = new Size(480, 380);
            int buttonHeight = 34;
            int buttonWidth = 120;
            int spacing = 10;
            int buttonsTop = ClientSize.Height - 20 - buttonHeight;

            // Удалить
            deleteButton.Location = new Point(leftMargin, buttonsTop);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(110, buttonHeight);
            deleteButton.Text = "&Удалить";
            deleteButton.TabIndex = 12;
            deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.Enabled = false;
            deleteButton.Click += deleteButton_Click;

            // Сохранить
            saveButton.Location = new Point(ClientSize.Width - leftMargin - buttonWidth * 2 - spacing, buttonsTop);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(buttonWidth, buttonHeight);
            saveButton.Text = "&Сохранить";
            saveButton.TabIndex = 13;
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.Click += saveButton_Click;

            // Отмена
            cancelButton.Location = new Point(ClientSize.Width - leftMargin - buttonWidth, buttonsTop);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(buttonWidth, buttonHeight);
            cancelButton.Text = "О&тмена";
            cancelButton.TabIndex = 14;
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.Click += cancelButton_Click;

            // Форма
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;

            Controls.AddRange(new Control[]
            {
                lastNameLabel,    lastNameTextBox,
                firstNameLabel,   firstNameTextBox,
                middleNameLabel,  middleNameTextBox,
                positionLabel,    positionTextBox,
                hireDateLabel,    hireDatePicker,
                phoneLabel,       phoneTextBox,
                deleteButton,     saveButton, cancelButton
            });

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "EmployeeEditForm";
            Text = "Новый сотрудник";

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            KeyPreview = true;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
