using _02_VuNgocLinh.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace _02_VuNgocLinh.GUI.Popups
{
    /// <summary>
    /// Hộp kết quả của tìm kiếm toàn cục, hiện ngay dưới ô tìm kiếm ở thanh tiêu đề FrmMain.
    /// Không bao giờ nhận focus / kích hoạt (WS_EX_NOACTIVATE) để người dùng vẫn gõ tiếp trong ô tìm kiếm;
    /// FrmMain chuyển phím mũi tên, Enter cho hộp này qua XuLyPhim.
    /// Không có Designer: toàn bộ giao diện được vẽ bằng code (xem DanhSachKetQuaControl bên dưới).
    /// </summary>
    internal sealed class KetQuaTimKiemPopup : Form
    {
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int CS_DROPSHADOW = 0x00020000;
        private const int WM_MOUSEACTIVATE = 0x0021;
        private const int MA_NOACTIVATE = 3;

        private const int CaoToiDa = 470;

        private readonly DanhSachKetQuaControl lst = new DanhSachKetQuaControl();

        /// <summary>Người dùng chọn một kết quả; KetQuaTimKiemDTO = null khi chọn dòng "Xem tất cả" của nhóm.</summary>
        public event Action<NhomKetQuaTimKiemDTO, KetQuaTimKiemDTO> ChonKetQua;

        public KetQuaTimKiemPopup()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(226, 232, 240);   // màu viền (Padding 1px)
            Padding = new Padding(1);
            Size = new Size(460, 80);

            lst.Dock = DockStyle.Fill;
            lst.BamDong += LstBamDong;
            Controls.Add(lst);
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEACTIVATE)
            {
                m.Result = (IntPtr)MA_NOACTIVATE;
                return;
            }
            base.WndProc(ref m);
        }

        // ════════════════════════════════════════════════════
        //  NỘI DUNG
        // ════════════════════════════════════════════════════
        public void HienThongBao(string noiDung)
        {
            List<DanhSachKetQuaControl.Dong> ds = new List<DanhSachKetQuaControl.Dong>
            {
                new DanhSachKetQuaControl.Dong { Loai = DanhSachKetQuaControl.LoaiDong.ThongBao, Text = noiDung }
            };
            lst.DatDong(ds);
            CapNhatChieuCao();
        }

        public void HienKetQua(List<NhomKetQuaTimKiemDTO> nhom, string loi)
        {
            List<DanhSachKetQuaControl.Dong> ds = new List<DanhSachKetQuaControl.Dong>();

            if (nhom != null)
            {
                foreach (NhomKetQuaTimKiemDTO g in nhom)
                {
                    ds.Add(new DanhSachKetQuaControl.Dong
                    {
                        Loai = DanhSachKetQuaControl.LoaiDong.Nhom,
                        Nhom = g,
                        Text = g.Icon + "  " + g.Ten.ToUpper(new CultureInfo("vi-VN"))
                    });

                    foreach (KetQuaTimKiemDTO kq in g.KetQua)
                        ds.Add(new DanhSachKetQuaControl.Dong { Loai = DanhSachKetQuaControl.LoaiDong.KetQua, Nhom = g, KetQua = kq });

                    if (g.CoThem)
                        ds.Add(new DanhSachKetQuaControl.Dong
                        {
                            Loai = DanhSachKetQuaControl.LoaiDong.XemThem,
                            Nhom = g,
                            Text = "Xem tất cả trong " + g.Ten + "  →"
                        });
                }
            }

            bool coKetQua = ds.Count > 0;
            if (!coKetQua)
            {
                ds.Add(new DanhSachKetQuaControl.Dong
                {
                    Loai = DanhSachKetQuaControl.LoaiDong.ThongBao,
                    Text = string.IsNullOrEmpty(loi) ? "Không có kết quả phù hợp." : "Không tìm được: " + loi
                });
            }
            else if (!string.IsNullOrEmpty(loi))
            {
                ds.Add(new DanhSachKetQuaControl.Dong
                {
                    Loai = DanhSachKetQuaControl.LoaiDong.ThongBao,
                    Text = "Một số phân hệ không tìm được: " + loi
                });
            }

            lst.DatDong(ds);
            CapNhatChieuCao();
        }

        private void CapNhatChieuCao()
        {
            Height = Math.Min(lst.TongCao, CaoToiDa) + Padding.Vertical;
        }

        // ════════════════════════════════════════════════════
        //  PHÍM / CHỌN
        // ════════════════════════════════════════════════════
        /// <summary>Xử lý phím do ô tìm kiếm chuyển sang. Trả về true nếu hộp đã dùng phím đó.</summary>
        public bool XuLyPhim(Keys phim)
        {
            switch (phim)
            {
                case Keys.Down: return lst.DiChuyen(1);
                case Keys.Up: return lst.DiChuyen(-1);
                case Keys.PageDown: return lst.DiChuyen(5);
                case Keys.PageUp: return lst.DiChuyen(-5);
                case Keys.Enter: return MoDongDangChon();
                default: return false;
            }
        }

        private bool MoDongDangChon()
        {
            DanhSachKetQuaControl.Dong d = lst.DongDangChon;
            if (d == null) return false;
            RaiseChon(d);
            return true;
        }

        private void LstBamDong(DanhSachKetQuaControl.Dong d)
        {
            RaiseChon(d);
        }

        private void RaiseChon(DanhSachKetQuaControl.Dong d)
        {
            Action<NhomKetQuaTimKiemDTO, KetQuaTimKiemDTO> h = ChonKetQua;
            if (h != null && d != null && d.Nhom != null) h(d.Nhom, d.KetQua);
        }
    }

    /// <summary>
    /// Danh sách tự vẽ: tiêu đề nhóm, kết quả (mã + tên + thông tin tóm tắt), dòng "Xem tất cả" và thông báo.
    /// Không nhận focus (Selectable = false) nên chuột bấm vào không làm mất focus của ô tìm kiếm.
    /// </summary>
    internal sealed class DanhSachKetQuaControl : Control
    {
        public enum LoaiDong { Nhom, KetQua, XemThem, ThongBao }

        public sealed class Dong
        {
            public LoaiDong Loai;
            public NhomKetQuaTimKiemDTO Nhom;
            public KetQuaTimKiemDTO KetQua;
            public string Text;
            internal int Top;
            internal int Cao;
        }

        private const int CaoNhom = 30;
        private const int CaoKetQua = 54;
        private const int CaoXemThem = 30;
        private const int CaoThongBao = 44;

        private static readonly Color Ink = Color.FromArgb(15, 23, 42);
        private static readonly Color Muted = Color.FromArgb(107, 114, 128);
        private static readonly Color Slate = Color.FromArgb(100, 116, 139);
        private static readonly Color Indigo = Color.FromArgb(79, 70, 229);
        private static readonly Color NenChon = Color.FromArgb(238, 242, 255);
        private static readonly Color NenNhom = Color.FromArgb(248, 250, 252);

        private readonly Font fTieuDe = new Font("Segoe UI Semibold", 10F);
        private readonly Font fPhu = new Font("Segoe UI", 8.5F);
        private readonly Font fMa = new Font("Segoe UI Semibold", 8.5F);
        private readonly Font fNhom = new Font("Segoe UI Semibold", 8F);
        private readonly Font fIcon = new Font("Segoe UI Emoji", 9F);
        private readonly Font fLink = new Font("Segoe UI Semibold", 8.5F);
        private readonly Font fThongBao = new Font("Segoe UI", 9F);

        private List<Dong> dong = new List<Dong>();
        private int tongCao;
        private int cuon;     // vị trí cuộn (pixel)
        private int chon = -1;

        public event Action<Dong> BamDong;

        public DanhSachKetQuaControl()
        {
            SetStyle(ControlStyles.Selectable, false);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            BackColor = Color.White;
        }

        public int TongCao { get { return tongCao; } }

        public Dong DongDangChon
        {
            get { return chon >= 0 && chon < dong.Count ? dong[chon] : null; }
        }

        private static bool ChonDuoc(Dong d)
        {
            return d.Loai == LoaiDong.KetQua || d.Loai == LoaiDong.XemThem;
        }

        public void DatDong(List<Dong> ds)
        {
            dong = ds ?? new List<Dong>();
            int y = 0;
            foreach (Dong d in dong)
            {
                d.Top = y;
                switch (d.Loai)
                {
                    case LoaiDong.Nhom: d.Cao = CaoNhom; break;
                    case LoaiDong.KetQua: d.Cao = CaoKetQua; break;
                    case LoaiDong.XemThem: d.Cao = CaoXemThem; break;
                    default: d.Cao = CaoThongBao; break;
                }
                y += d.Cao;
            }
            tongCao = y;
            cuon = 0;

            chon = -1;
            for (int i = 0; i < dong.Count; i++)
            {
                if (ChonDuoc(dong[i])) { chon = i; break; }
            }
            Invalidate();
        }

        /// <summary>Chuyển dòng đang chọn sang dòng chọn được kế tiếp theo hướng buoc (±1, ±5).</summary>
        public bool DiChuyen(int buoc)
        {
            if (dong.Count == 0) return false;

            int huong = buoc > 0 ? 1 : -1;
            int con = Math.Abs(buoc);
            int i = chon;
            int cuoi = chon;

            while (con > 0)
            {
                int j = i + huong;
                while (j >= 0 && j < dong.Count && !ChonDuoc(dong[j])) j += huong;
                if (j < 0 || j >= dong.Count) break;
                i = j;
                cuoi = j;
                con--;
            }

            if (cuoi >= 0 && cuoi != chon)
            {
                chon = cuoi;
                DamBaoHienThi(chon);
                Invalidate();
            }
            return true;
        }

        private void DamBaoHienThi(int i)
        {
            Dong d = dong[i];
            if (d.Top - cuon < 0) cuon = d.Top;
            else if (d.Top + d.Cao - cuon > Height) cuon = d.Top + d.Cao - Height;

            // Dòng ngay trên là tiêu đề nhóm: kéo lên để người dùng thấy tên nhóm
            if (i > 0 && dong[i - 1].Loai == LoaiDong.Nhom && dong[i - 1].Top < cuon) cuon = dong[i - 1].Top;
            KepCuon();
        }

        private void KepCuon()
        {
            int max = Math.Max(0, tongCao - Height);
            if (cuon > max) cuon = max;
            if (cuon < 0) cuon = 0;
        }

        private int TimDong(int yClient)
        {
            int y = yClient + cuon;
            for (int i = 0; i < dong.Count; i++)
            {
                if (y >= dong[i].Top && y < dong[i].Top + dong[i].Cao) return i;
            }
            return -1;
        }

        // ════════════════════════════════════════════════════
        //  CHUỘT
        // ════════════════════════════════════════════════════
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int i = TimDong(e.Y);
            bool duoc = i >= 0 && ChonDuoc(dong[i]);
            Cursor = duoc ? Cursors.Hand : Cursors.Default;
            if (duoc && i != chon)
            {
                chon = i;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            int i = TimDong(e.Y);
            if (i < 0 || !ChonDuoc(dong[i])) return;

            Action<Dong> h = BamDong;
            if (h != null) h(dong[i]);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            cuon -= Math.Sign(e.Delta) * CaoKetQua;
            KepCuon();
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            KepCuon();
        }

        // ════════════════════════════════════════════════════
        //  VẼ
        // ════════════════════════════════════════════════════
        private const TextFormatFlags Co = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                           TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            for (int i = 0; i < dong.Count; i++)
            {
                Dong d = dong[i];
                int y = d.Top - cuon;
                if (y + d.Cao < 0) continue;
                if (y > Height) break;

                Rectangle rc = new Rectangle(0, y, Width, d.Cao);
                switch (d.Loai)
                {
                    case LoaiDong.Nhom: VeNhom(g, rc, d); break;
                    case LoaiDong.KetQua: VeKetQua(g, rc, d, i == chon); break;
                    case LoaiDong.XemThem: VeXemThem(g, rc, d, i == chon); break;
                    default: VeThongBao(g, rc, d); break;
                }
            }

            // Thanh cuộn mảnh khi nội dung dài hơn khung nhìn
            if (tongCao > Height && Height > 0)
            {
                int cao = Math.Max(24, Height * Height / tongCao);
                int top = (int)((long)cuon * (Height - cao) / Math.Max(1, tongCao - Height));
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush br = new SolidBrush(Color.FromArgb(203, 213, 225)))
                    g.FillRectangle(br, Width - 5, top + 2, 3, cao - 4);
            }
        }

        private void VeNhom(Graphics g, Rectangle rc, Dong d)
        {
            using (SolidBrush br = new SolidBrush(NenNhom)) g.FillRectangle(br, rc);

            string icon = d.Nhom != null ? d.Nhom.Icon : string.Empty;
            string ten = d.Text ?? string.Empty;
            if (icon.Length > 0 && ten.StartsWith(icon, StringComparison.Ordinal)) ten = ten.Substring(icon.Length).TrimStart();

            TextRenderer.DrawText(g, icon, fIcon, new Rectangle(14, rc.Y, 22, rc.Height), Slate,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, ten, fNhom, new Rectangle(38, rc.Y, rc.Width - 52, rc.Height), Slate, Co);
        }

        private void VeKetQua(Graphics g, Rectangle rc, Dong d, bool dangChon)
        {
            if (dangChon)
            {
                using (SolidBrush br = new SolidBrush(NenChon)) g.FillRectangle(br, rc);
                using (SolidBrush br = new SolidBrush(Indigo)) g.FillRectangle(br, rc.X, rc.Y, 3, rc.Height);
            }

            KetQuaTimKiemDTO kq = d.KetQua;
            int x = 14;

            if (!string.IsNullOrEmpty(kq.Ma))
            {
                Size sz = TextRenderer.MeasureText(g, kq.Ma, fMa, new Size(int.MaxValue, 20),
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int rong = Math.Min(sz.Width + 14, Math.Max(40, rc.Width / 2));
                Rectangle badge = new Rectangle(x, rc.Y + 9, rong, 20);

                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = RoundRect(badge, 6))
                using (SolidBrush br = new SolidBrush(dangChon ? Color.White : NenChon))
                    g.FillPath(br, gp);

                TextRenderer.DrawText(g, kq.Ma, fMa, badge, Indigo,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                x = badge.Right + 8;
            }

            TextRenderer.DrawText(g, kq.TieuDe ?? string.Empty, fTieuDe,
                new Rectangle(x, rc.Y + 8, rc.Width - x - 16, 20), Ink, Co);

            if (!string.IsNullOrEmpty(kq.MoTa))
                TextRenderer.DrawText(g, kq.MoTa, fPhu,
                    new Rectangle(14, rc.Y + 31, rc.Width - 30, 18), Muted, Co);
        }

        private void VeXemThem(Graphics g, Rectangle rc, Dong d, bool dangChon)
        {
            if (dangChon)
            {
                using (SolidBrush br = new SolidBrush(NenChon)) g.FillRectangle(br, rc);
                using (SolidBrush br = new SolidBrush(Indigo)) g.FillRectangle(br, rc.X, rc.Y, 3, rc.Height);
            }
            TextRenderer.DrawText(g, d.Text ?? string.Empty, fLink,
                new Rectangle(14, rc.Y, rc.Width - 30, rc.Height), Indigo, Co);
        }

        private void VeThongBao(Graphics g, Rectangle rc, Dong d)
        {
            TextRenderer.DrawText(g, d.Text ?? string.Empty, fThongBao,
                new Rectangle(14, rc.Y, rc.Width - 30, rc.Height), Muted, Co);
        }

        private static GraphicsPath RoundRect(Rectangle r, int bk)
        {
            int dk = bk * 2;
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(r.X, r.Y, dk, dk, 180, 90);
            gp.AddArc(r.Right - dk, r.Y, dk, dk, 270, 90);
            gp.AddArc(r.Right - dk, r.Bottom - dk, dk, dk, 0, 90);
            gp.AddArc(r.X, r.Bottom - dk, dk, dk, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                fTieuDe.Dispose(); fPhu.Dispose(); fMa.Dispose(); fNhom.Dispose();
                fIcon.Dispose(); fLink.Dispose(); fThongBao.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
