using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmQuanLyBaoGia (chỉ Nhân viên kinh doanh): lập báo giá từ cơ hội, sửa nháp, gửi duyệt,
    /// xuất PDF, gửi khách hàng, ghi nhận phản hồi, xem và tìm (UC59–UC65).
    /// Phạm vi dữ liệu do tài khoản đăng nhập quyết định: chỉ báo giá do chính nhân viên lập (BAOGIA.MANV).
    /// Việc duyệt / từ chối do Quản lý kinh doanh làm ở frmDuyetBaoGia (DuyetBaoGiaBUS).
    /// Các thao tác ghi trả về chuỗi lỗi (null = thành công) để form hiển thị trực tiếp.
    /// </summary>
    public class BaoGiaBUS
    {
        public const string Nhap = BaoGiaDAL.Nhap;
        public const string ChoDuyet = BaoGiaDAL.ChoDuyet;
        public const string DaDuyet = BaoGiaDAL.DaDuyet;
        public const string DaGui = BaoGiaDAL.DaGui;
        public const string ChapNhan = BaoGiaDAL.ChapNhan;
        public const string TuChoi = BaoGiaDAL.TuChoi;
        public const string HetHan = BaoGiaDAL.HetHan;

        public const string PhanHoiChapNhan = BaoGiaDAL.PhanHoiChapNhan;
        public const string PhanHoiTuChoi = BaoGiaDAL.PhanHoiTuChoi;
        public const string PhanHoiDieuChinh = BaoGiaDAL.PhanHoiDieuChinh;

        /// <summary>Số ngày hiệu lực mặc định của báo giá mới (khớp dữ liệu mẫu: 30 ngày).</summary>
        public const int HieuLucMacDinhNgay = 30;

        private const int DoDaiGhiChuToiDa = 1000;
        private const int DoDaiMoTaToiDa = 500;
        private const int DoDaiPhanHoiToiDa = 1000;
        private const decimal SoLuongToiDa = 1000000m;
        private const string KhongCoQuyen = "Trang này chỉ dành cho Nhân viên kinh doanh.";
        private const string KhongCoHoSo = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";

        // ════════════════════════════════════════════════════════════
        //  PHÂN QUYỀN
        // ════════════════════════════════════════════════════════════
        public bool LaNhanVienKinhDoanh
        {
            get { return string.Equals((Session.KyHieuVaiTro ?? string.Empty).Trim(), "NVKD", StringComparison.OrdinalIgnoreCase); }
        }

        private int LayMaNV()
        {
            if (!LaNhanVienKinhDoanh) throw new InvalidOperationException(KhongCoQuyen);
            int maNV;
            if (!int.TryParse(Session.MaNhanVien, out maNV) || maNV <= 0) throw new InvalidOperationException(KhongCoHoSo);
            return maNV;
        }

        // ════════════════════════════════════════════════════════════
        //  TRẠNG THÁI: THAO TÁC NÀO ĐƯỢC PHÉP (form dùng để bật / tắt nút)
        // ════════════════════════════════════════════════════════════
        public static bool DuocSua(string trangThai) { return trangThai == Nhap; }
        public static bool DuocGuiDuyet(string trangThai) { return trangThai == Nhap; }
        public static bool DuocGuiKhach(string trangThai) { return trangThai == DaDuyet; }
        public static bool DuocGhiPhanHoi(string trangThai) { return trangThai == DaGui; }
        public static bool DuocXuatPdf(string trangThai) { return trangThai == DaDuyet || trangThai == DaGui || trangThai == ChapNhan; }

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════
        /// <summary>Báo giá do nhân viên đang đăng nhập lập. Ném ngoại lệ nếu không đủ quyền hoặc không truy vấn được CSDL.</summary>
        public DataTable LayDanhSach()
        {
            return BaoGiaDAL.LayDanhSach(LayMaNV());
        }

        /// <summary>Các dòng sản phẩm của mọi báo giá trong danh sách (lọc theo cột MABG ở form).</summary>
        public DataTable LayChiTiet()
        {
            return BaoGiaDAL.LayChiTiet(LayMaNV());
        }

        /// <summary>Cơ hội đang mở do nhân viên phụ trách (kèm cơ hội keepMaCH của báo giá đang sửa).</summary>
        public DataTable LayCoHoiDeLap(int? keepMaCH)
        {
            return BaoGiaDAL.LayCoHoiDeLap(LayMaNV(), keepMaCH);
        }

        public DataTable LaySanPham()
        {
            LayMaNV();
            return BaoGiaDAL.LaySanPhamDangBan();
        }

        public DataTable LayGoiGia()
        {
            LayMaNV();
            return BaoGiaDAL.LayGoiGiaApDung();
        }

        /// <summary>Dựng DTO từ dòng báo giá và các dòng chi tiết của danh sách (dùng khi sửa nháp hoặc sao chép).</summary>
        public static BaoGiaDTO TaoDTO(DataRow bg, IEnumerable<DataRow> dong)
        {
            BaoGiaDTO d = new BaoGiaDTO();
            d.MaBG = Convert.ToInt32(bg["MABG"]);
            d.MaCH = Convert.ToInt32(bg["MACH"]);
            d.SoBG = Convert.ToString(bg["SOBG"]);
            d.NgayBaoGia = Convert.ToDateTime(bg["NGAYBAOGIA"]).Date;
            d.NgayHetHan = Convert.ToDateTime(bg["NGAYHETHAN"]).Date;
            d.GhiChu = bg["GHICHU"] == DBNull.Value ? null : Convert.ToString(bg["GHICHU"]);

            foreach (DataRow r in dong)
            {
                ChiTietBaoGiaDTO c = new ChiTietBaoGiaDTO();
                c.MaSP = Convert.ToInt32(r["MASP"]);
                c.MaGoiGia = r["MAGOIGIA"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MAGOIGIA"]);
                c.MoTa = r["MOTATAITHOIDIEM"] == DBNull.Value ? null : Convert.ToString(r["MOTATAITHOIDIEM"]);
                c.SoLuong = Convert.ToDecimal(r["SOLUONG"]);
                c.DonGia = Convert.ToDecimal(r["DONGIA"]);
                c.TyLeGiam = Convert.ToDecimal(r["TYLEGIAM"]);
                c.ThueSuat = Convert.ToDecimal(r["THUESUAT"]);
                c.TenSP = Convert.ToString(r["TENSP"]);
                c.TenGoi = r["TENGOI"] == DBNull.Value ? null : Convert.ToString(r["TENGOI"]);
                c.DonViTinh = r["DONVITINH"] == DBNull.Value ? null : Convert.ToString(r["DONVITINH"]);
                c.HanMucGiam = r["HANMUCGIAMGIA"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["HANMUCGIAMGIA"]);
                d.ChiTiet.Add(c);
            }
            return d;
        }

        // ════════════════════════════════════════════════════════════
        //  LẬP / SỬA
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Kiểm tra dữ liệu nhập của một báo giá; trả về lỗi đầu tiên hoặc null. DAL kiểm tra lại với dữ liệu mới nhất khi lưu.
        /// </summary>
        public static string KiemTra(BaoGiaDTO bg)
        {
            if (bg == null) return "Không có dữ liệu báo giá.";
            if (bg.MaCH <= 0) return "Hãy chọn cơ hội kinh doanh của báo giá.";
            if (bg.NgayHetHan.Date < bg.NgayBaoGia.Date) return "Ngày hết hạn không được trước ngày lập báo giá.";
            if (bg.GhiChu != null && bg.GhiChu.Trim().Length > DoDaiGhiChuToiDa)
                return "Ghi chú tối đa " + DoDaiGhiChuToiDa + " ký tự.";
            if (bg.ChiTiet.Count == 0) return "Báo giá cần có ít nhất một dòng sản phẩm.";

            int stt = 0;
            foreach (ChiTietBaoGiaDTO d in bg.ChiTiet)
            {
                stt++;
                string dong = "Dòng " + stt + ": ";
                if (d.SoLuong <= 0m) return dong + "số lượng phải lớn hơn 0.";
                if (d.SoLuong > SoLuongToiDa) return dong + "số lượng quá lớn.";
                if (d.DonGia < 0m) return dong + "đơn giá không được âm.";
                if (d.TyLeGiam < 0m || d.TyLeGiam > 100m) return dong + "tỷ lệ giảm phải từ 0 đến 100%.";
                if (d.ThueSuat < 0m || d.ThueSuat > 100m) return dong + "thuế suất phải từ 0 đến 100%.";
                if (!d.MaGoiGia.HasValue && d.TyLeGiam > 0m)
                    return dong + "sản phẩm không gắn gói giá nên không được giảm giá.";
                if (d.MoTa != null && d.MoTa.Trim().Length > DoDaiMoTaToiDa)
                    return dong + "mô tả tối đa " + DoDaiMoTaToiDa + " ký tự.";
            }
            return null;
        }

        /// <summary>Lập báo giá mới (NHAP). guiDuyetLuon = true: gửi duyệt ngay sau khi lưu. maBG trả về MABG đã lưu (0 nếu chưa lưu).</summary>
        public string Them(BaoGiaDTO bg, bool guiDuyetLuon, out int maBG)
        {
            maBG = 0;
            try
            {
                bg.MaNV = LayMaNV();
                string loi = KiemTra(bg);
                if (loi != null) return loi;

                maBG = BaoGiaDAL.Them(bg, QuanLyKhachHangBUS.LayNguoiThucHien());
                if (!guiDuyetLuon) return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không lưu được báo giá: " + Ngan(ex); }

            string loiGui = GuiDuyet(maBG);
            return loiGui == null ? null : "Đã lưu báo giá nháp nhưng chưa gửi duyệt được: " + loiGui;
        }

        /// <summary>Sửa báo giá nháp. guiDuyetLuon = true: gửi duyệt ngay sau khi lưu.</summary>
        public string Sua(BaoGiaDTO bg, bool guiDuyetLuon)
        {
            try
            {
                bg.MaNV = LayMaNV();
                string loi = KiemTra(bg);
                if (loi != null) return loi;

                BaoGiaDAL.Sua(bg, QuanLyKhachHangBUS.LayNguoiThucHien());
                if (!guiDuyetLuon) return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không lưu được báo giá: " + Ngan(ex); }

            string loiGui = GuiDuyet(bg.MaBG);
            return loiGui == null ? null : "Đã lưu thay đổi nhưng chưa gửi duyệt được: " + loiGui;
        }

        // ════════════════════════════════════════════════════════════
        //  GỬI DUYỆT / GỬI KHÁCH / PHẢN HỒI
        // ════════════════════════════════════════════════════════════
        public string GuiDuyet(int maBG)
        {
            try
            {
                BaoGiaDAL.GuiDuyet(maBG, LayMaNV(), QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không gửi duyệt được: " + Ngan(ex); }
        }

        public string GuiKhachHang(int maBG)
        {
            try
            {
                BaoGiaDAL.GuiKhachHang(maBG, LayMaNV(), QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không ghi nhận được việc gửi báo giá: " + Ngan(ex); }
        }

        /// <summary>loai: PhanHoiChapNhan | PhanHoiTuChoi | PhanHoiDieuChinh. Nội dung phản hồi là bắt buộc.</summary>
        public string GhiPhanHoi(int maBG, string loai, string noiDung)
        {
            try
            {
                noiDung = (noiDung ?? string.Empty).Trim();
                if (noiDung.Length == 0)
                    return "Hãy ghi nội dung phản hồi của nhà trường (ví dụ số công văn, ngày nhận, điều khoản cần điều chỉnh).";
                if (noiDung.Length > DoDaiPhanHoiToiDa)
                    return "Nội dung phản hồi tối đa " + DoDaiPhanHoiToiDa + " ký tự.";

                BaoGiaDAL.GhiPhanHoi(maBG, LayMaNV(), loai, noiDung, QuanLyKhachHangBUS.LayNguoiThucHien());
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (Exception ex) { return "Không ghi nhận được phản hồi: " + Ngan(ex); }
        }

        // ════════════════════════════════════════════════════════════
        //  XUẤT PDF
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Xuất báo giá đã duyệt ra tệp PDF (UC63). bg = dòng của danh sách, dong = các dòng sản phẩm tương ứng.
        /// Trả về chuỗi lỗi (null = thành công).
        /// </summary>
        public string XuatPdf(DataRow bg, IEnumerable<DataRow> dong, string duongDan)
        {
            try
            {
                int maNV = LayMaNV();
                string tt = Convert.ToString(bg["TRANGTHAI"]);
                if (!DuocXuatPdf(tt)) return "Chỉ xuất PDF được báo giá đã duyệt.";

                int maBG = Convert.ToInt32(bg["MABG"]);
                DataTable ttin = BaoGiaDAL.LayThongTinIn(maBG, maNV);
                if (ttin.Rows.Count == 0) return "Không tìm thấy báo giá (có thể đã bị thay đổi). Hãy làm mới danh sách.";

                BaoGiaPdf.Xuat(bg, new List<DataRow>(dong), ttin.Rows[0], BaoGiaDAL.LayThamSo(), duongDan);
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
            catch (SqlException ex) { return QuanLyKhachHangBUS.DichLoiSql(ex); }
            catch (System.IO.IOException ex) { return "Không ghi được tệp PDF (tệp đang mở hoặc không có quyền ghi): " + Ngan(ex); }
            catch (Exception ex) { return "Không xuất được PDF: " + Ngan(ex); }
        }

        private static string Ngan(Exception ex)
        {
            if (ex == null) return "Không rõ nguyên nhân.";
            Exception goc = ex.InnerException ?? ex;
            string m = goc.Message ?? string.Empty;
            int nl = m.IndexOfAny(new[] { '\r', '\n' });
            if (nl >= 0) m = m.Substring(0, nl);
            return m.Length <= 160 ? m : m.Substring(0, 159) + "…";
        }
    }
}
