namespace CafeIS
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabPageSalesByDay;
        private System.Windows.Forms.TabPage tabPageTopDishes;
        private System.Windows.Forms.DataGridView dgvSalesByDay;
        private System.Windows.Forms.DataGridView dgvTopDishes;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabPageSalesByDay = new System.Windows.Forms.TabPage();
            this.dgvSalesByDay = new System.Windows.Forms.DataGridView();
            this.tabPageTopDishes = new System.Windows.Forms.TabPage();
            this.dgvTopDishes = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabControlReports.SuspendLayout();
            this.tabPageSalesByDay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesByDay)).BeginInit();
            this.tabPageTopDishes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDishes)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(204, 85, 0);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(778, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // tabControlReports
            // 
            this.tabControlReports.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlReports.Controls.Add(this.tabPageSalesByDay);
            this.tabControlReports.Controls.Add(this.tabPageTopDishes);
            this.tabControlReports.Location = new System.Drawing.Point(12, 46);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(876, 442);
            this.tabControlReports.TabIndex = 0;
            this.tabControlReports.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControlReports.ItemSize = new System.Drawing.Size(140, 32);
            this.tabControlReports.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControlReports.Appearance = System.Windows.Forms.TabAppearance.Normal;
            this.tabControlReports.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControlReports_DrawItem);
            // 
            // tabPageSalesByDay
            // 
            this.tabPageSalesByDay.Controls.Add(this.dgvSalesByDay);
            this.tabPageSalesByDay.Location = new System.Drawing.Point(4, 36);
            this.tabPageSalesByDay.Name = "tabPageSalesByDay";
            this.tabPageSalesByDay.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSalesByDay.Size = new System.Drawing.Size(868, 402);
            this.tabPageSalesByDay.TabIndex = 0;
            this.tabPageSalesByDay.Text = "Выручка по дням";
            this.tabPageSalesByDay.UseVisualStyleBackColor = true;
            // 
            // dgvSalesByDay
            // 
            this.dgvSalesByDay.AllowUserToAddRows = false;
            this.dgvSalesByDay.AllowUserToDeleteRows = false;
            this.dgvSalesByDay.AllowUserToResizeRows = false;
            this.dgvSalesByDay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSalesByDay.BackgroundColor = System.Drawing.Color.White;
            this.dgvSalesByDay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSalesByDay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesByDay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesByDay.Location = new System.Drawing.Point(3, 3);
            this.dgvSalesByDay.MultiSelect = false;
            this.dgvSalesByDay.Name = "dgvSalesByDay";
            this.dgvSalesByDay.ReadOnly = true;
            this.dgvSalesByDay.RowHeadersVisible = false;
            this.dgvSalesByDay.RowTemplate.Height = 29;
            this.dgvSalesByDay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalesByDay.TabIndex = 0;
            // 
            // tabPageTopDishes
            // 
            this.tabPageTopDishes.Controls.Add(this.dgvTopDishes);
            this.tabPageTopDishes.Location = new System.Drawing.Point(4, 36);
            this.tabPageTopDishes.Name = "tabPageTopDishes";
            this.tabPageTopDishes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTopDishes.Size = new System.Drawing.Size(868, 402);
            this.tabPageTopDishes.TabIndex = 1;
            this.tabPageTopDishes.Text = "Топ блюд";
            this.tabPageTopDishes.UseVisualStyleBackColor = true;
            // 
            // dgvTopDishes
            // 
            this.dgvTopDishes.AllowUserToAddRows = false;
            this.dgvTopDishes.AllowUserToDeleteRows = false;
            this.dgvTopDishes.AllowUserToResizeRows = false;
            this.dgvTopDishes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopDishes.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopDishes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopDishes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopDishes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopDishes.Location = new System.Drawing.Point(3, 3);
            this.dgvTopDishes.MultiSelect = false;
            this.dgvTopDishes.Name = "dgvTopDishes";
            this.dgvTopDishes.ReadOnly = true;
            this.dgvTopDishes.RowHeadersVisible = false;
            this.dgvTopDishes.RowTemplate.Height = 29;
            this.dgvTopDishes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopDishes.TabIndex = 0;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 248, 243);
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.tabControlReports);
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отчёты";
            this.tabControlReports.ResumeLayout(false);
            this.tabPageSalesByDay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesByDay)).EndInit();
            this.tabPageTopDishes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDishes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
