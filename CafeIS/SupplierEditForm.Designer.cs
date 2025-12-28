#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class SupplierEditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label companyNameLabel = null!;
        private TextBox companyNameTextBox = null!;
        private Label contactPersonLabel = null!;
        private TextBox contactPersonTextBox = null!;
        private Label phoneLabel = null!;
        private TextBox phoneTextBox = null!;
        private Label emailLabel = null!;
        private TextBox emailTextBox = null!;
        private Label addressLabel = null!;
        private TextBox addressTextBox = null!;
        private Label notesLabel = null!;
        private TextBox notesTextBox = null!;
        private Button deleteButton = null!;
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
            companyNameLabel = new Label();
            companyNameTextBox = new TextBox();
            contactPersonLabel = new Label();
            contactPersonTextBox = new TextBox();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            emailLabel = new Label();
            emailTextBox = new TextBox();
            addressLabel = new Label();
            addressTextBox = new TextBox();
            notesLabel = new Label();
            notesTextBox = new TextBox();
            deleteButton = new Button();
            saveButton = new Button();
            cancelButton = new Button();

            SuspendLayout();

            // базовые цвета/шрифт
            var formBack = Color.FromArgb(250, 248, 243);
            var textColor = Color.FromArgb(33, 33, 33);
            var primary = Color.FromArgb(204, 85, 0);
            var danger = Color.FromArgb(166, 37, 37);
            var baseFont = new Font("Segoe UI", 11F);

            var leftMargin = 16;
            var labelWidth = 130;
            var controlLeft = leftMargin + labelWidth + 8;
            var textWidth = 320;
            var rowHeight = 32;
            var curTop = 16;

            // companyNameLabel
            companyNameLabel.AutoSize = true;
            companyNameLabel.Text = "&Компания:";
            companyNameLabel.Location = new Point(leftMargin, curTop + 4);
            companyNameLabel.Name = "companyNameLabel";

            // companyNameTextBox
            companyNameTextBox.Location = new Point(controlLeft, curTop);
            companyNameTextBox.Width = textWidth;
            companyNameTextBox.Name = "companyNameTextBox";
            companyNameTextBox.TabIndex = 0;

            curTop += rowHeight;

            // contactPersonLabel
            contactPersonLabel.AutoSize = true;
            contactPersonLabel.Text = "Контактное &лицо:";
            contactPersonLabel.Location = new Point(leftMargin, curTop + 4);
            contactPersonLabel.Name = "contactPersonLabel";

            // contactPersonTextBox
            contactPersonTextBox.Location = new Point(controlLeft, curTop);
            contactPersonTextBox.Width = textWidth;
            contactPersonTextBox.Name = "contactPersonTextBox";
            contactPersonTextBox.TabIndex = 1;

            curTop += rowHeight;

            // phoneLabel
            phoneLabel.AutoSize = true;
            phoneLabel.Text = "&Телефон:";
            phoneLabel.Location = new Point(leftMargin, curTop + 4);
            phoneLabel.Name = "phoneLabel";

            // phoneTextBox
            phoneTextBox.Location = new Point(controlLeft, curTop);
            phoneTextBox.Width = 200;
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.TabIndex = 2;

            curTop += rowHeight;

            // emailLabel
            emailLabel.AutoSize = true;
            emailLabel.Text = "&Email:";
            emailLabel.Location = new Point(leftMargin, curTop + 4);
            emailLabel.Name = "emailLabel";

            // emailTextBox
            emailTextBox.Location = new Point(controlLeft, curTop);
            emailTextBox.Width = textWidth;
            emailTextBox.Name = "emailTextBox";
            emailTextBox.TabIndex = 3;

            curTop += rowHeight;

            // addressLabel
            addressLabel.AutoSize = true;
            addressLabel.Text = "&Адрес:";
            addressLabel.Location = new Point(leftMargin, curTop + 4);
            addressLabel.Name = "addressLabel";

            // addressTextBox
            addressTextBox.Location = new Point(controlLeft, curTop);
            addressTextBox.Width = textWidth;
            addressTextBox.Height = 60;
            addressTextBox.Multiline = true;
            addressTextBox.ScrollBars = ScrollBars.Vertical;
            addressTextBox.Name = "addressTextBox";
            addressTextBox.TabIndex = 4;

            curTop += 60 + 6;

            // notesLabel
            notesLabel.AutoSize = true;
            notesLabel.Text = "Приме&чания:";
            notesLabel.Location = new Point(leftMargin, curTop + 4);
            notesLabel.Name = "notesLabel";

            // notesTextBox
            notesTextBox.Location = new Point(controlLeft, curTop);
            notesTextBox.Width = textWidth;
            notesTextBox.Height = 80;
            notesTextBox.Multiline = true;
            notesTextBox.ScrollBars = ScrollBars.Vertical;
            notesTextBox.Name = "notesTextBox";
            notesTextBox.TabIndex = 5;

            // ---- Кнопки снизу ----
            ClientSize = new Size(520, 400);
            var buttonHeight = 34;
            var buttonWidth = 110;
            var spacing = 10;
            var buttonsTop = ClientSize.Height - 20 - buttonHeight;

            // deleteButton
            deleteButton.Text = "Уда&лить";
            deleteButton.Location = new Point(leftMargin, buttonsTop);
            deleteButton.Size = new Size(100, buttonHeight);
            deleteButton.Name = "deleteButton";
            deleteButton.BackColor = danger;
            deleteButton.ForeColor = Color.White;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.Font = baseFont;
            deleteButton.TabIndex = 6;
            deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.Click += deleteButton_Click;

            // cancelButton
            cancelButton.Text = "От&мена";
            cancelButton.Location = new Point(ClientSize.Width - leftMargin - buttonWidth, buttonsTop);
            cancelButton.Size = new Size(buttonWidth, buttonHeight);
            cancelButton.Name = "cancelButton";
            cancelButton.BackColor = primary;
            cancelButton.ForeColor = Color.White;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Font = baseFont;
            cancelButton.TabIndex = 8;
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.Click += cancelButton_Click;

            // saveButton
            saveButton.Text = "&Сохранить";
            saveButton.Location = new Point(cancelButton.Left - spacing - buttonWidth, buttonsTop);
            saveButton.Size = new Size(buttonWidth, buttonHeight);
            saveButton.Name = "saveButton";
            saveButton.BackColor = primary;
            saveButton.ForeColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Font = baseFont;
            saveButton.TabIndex = 7;
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.Click += saveButton_Click;

            // SupplierEditForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.AddRange(new Control[]
            {
                companyNameLabel,   companyNameTextBox,
                contactPersonLabel, contactPersonTextBox,
                phoneLabel,         phoneTextBox,
                emailLabel,         emailTextBox,
                addressLabel,       addressTextBox,
                notesLabel,         notesTextBox,
                deleteButton,       saveButton, cancelButton
            });
            Font = baseFont;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "SupplierEditForm";
            Text = "Новый поставщик";
            BackColor = formBack;
            ForeColor = textColor;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
