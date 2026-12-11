using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _02_VuNgocLinh.GUI.Popups
{
    // ════════════════════════════════════════════════════════════════════
    // Các control tự vẽ (GDI+) dùng riêng cho màn hình đăng nhập FrmLogin.
    // Không phụ thuộc thư viện ngoài.
    // ════════════════════════════════════════════════════════════════════

    internal static class LoginGfx
    {
        public static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        public static readonly Color IndigoHover = Color.FromArgb(67, 56, 202);
        public static readonly Color IndigoDown = Color.FromArgb(55, 48, 163);
        public static readonly Color IndigoDisabled = Color.FromArgb(165, 180, 252);
        public static readonly Color Gray400 = Color.FromArgb(156, 163, 175);
        public static readonly Color Gray300 = Color.FromArgb(209, 213, 219);
        public static readonly Color Gray200 = Color.FromArgb(229, 231, 235);
        public static readonly Color Gray600 = Color.FromArgb(75, 85, 99);
        public static readonly Color Gray900 = Color.FromArgb(17, 24, 39);

        public static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 1f)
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

        public static void Quality(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }

        /// <summary>
        /// Vẽ icon nhỏ (đặc) trong hình vuông <paramref name="box"/>.
        /// <paramref name="cut"/> là màu nền phía sau, dùng để "khoét" các chi tiết (cửa, cửa sổ, lỗ bánh răng).
        /// </summary>
        public static void DrawGlyph(Graphics g, LoginGlyph glyph, RectangleF box, Color color, Color cut)
        {
            float x = box.X, y = box.Y, w = box.Width, h = box.Height;
            using (var br = new SolidBrush(color))
            using (var cutBr = new SolidBrush(cut))
            {
                switch (glyph)
                {
                    case LoginGlyph.Building: // trường học
                        g.FillPolygon(br, new[]
                        {
                            new PointF(x + w / 2f, y),
                            new PointF(x + w, y + h * 0.38f),
                            new PointF(x, y + h * 0.38f)
                        });
                        g.FillRectangle(br, x + w * 0.1f, y + h * 0.44f, w * 0.8f, h * 0.56f);
                        g.FillRectangle(cutBr, x + w * 0.42f, y + h * 0.68f, w * 0.16f, h * 0.32f);   // cửa
                        g.FillRectangle(cutBr, x + w * 0.2f, y + h * 0.54f, w * 0.14f, h * 0.14f);    // cửa sổ trái
                        g.FillRectangle(cutBr, x + w * 0.66f, y + h * 0.54f, w * 0.14f, h * 0.14f);   // cửa sổ phải
                        break;

                    case LoginGlyph.UserCog: // người dùng + bánh răng (quản trị)
                        g.FillEllipse(br, x + w * 0.14f, y, w * 0.38f, w * 0.38f);
                        g.FillPie(br, x, y + h * 0.46f, w * 0.66f, h * 0.9f, 180, 180);
                        float gx = x + w * 0.60f, gy = y + h * 0.52f, gs = w * 0.40f;
                        g.FillEllipse(br, gx, gy, gs, gs);
                        g.FillEllipse(cutBr, gx + gs * 0.30f, gy + gs * 0.30f, gs * 0.40f, gs * 0.40f);
                        using (var tooth = new Pen(color, Math.Max(1.2f, w / 8f)))
                        {
                            float cx = gx + gs / 2f, cy = gy + gs / 2f, r0 = gs * 0.45f, r1 = gs * 0.62f;
                            for (int k = 0; k < 4; k++)
                            {
                                double a = k * Math.PI / 2.0;
                                g.DrawLine(tooth,
                                    cx + (float)Math.Cos(a) * r0, cy + (float)Math.Sin(a) * r0,
                                    cx + (float)Math.Cos(a) * r1, cy + (float)Math.Sin(a) * r1);
                            }
                        }
                        break;

                    case LoginGlyph.Shield: // khiên bảo mật (hai tông màu)
                        using (var path = new GraphicsPath())
                        {
                            path.AddLine(x + w / 2f, y, x + w, y + h * 0.18f);
                            path.AddLine(x + w, y + h * 0.18f, x + w, y + h * 0.5f);
                            path.AddBezier(x + w, y + h * 0.5f, x + w, y + h * 0.78f, x + w / 2f, y + h, x + w / 2f, y + h);
                            path.AddBezier(x + w / 2f, y + h, x + w / 2f, y + h, x, y + h * 0.78f, x, y + h * 0.5f);
                            path.AddLine(x, y + h * 0.5f, x, y + h * 0.18f);
                            path.CloseFigure();

                            using (var light = new SolidBrush(Color.FromArgb(120, color)))
                                g.FillPath(light, path);
                            var state = g.Save();
                            g.SetClip(new RectangleF(x, y, w / 2f, h));
                            g.FillPath(br, path);
                            g.Restore(state);
                        }
                        break;

                    case LoginGlyph.Book: // sách mở
                        g.FillPolygon(br, new[]
                        {
                            new PointF(x, y + h * 0.16f),
                            new PointF(x + w * 0.47f, y + h * 0.30f),
                            new PointF(x + w * 0.47f, y + h * 0.96f),
                            new PointF(x, y + h * 0.80f)
                        });
                        g.FillPolygon(br, new[]
                        {
                            new PointF(x + w, y + h * 0.16f),
                            new PointF(x + w * 0.53f, y + h * 0.30f),
                            new PointF(x + w * 0.53f, y + h * 0.96f),
                            new PointF(x + w, y + h * 0.80f)
                        });
                        break;
                }
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    // Panel thương hiệu bên trái: nền gradient + logo + tiêu đề + 3 thẻ tính năng
    // ────────────────────────────────────────────────────────────────────
    internal class BrandPanel : Control
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BrandTitle { get; set; } = "VNAI";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string BrandSubtitle { get; set; } = string.Empty;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] FeatureTitles { get; set; } = new string[0];

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] FeatureDescriptions { get; set; } = new string[0];

        public BrandPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            LoginGfx.Quality(g);
            Rectangle rc = ClientRectangle;
            if (rc.Width <= 0 || rc.Height <= 0) return;

            // 1) Nền gradient indigo -> tím
            using (var br = new LinearGradientBrush(rc, Color.FromArgb(88, 80, 230), Color.FromArgb(108, 33, 168), 45f))
            {
                var blend = new ColorBlend(3);
                blend.Colors = new[]
                {
                    Color.FromArgb(88, 80, 230),
                    Color.FromArgb(66, 56, 203),
                    Color.FromArgb(108, 33, 168)
                };
                blend.Positions = new[] { 0f, 0.5f, 1f };
                br.InterpolationColors = blend;
                g.FillRectangle(br, rc);
            }

            // 2) Vệt sáng mờ góc trên trái
            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(-rc.Width * 0.25f, -rc.Height * 0.25f, rc.Width * 0.95f, rc.Height * 0.75f);
                using (var pg = new PathGradientBrush(gp))
                {
                    pg.CenterColor = Color.FromArgb(48, 255, 255, 255);
                    pg.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                    g.FillPath(pg, gp);
                }
            }

            // 3) Nội dung căn giữa theo chiều dọc
            const int logoSize = 90;
            const int cardW = 420;
            const int cardH = 76;
            const int cardGap = 14;
            int n = Math.Min(FeatureTitles.Length, FeatureDescriptions.Length);
            int totalH = logoSize + 26 + 52 + 8 + 56 + 40 + (n > 0 ? n * cardH + (n - 1) * cardGap : 0);
            int y = Math.Max(24, (rc.Height - totalH) / 2);
            int cx = rc.Width / 2;

            // logo
            var logoRect = new RectangleF(cx - logoSize / 2f, y, logoSize, logoSize);
            using (var path = LoginGfx.RoundedRect(logoRect, 24))
            using (var fill = new SolidBrush(Color.FromArgb(64, 255, 255, 255)))
                g.FillPath(fill, path);
            DrawMortarboard(g, logoRect);
            y += logoSize + 26;

            // tiêu đề
            using (var f = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point))
                TextRenderer.DrawText(g, BrandTitle, f, new Rectangle(0, y, rc.Width, 52), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            y += 52 + 8;

            // phụ đề (tối đa 2 dòng)
            using (var f = new Font("Segoe UI", 12.5F, FontStyle.Regular, GraphicsUnit.Point))
                TextRenderer.DrawText(g, BrandSubtitle, f, new Rectangle(cx - cardW / 2, y, cardW, 56),
                    Color.FromArgb(224, 231, 255),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            y += 56 + 40;

            // các thẻ tính năng
            for (int i = 0; i < n; i++)
            {
                var card = new RectangleF(cx - cardW / 2f, y, cardW, cardH);
                using (var path = LoginGfx.RoundedRect(card, 14))
                using (var fill = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                    g.FillPath(fill, path);

                var iconBox = new RectangleF(card.X + 16, card.Y + (cardH - 44) / 2f, 44, 44);
                using (var path = LoginGfx.RoundedRect(iconBox, 11))
                using (var fill = new SolidBrush(Color.FromArgb(52, 255, 255, 255)))
                    g.FillPath(fill, path);
                DrawFeatureIcon(g, i, iconBox);

                var textX = (int)card.X + 16 + 44 + 16;
                using (var f = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point))
                    TextRenderer.DrawText(g, FeatureTitles[i], f, new Rectangle(textX, (int)card.Y + 14, cardW - 90, 24),
                        Color.White, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                using (var f = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point))
                    TextRenderer.DrawText(g, FeatureDescriptions[i], f, new Rectangle(textX, (int)card.Y + 40, cardW - 90, 22),
                        Color.FromArgb(199, 210, 254), TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

                y += cardH + cardGap;
            }
        }

        // Mũ tốt nghiệp
        private static void DrawMortarboard(Graphics g, RectangleF box)
        {
            float cx = box.X + box.Width / 2f;
            float cy = box.Y + box.Height / 2f;
            using (var white = new SolidBrush(Color.White))
            {
                g.FillPolygon(white, new[]
                {
                    new PointF(cx - 30, cy - 5),
                    new PointF(cx, cy - 20),
                    new PointF(cx + 30, cy - 5),
                    new PointF(cx, cy + 10)
                });
                g.FillPolygon(white, new[]
                {
                    new PointF(cx - 17, cy + 4),
                    new PointF(cx, cy + 13),
                    new PointF(cx + 17, cy + 4),
                    new PointF(cx + 17, cy + 17),
                    new PointF(cx, cy + 25),
                    new PointF(cx - 17, cy + 17)
                });
                using (var pen = new Pen(Color.White, 2f))
                    g.DrawLine(pen, cx + 27, cy - 3, cx + 27, cy + 15);
                g.FillEllipse(white, cx + 24, cy + 14, 6, 6);
            }
        }

        // 0 = khách hàng, 1 = báo giá/hợp đồng, 2 = báo cáo
        private static void DrawFeatureIcon(Graphics g, int kind, RectangleF box)
        {
            float cx = box.X + box.Width / 2f;
            float cy = box.Y + box.Height / 2f;
            using (var white = new SolidBrush(Color.White))
            {
                switch (kind % 3)
                {
                    case 0: // hai người
                        g.FillEllipse(white, cx - 12, cy - 11, 9, 9);
                        g.FillEllipse(white, cx + 3, cy - 11, 9, 9);
                        g.FillPie(white, cx - 16, cy, 17, 20, 180, 180);
                        g.FillPie(white, cx - 1, cy, 17, 20, 180, 180);
                        break;
                    case 1: // tài liệu
                        using (var path = LoginGfx.RoundedRect(new RectangleF(cx - 9, cy - 12, 18, 24), 3))
                            g.FillPath(white, path);
                        using (var pen = new Pen(Color.FromArgb(120, 79, 70, 229), 1.8f))
                        {
                            g.DrawLine(pen, cx - 5, cy - 5, cx + 5, cy - 5);
                            g.DrawLine(pen, cx - 5, cy, cx + 5, cy);
                            g.DrawLine(pen, cx - 5, cy + 5, cx + 1, cy + 5);
                        }
                        break;
                    default: // biểu đồ cột
                        g.FillRectangle(white, cx - 12, cy + 1, 6, 11);
                        g.FillRectangle(white, cx - 3, cy - 6, 6, 18);
                        g.FillRectangle(white, cx + 6, cy - 12, 6, 24);
                        break;
                }
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    // Thẻ bo góc có bóng đổ nhẹ (chứa form đăng nhập)
    // Vùng bóng nằm trong ShadowSize px quanh mép control; control con đặt lệch vào trong.
    // ────────────────────────────────────────────────────────────────────
    internal class RoundedPanel : Panel
    {
        public int Radius { get; set; } = 20;
        public int ShadowSize { get; set; } = 10;
        public Color FillColor { get; set; } = Color.White;
        public Color BorderColor { get; set; } = LoginGfx.Gray200;

        /// <summary>Màu vùng ngoài thẻ (nơi vẽ bóng đổ) - nên trùng màu nền của control cha.</summary>
        public Color MarginColor { get; set; } = Color.FromArgb(249, 250, 251);

        public RoundedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(MarginColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            LoginGfx.Quality(g);

            var card = new RectangleF(ShadowSize, ShadowSize, Width - 2 * ShadowSize - 1, Height - 2 * ShadowSize - 1);

            // bóng đổ: nhiều lớp mờ chồng nhau, lệch xuống 3px
            for (int i = ShadowSize; i >= 1; i--)
            {
                var r = new RectangleF(card.X - i, card.Y - i + 3, card.Width + 2 * i, card.Height + 2 * i);
                using (var path = LoginGfx.RoundedRect(r, Radius + i))
                using (var br = new SolidBrush(Color.FromArgb(3, 17, 24, 39)))
                    g.FillPath(br, path);
            }

            using (var path = LoginGfx.RoundedRect(card, Radius))
            {
                using (var br = new SolidBrush(FillColor))
                    g.FillPath(br, path);
                using (var pen = new Pen(BorderColor, 1f))
                    g.DrawPath(pen, path);
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    // Thanh chọn 2 tab dạng "viên thuốc" (Tài khoản VNAI | Admin hệ thống)
    // ────────────────────────────────────────────────────────────────────
    internal class SegmentedTabs : Control
    {
        private string[] _items = new[] { "Tab 1", "Tab 2" };
        private int _selected;
        private int _hover = -1;
        private LoginGlyph[] _glyphs = new LoginGlyph[0];
        private const int Pad = 4;

        public event EventHandler SelectedIndexChanged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] Items
        {
            get { return _items; }
            set
            {
                _items = value ?? new string[0];
                if (_selected >= _items.Length) _selected = 0;
                Invalidate();
            }
        }

        /// <summary>Icon hiển thị trước chữ của từng tab (cùng thứ tự với Items).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LoginGlyph[] Glyphs
        {
            get { return _glyphs; }
            set { _glyphs = value ?? new LoginGlyph[0]; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get { return _selected; }
            set
            {
                if (value < 0 || value >= _items.Length || value == _selected) return;
                _selected = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public SegmentedTabs()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Height = 44;
        }

        private int IndexAt(int x)
        {
            if (_items.Length == 0) return -1;
            float w = (Width - 2f * Pad) / _items.Length;
            int idx = (int)((x - Pad) / w);
            return Math.Max(0, Math.Min(_items.Length - 1, idx));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = IndexAt(e.X);
            if (idx != _hover) { _hover = idx; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int idx = IndexAt(e.X);
            if (idx >= 0) SelectedIndex = idx;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left) SelectedIndex = _selected - 1;
            else if (e.KeyCode == Keys.Right) SelectedIndex = _selected + 1;
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            LoginGfx.Quality(g);

            var outer = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var path = LoginGfx.RoundedRect(outer, 12))
            using (var br = new SolidBrush(Color.FromArgb(243, 244, 246)))
                g.FillPath(br, path);

            if (_items.Length == 0) return;
            float w = (Width - 2f * Pad) / _items.Length;

            for (int i = 0; i < _items.Length; i++)
            {
                var seg = new RectangleF(Pad + i * w, Pad, w, Height - 2f * Pad - 1);
                bool sel = i == _selected;

                if (sel)
                {
                    using (var path = LoginGfx.RoundedRect(seg, 9))
                    {
                        using (var br = new SolidBrush(Color.White))
                            g.FillPath(br, path);
                        using (var pen = new Pen(Focused ? LoginGfx.Indigo : LoginGfx.Gray200, Focused ? 1.5f : 1f))
                            g.DrawPath(pen, path);
                    }
                }

                using (var f = new Font("Segoe UI", 9.5F, sel ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point))
                {
                    Color c = sel ? LoginGfx.Indigo : (i == _hover ? LoginGfx.Gray900 : LoginGfx.Gray600);
                    LoginGlyph glyph = i < _glyphs.Length ? _glyphs[i] : LoginGlyph.None;
                    Rectangle textRect = Rectangle.Round(seg);
                    TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;

                    if (glyph == LoginGlyph.None)
                    {
                        TextRenderer.DrawText(g, _items[i], f, textRect, c, flags | TextFormatFlags.HorizontalCenter);
                    }
                    else
                    {
                        // icon + chữ, căn giữa trong tab
                        const int iconSize = 16;
                        const int gap = 8;
                        int textW = TextRenderer.MeasureText(g, _items[i], f, new Size(int.MaxValue, int.MaxValue),
                            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                        textW = Math.Min(textW, Math.Max(10, textRect.Width - iconSize - gap - 12));
                        float startX = textRect.X + (textRect.Width - (iconSize + gap + textW)) / 2f;

                        // màu "khoét" = màu nền phía sau icon (tab đang chọn: trắng; tab còn lại: xám nhạt)
                        LoginGfx.DrawGlyph(g, glyph,
                            new RectangleF(startX, seg.Y + (seg.Height - iconSize) / 2f, iconSize, iconSize),
                            c, sel ? Color.White : Color.FromArgb(243, 244, 246));

                        TextRenderer.DrawText(g, _items[i], f,
                            new Rectangle((int)(startX + iconSize + gap), textRect.Y, textW + 2, textRect.Height), c,
                            flags | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                    }
                }
            }
        }
    }

    internal enum LoginIcon
    {
        None,
        User,
        Lock
    }

    // Icon nhỏ dùng cho tab và dòng ghi chú (vẽ bằng LoginGfx.DrawGlyph)
    internal enum LoginGlyph
    {
        None,
        Building,   // trường học
        UserCog,    // quản trị hệ thống
        Shield,     // bảo mật
        Book        // hướng dẫn
    }

    // ────────────────────────────────────────────────────────────────────
    // Nhãn một dòng có icon ở đầu, căn giữa: dùng cho dòng ghi chú (icon khiên)
    // và liên kết "Hướng dẫn sử dụng" (icon sách, Clickable = true).
    // ────────────────────────────────────────────────────────────────────
    internal class GlyphLabel : Control
    {
        private LoginGlyph _glyph = LoginGlyph.None;
        private Color _glyphColor = LoginGfx.Gray400;
        private bool _clickable;
        private bool _hover;

        public GlyphLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Height = 22;
        }

        [DefaultValue(LoginGlyph.None)]
        public LoginGlyph Glyph
        {
            get { return _glyph; }
            set { _glyph = value; Invalidate(); }
        }

        public Color GlyphColor
        {
            get { return _glyphColor; }
            set { _glyphColor = value; Invalidate(); }
        }

        private bool ShouldSerializeGlyphColor() { return _glyphColor != LoginGfx.Gray400; }
        private void ResetGlyphColor() { _glyphColor = LoginGfx.Gray400; }

        /// <summary>true = hiển thị con trỏ bàn tay, đổi màu và gạch chân khi rê chuột.</summary>
        [DefaultValue(false)]
        public bool Clickable
        {
            get { return _clickable; }
            set
            {
                _clickable = value;
                Cursor = value ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Invalidate(); }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (_clickable) { _hover = true; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hover) { _hover = false; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            LoginGfx.Quality(g);

            bool hot = _clickable && _hover;
            Color textColor = hot ? LoginGfx.IndigoDown : ForeColor;
            Color glyphColor = hot ? LoginGfx.IndigoDown : _glyphColor;

            int icon = Math.Max(12, (int)Math.Round(Font.GetHeight(g) * 0.85f));
            const int gap = 6;
            bool hasGlyph = _glyph != LoginGlyph.None;

            Font drawFont = hot ? new Font(Font, Font.Style | FontStyle.Underline) : Font;
            try
            {
                Size ts = TextRenderer.MeasureText(g, Text, drawFont, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

                int total = (hasGlyph ? icon + gap : 0) + ts.Width;
                int maxTextW = Math.Max(10, Width - (hasGlyph ? icon + gap : 0));
                int textW = Math.Min(ts.Width, maxTextW);
                total = (hasGlyph ? icon + gap : 0) + textW;
                float startX = Math.Max(0f, (Width - total) / 2f);

                if (hasGlyph)
                {
                    LoginGfx.DrawGlyph(g, _glyph,
                        new RectangleF(startX, (Height - icon) / 2f, icon, icon), glyphColor, BackColor);
                    startX += icon + gap;
                }

                TextRenderer.DrawText(g, Text, drawFont, new Rectangle((int)startX, 0, textW + 2, Height), textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
            finally
            {
                if (hot) drawFont.Dispose();
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    // Ô nhập có icon bên trái, viền bo góc, đổi màu viền khi focus,
    // placeholder (cue banner) và nút con mắt hiện/ẩn mật khẩu.
    // ────────────────────────────────────────────────────────────────────
    internal class IconTextBox : Panel
    {
        private const int EM_SETCUEBANNER = 0x1501;
        private const int LeftPad = 46;
        private const int RightPadPlain = 14;
        private const int RightPadToggle = 46;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly TextBox _txt = new TextBox();
        private bool _focused;
        private bool _showToggle;
        private bool _revealed;
        private bool _isPassword;
        private string _placeholder = string.Empty;
        private LoginIcon _icon = LoginIcon.User;

        public IconTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Height = 46;

            _txt.BorderStyle = BorderStyle.None;
            _txt.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            _txt.BackColor = Color.White;
            _txt.ForeColor = LoginGfx.Gray900;
            _txt.GotFocus += delegate { _focused = true; Invalidate(); };
            _txt.LostFocus += delegate { _focused = false; Invalidate(); };
            _txt.TextChanged += delegate { OnTextChanged(EventArgs.Empty); };
            _txt.HandleCreated += delegate { ApplyPlaceholder(); };
            _txt.KeyDown += delegate (object s, KeyEventArgs e) { OnKeyDown(e); };
            Controls.Add(_txt);
            LayoutInner();
        }

        [Browsable(true)]
        public override string Text
        {
            get { return _txt.Text; }
            set { _txt.Text = value ?? string.Empty; }
        }

        [DefaultValue("")]
        public string PlaceholderText
        {
            get { return _placeholder; }
            set { _placeholder = value ?? string.Empty; ApplyPlaceholder(); }
        }

        [DefaultValue(LoginIcon.User)]
        public LoginIcon Icon
        {
            get { return _icon; }
            set { _icon = value; Invalidate(); }
        }

        /// <summary>true = ô mật khẩu (ẩn ký tự, có nút con mắt).</summary>
        [DefaultValue(false)]
        public bool IsPassword
        {
            get { return _isPassword; }
            set
            {
                _isPassword = value;
                _showToggle = value;
                _revealed = false;
                _txt.UseSystemPasswordChar = value;
                LayoutInner();
                Invalidate();
            }
        }

        public void FocusInput()
        {
            _txt.Focus();
        }

        public void SelectAllText()
        {
            _txt.SelectAll();
        }

        private void ApplyPlaceholder()
        {
            if (_txt.IsHandleCreated)
                SendMessage(_txt.Handle, EM_SETCUEBANNER, (IntPtr)1, _placeholder);
        }

        private void LayoutInner()
        {
            int right = _showToggle ? RightPadToggle : RightPadPlain;
            _txt.Width = Math.Max(20, Width - LeftPad - right);
            _txt.Location = new Point(LeftPad, Math.Max(0, (Height - _txt.Height) / 2));
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            LayoutInner();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_showToggle && e.X >= Width - RightPadToggle)
            {
                _revealed = !_revealed;
                _txt.UseSystemPasswordChar = !_revealed;
                Invalidate();
            }
            _txt.Focus();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            LoginGfx.Quality(g);

            var rect = new RectangleF(1f, 1f, Width - 3f, Height - 3f);
            using (var path = LoginGfx.RoundedRect(rect, 12))
            {
                using (var br = new SolidBrush(Color.White))
                    g.FillPath(br, path);
                using (var pen = new Pen(_focused ? LoginGfx.Indigo : LoginGfx.Gray300, _focused ? 2f : 1f))
                    g.DrawPath(pen, path);
            }

            DrawLeftIcon(g, new RectangleF(15, (Height - 20) / 2f, 20, 20));
            if (_showToggle)
                DrawEye(g, new RectangleF(Width - 36, (Height - 18) / 2f, 24, 18), _revealed);
        }

        private void DrawLeftIcon(Graphics g, RectangleF r)
        {
            Color c = _focused ? LoginGfx.Indigo : LoginGfx.Gray400;
            using (var br = new SolidBrush(c))
            using (var pen = new Pen(c, 2f))
            {
                if (_icon == LoginIcon.User)
                {
                    g.FillEllipse(br, r.X + 5, r.Y + 1, 10, 10);
                    g.FillPie(br, r.X + 1, r.Y + 12, 18, 16, 180, 180);
                }
                else if (_icon == LoginIcon.Lock)
                {
                    g.DrawArc(pen, r.X + 5, r.Y + 1, 10, 12, 180, 180);
                    g.DrawLine(pen, r.X + 5, r.Y + 7, r.X + 5, r.Y + 9);
                    g.DrawLine(pen, r.X + 15, r.Y + 7, r.X + 15, r.Y + 9);
                    using (var path = LoginGfx.RoundedRect(new RectangleF(r.X + 2, r.Y + 8, 16, 12), 3))
                        g.FillPath(br, path);
                }
            }
        }

        private static void DrawEye(Graphics g, RectangleF r, bool open)
        {
            using (var pen = new Pen(LoginGfx.Gray400, 1.8f))
            using (var br = new SolidBrush(LoginGfx.Gray400))
            {
                g.DrawEllipse(pen, r.X, r.Y + 2, r.Width, r.Height - 4);
                g.FillEllipse(br, r.X + r.Width / 2f - 3.5f, r.Y + r.Height / 2f - 3.5f, 7, 7);
                if (!open)
                    g.DrawLine(pen, r.X + 2, r.Bottom, r.Right - 2, r.Y);
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    // Nút bo góc màu indigo, có icon "đăng nhập"
    // ────────────────────────────────────────────────────────────────────
    internal class RoundedButton : Button
    {
        private bool _hover;
        private bool _down;

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            ForeColor = Color.White;
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; _down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs mevent) { base.OnMouseDown(mevent); _down = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs mevent) { base.OnMouseUp(mevent); _down = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            LoginGfx.Quality(g);
            g.Clear(Parent != null ? Parent.BackColor : Color.White);

            Color fill = !Enabled ? LoginGfx.IndigoDisabled
                       : _down ? LoginGfx.IndigoDown
                       : _hover ? LoginGfx.IndigoHover
                       : LoginGfx.Indigo;

            var rect = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var path = LoginGfx.RoundedRect(rect, 12))
            using (var br = new SolidBrush(fill))
                g.FillPath(br, path);

            const int iconW = 18;
            const int gap = 8;
            Size textSize = TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            float startX = (Width - (iconW + gap + textSize.Width)) / 2f;
            float cy = Height / 2f;

            using (var pen = new Pen(Color.White, 2f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLine(pen, startX, cy, startX + 9, cy);
                g.DrawLines(pen, new[]
                {
                    new PointF(startX + 5, cy - 4),
                    new PointF(startX + 9, cy),
                    new PointF(startX + 5, cy + 4)
                });
                g.DrawLines(pen, new[]
                {
                    new PointF(startX + 12, cy - 7),
                    new PointF(startX + 17, cy - 7),
                    new PointF(startX + 17, cy + 7),
                    new PointF(startX + 12, cy + 7)
                });
            }

            var textRect = new Rectangle((int)(startX + iconW + gap), 0, textSize.Width + 4, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
