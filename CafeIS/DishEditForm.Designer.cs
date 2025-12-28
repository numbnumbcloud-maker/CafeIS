#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class DishEditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label nameLabel = null!;
        private TextBox nameTextBox = null!;
        private Label categoryLabel = null!;
        private TextBox categoryTextBox = null!;
        private Label descriptionLabel = null!;
        private TextBox descriptionTextBox = null!;
        private Label priceLabel = null!;
        private TextBox priceTextBox = null!;
        private Label portionLabel = null!;
        private TextBox portionTextBox = null!;
        private Label cookingTimeLabel = null!;
        private TextBox cookingTimeTextBox = null!;
        private CheckBox availableCheckBox = null!;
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
            nameLabel = new Label();
            nameTextBox = new TextBox();
            categoryLabel = new Label();
            categoryTextBox = new TextBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            priceLabel = new Label();
            priceTextBox = new TextBox();
            portionLabel = new Label();
            portionTextBox = new TextBox();
            cookingTimeLabel = new Label();
            cookingTimeTextBox = new TextBox();
            availableCheckBox = new CheckBox();
            notesLabel = new Label();
            notesTextBox = new TextBox();
            deleteButton = new Button();
            saveButton = new Button();
            cancelButton = new Button();

            SuspendLayout();

            var baseFont = new Font("Segoe UI", 11F);

            int leftMargin = 16;
            int labelWidth = 130;
            int controlLeft = leftMargin + labelWidth + 8;
            int textWidth = 260;
            int rowHeight = 30;
            int curTop = 16;

            // Название
            nameLabel.AutoSize = true;
            nameLabel.Text = "&Название блюда:";
            nameLabel.Location = new Point(leftMargin, curTop + 4);
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 0;
            nameLabel.Font = baseFont;

            nameTextBox.Location = new Point(controlLeft, curTop);
            nameTextBox.Width = textWidth;
            nameTextBox.Name = "nameTextBox";
            nameTextBox.TabIndex = 1;

            curTop += rowHeight;

            // Категория
            categoryLabel.AutoSize = true;
            categoryLabel.Text = "&Категория:";
            categoryLabel.Location = new Point(leftMargin, curTop + 4);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.TabIndex = 2;
            categoryLabel.Font = baseFont;

            categoryTextBox.Location = new Point(controlLeft, curTop);
            categoryTextBox.Width = textWidth;
            categoryTextBox.Name = "categoryTextBox";
            categoryTextBox.TabIndex = 3;

            curTop += rowHeight;

            // Описание
            descriptionLabel.AutoSize = true;
            descriptionLabel.Text = "&Описание:";
            descriptionLabel.Location = new Point(leftMargin, curTop + 4);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.TabIndex = 4;
            descriptionLabel.Font = baseFont;

            descriptionTextBox.Location = new Point(controlLeft, curTop);
            descriptionTextBox.Width = textWidth;
            descriptionTextBox.Height = 60;
            descriptionTextBox.Multiline = true;
            descriptionTextBox.ScrollBars = ScrollBars.Vertical;
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.TabIndex = 5;

            curTop += 60 + 8;

            // Цена
            priceLabel.AutoSize = true;
            priceLabel.Text = "Ц&eна, ₽:";
            priceLabel.Location = new Point(leftMargin, curTop + 4);
            priceLabel.Name = "priceLabel";
            priceLabel.TabIndex = 6;
            priceLabel.Font = baseFont;

            priceTextBox.Location = new Point(controlLeft, curTop);
            priceTextBox.Width = 100;
            priceTextBox.Name = "priceTextBox";
            priceTextBox.TabIndex = 7;

            curTop += rowHeight;

            // Выход
            portionLabel.AutoSize = true;
            portionLabel.Text = "В&ыход, г:";
            portionLabel.Location = new Point(leftMargin, curTop + 4);
            portionLabel.Name = "portionLabel";
            portionLabel.TabIndex = 8;
            portionLabel.Font = baseFont;

            portionTextBox.Location = new Point(controlLeft, curTop);
            portionTextBox.Width = 100;
            portionTextBox.Name = "portionTextBox";
            portionTextBox.TabIndex = 9;

            curTop += rowHeight;

            // Время
            cookingTimeLabel.AutoSize = true;
            cookingTimeLabel.Text = "Вре&мя, мин:";
            cookingTimeLabel.Location = new Point(leftMargin, curTop + 4);
            cookingTimeLabel.Name = "cookingTimeLabel";
            cookingTimeLabel.TabIndex = 10;
            cookingTimeLabel.Font = baseFont;

            cookingTimeTextBox.Location = new Point(controlLeft, curTop);
            cookingTimeTextBox.Width = 100;
            cookingTimeTextBox.Name = "cookingTimeTextBox";
            cookingTimeTextBox.TabIndex = 11;

            curTop += rowHeight;

            // Доступно
            availableCheckBox.AutoSize = true;
            availableCheckBox.Text = "Д&оступно";
            availableCheckBox.Location = new Point(controlLeft, curTop + 2);
            availableCheckBox.Name = "availableCheckBox";
            availableCheckBox.TabIndex = 12;

            curTop += rowHeight;

            // Примечания
            notesLabel.AutoSize = true;
            notesLabel.Text = "При&мечания:";
            notesLabel.Location = new Point(leftMargin, curTop + 4);
            notesLabel.Name = "notesLabel";
            notesLabel.TabIndex = 13;
            notesLabel.Font = baseFont;

            notesTextBox.Location = new Point(controlLeft, curTop);
            notesTextBox.Width = textWidth;
            notesTextBox.Height = 60;
            notesTextBox.Multiline = true;
            notesTextBox.ScrollBars = ScrollBars.Vertical;
            notesTextBox.Name = "notesTextBox";
            notesTextBox.TabIndex = 14;

            // ---- Кнопки ----
            ClientSize = new Size(440, 460);
            int buttonWidth = 110;
            int buttonHeight = 32;
            int spacing = 10;
            int buttonsTop = ClientSize.Height - 20 - buttonHeight;

            // Удалить
            deleteButton.Text = "&Удалить";
            deleteButton.Size = new Size(90, buttonHeight);
            deleteButton.Name = "deleteButton";
            deleteButton.TabIndex = 15;
            deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.Location = new Point(leftMargin, buttonsTop);
            deleteButton.Click += deleteButton_Click;

            // Сохранить
            saveButton.Text = "&Сохранить";
            saveButton.Size = new Size(buttonWidth, buttonHeight);
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 16;
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.Location = new Point(ClientSize.Width - leftMargin - buttonWidth * 2 - spacing, buttonsTop);
            saveButton.Click += saveButton_Click;

            // Отмена
            cancelButton.Text = "О&тмена";
            cancelButton.Size = new Size(buttonWidth, buttonHeight);
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 17;
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.Location = new Point(ClientSize.Width - leftMargin - buttonWidth, buttonsTop);
            cancelButton.Click += cancelButton_Click;

            // Форма
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;

            Controls.AddRange(new Control[]
            {
                nameLabel, nameTextBox,
                categoryLabel, categoryTextBox,
                descriptionLabel, descriptionTextBox,
                priceLabel, priceTextBox,
                portionLabel, portionTextBox,
                cookingTimeLabel, cookingTimeTextBox,
                availableCheckBox,
                notesLabel, notesTextBox,
                deleteButton, saveButton, cancelButton
            });

            Font = baseFont;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "DishEditForm";
            Text = "Новое блюдо";

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            KeyPreview = true;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
