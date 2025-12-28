#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace CafeIS
{
    partial class EmployeesForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel topPanel = null!;
        private Button addEmployeeButton = null!;
        private Button deleteEmployeeButton = null!;
        private DataGridView employeesDataGridView = null!;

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
            topPanel = new Panel();
            addEmployeeButton = new Button();
            deleteEmployeeButton = new Button();
            employeesDataGridView = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)employeesDataGridView).BeginInit();
            SuspendLayout();

            Color formBack = Color.FromArgb(250, 248, 243);
            Color textColor = Color.FromArgb(33, 33, 33);
            Color primary = Color.FromArgb(204, 85, 0);
            Color danger = Color.FromArgb(166, 37, 37);
            Font baseFont = new Font("Segoe UI", 11F);

            // topPanel
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 60;
            topPanel.Padding = new Padding(16, 12, 16, 12);
            topPanel.BackColor = Color.FromArgb(245, 240, 232);
            topPanel.TabIndex = 0;

            // addEmployeeButton
            addEmployeeButton.Location = new Point(16, 12);
            addEmployeeButton.Size = new Size(185, 36);
            addEmployeeButton.Name = "addEmployeeButton";
            addEmployeeButton.TabIndex = 0;
            addEmployeeButton.Text = "&Создать сотрудника";
            addEmployeeButton.FlatStyle = FlatStyle.Flat;
            addEmployeeButton.FlatAppearance.BorderSize = 0;
            addEmployeeButton.BackColor = primary;
            addEmployeeButton.ForeColor = Color.White;
            addEmployeeButton.Font = baseFont;
            addEmployeeButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            addEmployeeButton.Click += addEmployeeButton_Click;

            // deleteEmployeeButton
            deleteEmployeeButton.Location = new Point(addEmployeeButton.Right + 16, 12);
            deleteEmployeeButton.Size = new Size(170, 36);
            deleteEmployeeButton.Name = "deleteEmployeeButton";
            deleteEmployeeButton.TabIndex = 1;
            deleteEmployeeButton.Text = "&Удалить сотрудника";
            deleteEmployeeButton.FlatStyle = FlatStyle.Flat;
            deleteEmployeeButton.FlatAppearance.BorderSize = 0;
            deleteEmployeeButton.BackColor = danger;
            deleteEmployeeButton.ForeColor = Color.White;
            deleteEmployeeButton.Font = baseFont;
            deleteEmployeeButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            deleteEmployeeButton.Click += deleteEmployeeButton_Click;

            topPanel.Controls.Add(addEmployeeButton);
            topPanel.Controls.Add(deleteEmployeeButton);

            // employeesDataGridView
            employeesDataGridView.Dock = DockStyle.Fill;
            employeesDataGridView.AllowUserToAddRows = false;
            employeesDataGridView.AllowUserToDeleteRows = false;
            employeesDataGridView.ReadOnly = true;
            employeesDataGridView.EditMode = DataGridViewEditMode.EditProgrammatically;
            employeesDataGridView.MultiSelect = false;
            employeesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            employeesDataGridView.RowHeadersVisible = false;
            employeesDataGridView.AllowUserToResizeRows = false;
            employeesDataGridView.AutoGenerateColumns = true;
            employeesDataGridView.BackgroundColor = formBack;
            employeesDataGridView.BorderStyle = BorderStyle.None;
            employeesDataGridView.GridColor = Color.FromArgb(220, 220, 220);
            employeesDataGridView.Name = "employeesDataGridView";
            employeesDataGridView.TabIndex = 1;

            // EmployeesForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 700);
            Controls.Add(employeesDataGridView);
            Controls.Add(topPanel);
            Font = baseFont;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "EmployeesForm";
            Text = "Справочник сотрудников";
            BackColor = formBack;
            ForeColor = textColor;

            ((System.ComponentModel.ISupportInitialize)employeesDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
