using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _02_VuNgocLinh
{
    // ════════════════════════════════════════════════════════════════
    //  CÁC CONTROL DÙNG RIÊNG CHO FrmMain (kéo thả / chỉnh được trong Designer)
    //  Sau khi Build, các control này xuất hiện trong Toolbox, mục "02_VuNgocLinh Components".
    // ════════════════════════════════════════════════════════════════

    internal static class VnaiGfx
    {
        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;

            GraphicsPath p = new GraphicsPath();
            if (d <= 0)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>
    /// Panel có thể vẽ thêm: đường kẻ dưới / trên, và nền bo góc kèm viền.
    /// Dùng cho thanh tiêu đề, khối thương hiệu, thẻ người dùng, chân menu và ô tìm kiếm.
    /// </summary>
    public class VnaiPanel : Panel
    {
        private Color _bottomLine = Color.Empty;
        private Color _topLine = Color.Empty;
        private Color _roundFill = Color.Empty;
        private Color _roundBorder = Color.Empty;
        private int _radius;

        public VnaiPanel()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        }

        /// <summary>Màu đường kẻ ngang ở mép dưới (Empty = không vẽ).</summary>
        [Category("VNAI"), Description("Màu đường kẻ ở mép dưới. Để trống = không vẽ.")]
        public Color BottomLineColor
        {
            get { return _bottomLine; }
            set { _bottomLine = value; Invalidate(); }
        }
        private bool ShouldSerializeBottomLineColor() { return !_bottomLine.IsEmpty; }
        private void ResetBottomLineColor() { BottomLineColor = Color.Empty; }

        /// <summary>Màu đường kẻ ngang ở mép trên (Empty = không vẽ).</summary>
        [Category("VNAI"), Description("Màu đường kẻ ở mép trên. Để trống = không vẽ.")]
        public Color TopLineColor
        {
            get { return _topLine; }
            set { _topLine = value; Invalidate(); }
        }
        private bool ShouldSerializeTopLineColor() { return !_topLine.IsEmpty; }
        private void ResetTopLineColor() { TopLineColor = Color.Empty; }

        /// <summary>Màu nền của hình bo góc (chỉ vẽ khi CornerRadius &gt; 0).</summary>
        [Category("VNAI"), Description("Màu tô của hình bo góc (cần CornerRadius > 0).")]
        public Color RoundFillColor
        {
            get { return _roundFill; }
            set { _roundFill = value; Invalidate(); }
        }
        private bool ShouldSerializeRoundFillColor() { return !_roundFill.IsEmpty; }
        private void ResetRoundFillColor() { RoundFillColor = Color.Empty; }

        /// <summary>Màu viền của hình bo góc.</summary>
        [Category("VNAI"), Description("Màu viền của hình bo góc (cần CornerRadius > 0).")]
        public Color RoundBorderColor
        {
            get { return _roundBorder; }
            set { _roundBorder = value; Invalidate(); }
        }
        private bool ShouldSerializeRoundBorderColor() { return !_roundBorder.IsEmpty; }
        private void ResetRoundBorderColor() { RoundBorderColor = Color.Empty; }

        /// <summary>Bán kính bo góc; 0 = không vẽ hình bo góc.</summary>
        [Category("VNAI"), DefaultValue(0), Description("Bán kính bo góc; 0 = không bo.")]
        public int CornerRadius
        {
            get { return _radius; }
            set { _radius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (_radius > 0 && !_roundFill.IsEmpty && Width > 2 && Height > 2)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = VnaiGfx.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), _radius))
                using (SolidBrush br = new SolidBrush(_roundFill))
                {
                    g.FillPath(br, gp);
                    if (!_roundBorder.IsEmpty)
                    {
                        using (Pen pen = new Pen(_roundBorder))
                            g.DrawPath(pen, gp);
                    }
                }
            }

            if (!_bottomLine.IsEmpty)
            {
                using (Pen pen = new Pen(_bottomLine))
                    g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
            }

            if (!_topLine.IsEmpty)
            {
                using (Pen pen = new Pen(_topLine))
                    g.DrawLine(pen, 0, 0, Width, 0);
            }
        }
    }

    /// <summary>Nút menu dọc: ô biểu tượng màu + tên mục; đổi nền khi rê chuột / đang chọn.</summary>
    public class VnaiSidebarButton : Control
    {
        private static readonly Font IconFont = new Font("Segoe UI Emoji", 10F);
        private bool _active;
        private bool _hover;
        private string _icon = string.Empty;
        private Color _iconColor = Color.FromArgb(99, 102, 241);

        /// <summary>Biểu tượng (emoji hoặc ký tự) vẽ trong ô màu bên trái.</summary>
        [Category("VNAI"), DefaultValue(""), Description("Biểu tượng (emoji / ký tự) trong ô màu bên trái.")]
        public string Icon
        {
            get { return _icon; }
            set { _icon = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>Màu nền của ô biểu tượng.</summary>
        [Category("VNAI"), Description("Màu nền của ô biểu tượng.")]
        public Color IconColor
        {
            get { return _iconColor; }
            set { _iconColor = value; Invalidate(); }
        }
        private bool ShouldSerializeIconColor() { return _iconColor != Color.FromArgb(99, 102, 241); }
        private void ResetIconColor() { IconColor = Color.FromArgb(99, 102, 241); }

        /// <summary>true = mục đang được chọn (nền sáng hơn, chữ trắng).</summary>
        [Category("VNAI"), DefaultValue(false), Description("Mục đang được chọn.")]
        public bool Active
        {
            get { return _active; }
            set
            {
                if (_active == value) return;
                _active = value;
                Invalidate();
            }
        }

        public VnaiSidebarButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Size = new Size(200, 42);
            Font = new Font("Segoe UI Semibold", 9.5F);
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.FromArgb(203, 213, 225);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(8, 2, Width - 16, Height - 4);
            if (_active || _hover)
            {
                Color nen = _active ? Color.FromArgb(30, 41, 59) : Color.FromArgb(22, 32, 52);
                using (GraphicsPath gp = VnaiGfx.RoundRect(r, 10))
                using (SolidBrush b = new SolidBrush(nen))
                    g.FillPath(b, gp);
            }

            Rectangle ib = new Rectangle(r.X + 8, r.Y + (r.Height - 26) / 2, 26, 26);
            using (GraphicsPath gp = VnaiGfx.RoundRect(ib, 8))
            using (SolidBrush b = new SolidBrush(_iconColor))
                g.FillPath(b, gp);

            TextRenderer.DrawText(g, _icon, IconFont, ib, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            Rectangle tr = new Rectangle(ib.Right + 12, r.Y, Math.Max(10, r.Right - ib.Right - 18), r.Height);
            TextRenderer.DrawText(g, Text, Font, tr, _active ? Color.White : ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>Ô màu bo góc (hoặc tròn) có chữ ở giữa: dùng cho logo và avatar.</summary>
    public class VnaiBadge : Control
    {
        private Color _fill = Color.FromArgb(99, 102, 241);
        private bool _circle;

        /// <summary>Màu nền của ô.</summary>
        [Category("VNAI"), Description("Màu nền của ô.")]
        public Color Fill
        {
            get { return _fill; }
            set { _fill = value; Invalidate(); }
        }
        private bool ShouldSerializeFill() { return _fill != Color.FromArgb(99, 102, 241); }
        private void ResetFill() { Fill = Color.FromArgb(99, 102, 241); }

        /// <summary>true = hình tròn; false = vuông bo góc.</summary>
        [Category("VNAI"), DefaultValue(false), Description("true = hình tròn; false = vuông bo góc.")]
        public bool Circle
        {
            get { return _circle; }
            set { _circle = value; Invalidate(); }
        }

        public VnaiBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Size = new Size(42, 42);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath gp = _circle ? new GraphicsPath() : VnaiGfx.RoundRect(r, 12))
            using (SolidBrush b = new SolidBrush(_fill))
            {
                if (_circle) gp.AddEllipse(r);
                g.FillPath(b, gp);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }
}
