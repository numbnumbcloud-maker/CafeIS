#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class IngredientEditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label supplierLabel = null!;
        private TextBox supplierIdTextBox = null!;
        private Label nameLabel = null!;
        private TextBox nameTextBox = null!;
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
            components = new System.ComponentModel.Container();

            supplierLabel = new Label();
            supplierIdTextBox = new TextBox();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            deleteButton = new Button();
            saveButton = new Button();
            cancelButton = new Button();

            SuspendLayout();

            // Local layout constants
            int leftMargin = 16;
            int labelWidth = 120;
            int controlLeft = leftMargin + labelWidth + 8;
            int textWidth = 260;
            int rowHeight = 32;
            int curTop = 16;

            // supplierLabel
            supplierLabel.AutoSize = true;
            supplierLabel.Location = new Point(leftMargin, curTop + 4);
            supplierLabel.Name = "supplierLabel";
            supplierLabel.Size = new Size(0, 0);
            supplierLabel.TabIndex = 0;
            supplierLabel.Text = "Поставщик (id):";

            // supplierIdTextBox
            supplierIdTextBox.Location = new Point(controlLeft, curTop);
            supplierIdTextBox.Name = "supplierIdTextBox";
            supplierIdTextBox.Size = new Size(120, 29);
            supplierIdTextBox.TabIndex = 1;

            curTop += rowHeight;

            // nameLabel
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(leftMargin, curTop + 4);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(0, 0);
            nameLabel.TabIndex = 2;
            nameLabel.Text = "Ингредиент:";

            // nameTextBox
            nameTextBox.Location = new Point(controlLeft, curTop);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(textWidth, 29);
            nameTextBox.TabIndex = 3;

            // Form sizing
            ClientSize = new Size(450, 170);

            // Buttons layout
            int buttonHeight = 34;
            int buttonWidth = 120;
            int spacing = 10;
            int buttonsTop = ClientSize.Height - 20 - buttonHeight;

            // deleteButton
            deleteButton.Location = new Point(leftMargin, buttonsTop);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(110, buttonHeight);
            deleteButton.TabIndex = 4;
            deleteButton.Text = "Уда&лить";
            deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;

            // cancelButton
            cancelButton.Location = new Point(ClientSize.Width - leftMargin - buttonWidth, buttonsTop);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(buttonWidth, buttonHeight);
            cancelButton.TabIndex = 6;
            cancelButton.Text = "От&мена";
            cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;

            // saveButton
            saveButton.Location = new Point(cancelButton.Left - spacing - buttonWidth, buttonsTop);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(buttonWidth, buttonHeight);
            saveButton.TabIndex = 5;
            saveButton.Text = "&Сохранить";
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;

            // IngredientEditForm (base form props)
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;

            Controls.AddRange(new Control[]
            {
                supplierLabel, supplierIdTextBox,
                nameLabel, nameTextBox,
                deleteButton, saveButton, cancelButton
            });

            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "IngredientEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Новый ингредиент";

            // Эти свойства нужны для Enter/Esc в диалоге [web:579]
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            KeyPreview = true;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
