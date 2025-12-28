using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace CafeIS
{
    internal static class GridStyler
    {
        private static readonly Color FormBackColor = Color.FromArgb(250, 248, 243);
        private static readonly Color TextColor = Color.FromArgb(33, 33, 33);
        private static readonly Color PrimaryColor = Color.FromArgb(204, 85, 0);
        private static readonly Color GridLineColor = Color.FromArgb(220, 220, 220);
        private static readonly Color SelectionBack = Color.FromArgb(255, 224, 178);
        private static readonly Color SelectionFore = Color.Black;
        private static readonly Font HeaderFont = new("Segoe UI", 11F, FontStyle.Bold);
        private static readonly Font CellFont = new("Segoe UI", 11F, FontStyle.Regular);

        public static void ApplyDefaultStyle(DataGridView? grid)
        {
            if (grid is null)
                return;

            // базовое поведение
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = FormBackColor;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = GridLineColor;

            grid.RowTemplate.Height = 28;
            grid.RowTemplate.DefaultCellStyle.Font = CellFont;

            // DoubleBuffered
            if (!SystemInformation.TerminalServerSession)
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.SetValue(grid, true, null);
            }

            grid.EnableHeadersVisualStyles = false;

            // заголовки
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = HeaderFont,
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = PrimaryColor,
                SelectionForeColor = Color.White,
                WrapMode = DataGridViewTriState.True
            };
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // ячейки
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = TextColor,
                Font = CellFont,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = SelectionBack,
                SelectionForeColor = SelectionFore,
                WrapMode = DataGridViewTriState.False
            };
        }
    }
}
