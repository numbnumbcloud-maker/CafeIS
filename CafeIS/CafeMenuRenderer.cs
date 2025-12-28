using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CafeIS
{
    public sealed class CafeMenuRenderer : ToolStripProfessionalRenderer
    {
        private Color _menuBackColor = Color.FromArgb(204, 85, 0);
        private Color _dropDownBackColor = Color.White;
        private Color _itemBackColor = Color.FromArgb(204, 85, 0);
        private Color _itemHoverColor = Color.FromArgb(255, 191, 128);
        private Color _itemPressedColor = Color.FromArgb(235, 145, 72);
        private Color _itemBorderColor = Color.FromArgb(180, 90, 20);
        private Color _dropBorderColor = Color.FromArgb(210, 210, 210);
        private Color _textColor = Color.White;
        private Color _dropTextColor = Color.FromArgb(33, 33, 33);
        private Color _textDisabledColor = Color.FromArgb(180, 180, 180);

        private int _itemCornerRadius = 4;

        private SolidBrush? _menuBackBrush;
        private SolidBrush? _dropBackBrush;
        private SolidBrush? _itemBackBrush;
        private SolidBrush? _hoverBackBrush;
        private SolidBrush? _pressedBackBrush;

        private Pen? _itemBorderPen;
        private Pen? _dropBorderPen;
        private Pen? _separatorPen;

        public CafeMenuRenderer() : base(new ProfessionalColorTable())
        {
            RoundedEdges = false;
        }

        // ВАЖНО: вызывай вручную (FormClosed/ApplicationExit)
        public void ReleaseGdi()
        {
            DisposeObj(ref _menuBackBrush);
            DisposeObj(ref _dropBackBrush);
            DisposeObj(ref _itemBackBrush);
            DisposeObj(ref _hoverBackBrush);
            DisposeObj(ref _pressedBackBrush);

            DisposeObj(ref _itemBorderPen);
            DisposeObj(ref _dropBorderPen);
            DisposeObj(ref _separatorPen);
        }

        public Color MenuBackColor { get => _menuBackColor; set { if (_menuBackColor != value) { _menuBackColor = value; ResetBrush(ref _menuBackBrush); } } }
        public Color DropDownBackColor { get => _dropDownBackColor; set { if (_dropDownBackColor != value) { _dropDownBackColor = value; ResetBrush(ref _dropBackBrush); } } }
        public Color ItemBackColor { get => _itemBackColor; set { if (_itemBackColor != value) { _itemBackColor = value; ResetBrush(ref _itemBackBrush); } } }
        public Color ItemHoverColor { get => _itemHoverColor; set { if (_itemHoverColor != value) { _itemHoverColor = value; ResetBrush(ref _hoverBackBrush); } } }
        public Color ItemPressedColor { get => _itemPressedColor; set { if (_itemPressedColor != value) { _itemPressedColor = value; ResetBrush(ref _pressedBackBrush); } } }

        public Color ItemBorderColor { get => _itemBorderColor; set { if (_itemBorderColor != value) { _itemBorderColor = value; ResetPen(ref _itemBorderPen); } } }
        public Color DropBorderColor { get => _dropBorderColor; set { if (_dropBorderColor != value) { _dropBorderColor = value; ResetPen(ref _dropBorderPen); } } }

        public Color TextColor { get => _textColor; set => _textColor = value; }
        public Color DropTextColor { get => _dropTextColor; set => _dropTextColor = value; }
        public Color TextDisabledColor { get => _textDisabledColor; set => _textDisabledColor = value; }

        public int ItemCornerRadius
        {
            get => _itemCornerRadius;
            set => _itemCornerRadius = value < 0 ? 0 : value;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            if (e?.ToolStrip == null) return;

            var g = e.Graphics;
            var toolStrip = e.ToolStrip;

            var oldSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            var rect = new Rectangle(Point.Empty, toolStrip.Size);
            if (rect.Width > 0 && rect.Height > 0)
            {
                if (toolStrip is MenuStrip)
                {
                    _menuBackBrush ??= new SolidBrush(_menuBackColor);
                    g.FillRectangle(_menuBackBrush, rect);
                }
                else
                {
                    _dropBackBrush ??= new SolidBrush(_dropDownBackColor);
                    g.FillRectangle(_dropBackBrush, rect);
                }
            }

            g.SmoothingMode = oldSmoothing;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e?.Item == null) return;

            var item = e.Item;
            var g = e.Graphics;

            var rect = new Rectangle(Point.Empty, item.Bounds.Size);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            var oldClip = g.Clip;
            g.SetClip(rect);

            var oldSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool topMenu = item.Owner is MenuStrip;
            var brush = ResolveItemBrush(item, topMenu);

            int radius = _itemCornerRadius;
            if (radius <= 0)
            {
                g.FillRectangle(brush, rect);
            }
            else
            {
                using var path = CreateRoundRectPath(rect, radius, topMenu);
                g.FillPath(brush, path);

                if (item.Enabled && (item.Selected || item.Pressed))
                {
                    _itemBorderPen ??= new Pen(_itemBorderColor);
                    g.DrawPath(_itemBorderPen, path);
                }
            }

            g.SmoothingMode = oldSmoothing;
            g.Clip = oldClip;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e?.ToolStrip == null) return;

            if (e.ToolStrip is not (ContextMenuStrip or ToolStripDropDownMenu))
                return;

            var g = e.Graphics;
            var oldSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            _dropBorderPen ??= new Pen(_dropBorderColor);
            var r = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            if (r.Width > 0 && r.Height > 0)
                g.DrawRectangle(_dropBorderPen, r);

            g.SmoothingMode = oldSmoothing;
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e?.Item == null) return;

            var g = e.Graphics;
            int w = e.Item.Bounds.Width;
            int h = e.Item.Bounds.Height;
            if (w <= 0 || h <= 0) return;

            _separatorPen ??= new Pen(Color.LightGray);

            var oldSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            int y = h / 2;
            g.DrawLine(_separatorPen, 6, y, w - 6, y);

            g.SmoothingMode = oldSmoothing;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e?.Item == null) return;

            bool topMenu = e.Item.Owner is MenuStrip;

            e.TextColor = !e.Item.Enabled
                ? _textDisabledColor
                : topMenu ? _textColor : _dropTextColor;

            e.TextFormat &= ~TextFormatFlags.HidePrefix;
            e.TextFormat |= TextFormatFlags.VerticalCenter;

            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            if (e?.Item == null) return;

            e.ArrowColor = e.Item.Enabled ? _dropTextColor : _textDisabledColor;
            base.OnRenderArrow(e);
        }

        private SolidBrush ResolveItemBrush(ToolStripItem item, bool topMenu)
        {
            if (!item.Enabled)
                return topMenu ? (_itemBackBrush ??= new SolidBrush(_itemBackColor))
                               : (_dropBackBrush ??= new SolidBrush(_dropDownBackColor));

            if (item.Pressed)
                return _pressedBackBrush ??= new SolidBrush(_itemPressedColor);

            if (item.Selected)
                return _hoverBackBrush ??= new SolidBrush(_itemHoverColor);

            return topMenu ? (_itemBackBrush ??= new SolidBrush(_itemBackColor))
                           : (_dropBackBrush ??= new SolidBrush(_dropDownBackColor));
        }

        private static GraphicsPath CreateRoundRectPath(Rectangle rect, int radius, bool topMenu)
        {
            var path = new GraphicsPath();

            int d = radius * 2;
            int left = rect.Left;
            int top = rect.Top;
            int right = rect.Right - 1;
            int bottom = rect.Bottom - 1;

            if (d <= 0 || rect.Width <= 1 || rect.Height <= 1)
            {
                path.AddRectangle(rect);
                return path;
            }

            if (topMenu)
            {
                path.AddLine(left, top, right, top);
                path.AddArc(right - d, bottom - d, d, d, 0, 90);
                path.AddArc(left, bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }

            path.AddArc(left, top, d, d, 180, 90);
            path.AddArc(right - d, top, d, d, 270, 90);
            path.AddArc(right - d, bottom - d, d, d, 0, 90);
            path.AddArc(left, bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        private static void ResetBrush(ref SolidBrush? brush) => DisposeObj(ref brush);
        private static void ResetPen(ref Pen? pen) => DisposeObj(ref pen);

        private static void DisposeObj<T>(ref T? obj) where T : class, IDisposable
        {
            obj?.Dispose();
            obj = null;
        }
    }
}
