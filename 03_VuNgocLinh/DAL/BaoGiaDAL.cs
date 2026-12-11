using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.DAL
{
    /// <summary>
    /// Truy vấn / thao tác cho trang frmQuanLyBaoGia (Nhân viên kinh doanh, CSDL QuanLyBanHang_VNAI).
    /// Bảng dùng: BAOGIA, CHITIETBAOGIA, COHOI, KHACHHANG, NGUOILIENHE, SANPHAM, GOIGIA, NHANVIEN, THAMSO_HETHONG, NHATKY.
    /// Chỉ làm việc với báo giá do chính nhân viên lập (BAOGIA.MANV).
    /// Luồng trạng thái phía nhân viên:
    ///   NHAP → CHO_DUYET (gửi duyệt) → DA_DUYET (Quản lý duyệt, xem DuyetBaoGiaDAL) hoặc về NHAP kèm lý do (bị từ chối)
    ///   DA_DUYET → DA_GUI (gửi khách hàng, ghi THOIGIANGUI) → CHAP_NHAN / TU_CHOI (ghi nhận phản hồi của khách).
    ///   Khách đề nghị điều chỉnh: ghi nhận phản hồi, báo giá giữ DA_GUI; nhân viên lập báo giá mới trên cùng cơ hội.
    /// Mọi thao tác ghi đều ghi NHATKY trong cùng giao dịch với thay đổi dữ liệu.
    /// </summary>
    public static class BaoGiaDAL
    {
        public const string Nhap = "NHAP";
        public const string ChoDuyet = "CHO_DUYET";
        public const string DaDuyet = "DA_DUYET";
        public const string DaGui = "DA_GUI";
        public const string ChapNhan = "CHAP_NHAN";
        public const string TuChoi = "TU_CHOI";
        public const string HetHan = "HET_HAN";

        public const string PhanHoiChapNhan = "CHAP_NHAN";
        public const string PhanHoiTuChoi = "TU_CHOI";
        public const string PhanHoiDieuChinh = "DE_NGHI_DIEU_CHINH";

        private const string KhongTimThay = "Không tìm thấy báo giá (có thể đã bị thay đổi). Hãy làm mới danh sách.";
        private const string KhongPhaiCuaBan = "Bạn chỉ thao tác được trên báo giá do chính mình lập.";

        // ════════════════════════════════════════════════════════════
        //  ĐỌC
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Báo giá do nhân viên maNV lập (mới nhất trước).
        /// SO_DONG_VUOT = số dòng giảm giá vượt hạn mức gói giá (cùng quy tắc với VW_BAOGIA_VUOT_HAN_MUC_GIAM).
        /// </summary>
        public static DataTable LayDanhSach(int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT b.MABG, b.MACH, ch.TENCOHOI, ch.MAKH, kh.MAKHNOIBO, kh.TENDONVI, kh.EMAIL AS EMAIL_KH, " +
                "       kh.TRANGTHAI AS TT_KH, ch.TRANGTHAI AS TT_COHOI, " +
                "       b.SOBG, b.NGAYBAOGIA, b.NGAYHETHAN, b.TONGTIENTRUOCGIAM, b.TIENGIAM, b.TIENTHUE, b.TONGTHANHTOAN, " +
                "       b.TRANGTHAI, b.MANV_DUYET, nd.HOTEN AS TEN_NV_DUYET, b.NGAYDUYET, b.LYDODUYET, b.THOIGIANGUI, " +
                "       b.LOAIPHANHOI, b.PHANHOIKHACHHANG, b.THOIGIANPHANHOI, b.GHICHU, b.NGAYTAO, " +
                "       (SELECT COUNT(*) FROM CHITIETBAOGIA c WHERE c.MABG = b.MABG) AS SO_DONG, " +
                "       (SELECT COUNT(*) FROM CHITIETBAOGIA c " +
                "         JOIN GOIGIA g ON g.MAGOIGIA = c.MAGOIGIA AND g.MASP = c.MASP " +
                "         WHERE c.MABG = b.MABG AND c.TYLEGIAM > g.HANMUCGIAMGIA) AS SO_DONG_VUOT " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "LEFT JOIN NHANVIEN nd ON nd.MANV = b.MANV_DUYET " +
                "WHERE b.MANV = @nv " +
                "ORDER BY b.NGAYTAO DESC, b.MABG DESC",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Các dòng sản phẩm của mọi báo giá do nhân viên lập (một lần cho cả danh sách).</summary>
        public static DataTable LayChiTiet(int maNV)
        {
            return DataProvider.ExecuteQuery(
                ChiTietSelect + "WHERE b.MANV = @nv ORDER BY c.MABG, c.MACTBG",
                new SqlParameter("@nv", maNV));
        }

        /// <summary>Các dòng sản phẩm của một báo giá do nhân viên lập (dùng khi sửa nháp hoặc sao chép).</summary>
        public static DataTable LayChiTietMot(int maBG, int maNV)
        {
            return DataProvider.ExecuteQuery(
                ChiTietSelect + "WHERE c.MABG = @id AND b.MANV = @nv ORDER BY c.MACTBG",
                new SqlParameter("@id", maBG), new SqlParameter("@nv", maNV));
        }

        private const string ChiTietSelect =
            "SELECT c.MABG, c.MACTBG, c.MASP, sp.MASPNOIBO, sp.TENSP, sp.DONVITINH, c.MAGOIGIA, gg.TENGOI, " +
            "       c.MOTATAITHOIDIEM, c.SOLUONG, c.DONGIA, c.TYLEGIAM, c.THUESUAT, c.THANHTIEN, gg.HANMUCGIAMGIA " +
            "FROM CHITIETBAOGIA c " +
            "JOIN BAOGIA b ON b.MABG = c.MABG " +
            "JOIN SANPHAM sp ON sp.MASP = c.MASP " +
            "LEFT JOIN GOIGIA gg ON gg.MAGOIGIA = c.MAGOIGIA AND gg.MASP = c.MASP ";

        /// <summary>
        /// Cơ hội dùng để lập báo giá: do nhân viên phụ trách, đang mở, khách hàng còn hoạt động.
        /// keepMaCH: giữ thêm cơ hội của báo giá nháp đang sửa dù cơ hội đó không còn đủ điều kiện.
        /// </summary>
        public static DataTable LayCoHoiDeLap(int maNV, int? keepMaCH)
        {
            return DataProvider.ExecuteQuery(
                "SELECT c.MACH, c.TENCOHOI, c.MAKH, kh.TENDONVI, kh.MAKHNOIBO " +
                "FROM COHOI c JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "WHERE c.MANV_PHUTRACH = @nv " +
                "  AND ((c.TRANGTHAI = 'DANG_MO' AND kh.TRANGTHAI = 'HOAT_DONG') OR c.MACH = @keep) " +
                "ORDER BY kh.TENDONVI, c.TENCOHOI",
                new SqlParameter("@nv", maNV),
                new SqlParameter("@keep", keepMaCH.HasValue ? (object)keepMaCH.Value : DBNull.Value));
        }

        /// <summary>Sản phẩm đang bán (cho ô chọn sản phẩm khi lập báo giá).</summary>
        public static DataTable LaySanPhamDangBan()
        {
            return DataProvider.ExecuteQuery(
                "SELECT MASP, MASPNOIBO, TENSP, LOAISP, DONVITINH, DONGIAMACDINH, THUESUAT " +
                "FROM SANPHAM WHERE TRANGTHAI = 'DANG_BAN' ORDER BY TENSP");
        }

        /// <summary>Gói giá đang áp dụng của các sản phẩm đang bán.</summary>
        public static DataTable LayGoiGiaApDung()
        {
            return DataProvider.ExecuteQuery(
                "SELECT g.MAGOIGIA, g.MASP, g.TENGOI, g.SOHOCSINHTOIDA, g.SOGIAOVIENTOIDA, g.THOIHANTHANG, g.SOCREDIT, " +
                "       g.DONGIA, g.HANMUCGIAMGIA " +
                "FROM GOIGIA g JOIN SANPHAM sp ON sp.MASP = g.MASP " +
                "WHERE g.TRANGTHAI = 'AP_DUNG' AND sp.TRANGTHAI = 'DANG_BAN' " +
                "ORDER BY g.MASP, g.DONGIA, g.MAGOIGIA");
        }

        /// <summary>Thông tin khách hàng, người liên hệ chính, nhân viên lập / duyệt để in báo giá PDF.</summary>
        public static DataTable LayThongTinIn(int maBG, int maNV)
        {
            return DataProvider.ExecuteQuery(
                "SELECT kh.TENDONVI, kh.DIACHI, kh.MASOTHUE, kh.SDT AS SDT_KH, kh.EMAIL AS EMAIL_KH, " +
                "       (SELECT TOP 1 nl.HOTEN FROM NGUOILIENHE nl WHERE nl.MAKH = kh.MAKH " +
                "         ORDER BY nl.LALIENHECHINH DESC, nl.MANGUOILIENHE) AS NGUOI_LIEN_HE, " +
                "       (SELECT TOP 1 nl.CHUCVU FROM NGUOILIENHE nl WHERE nl.MAKH = kh.MAKH " +
                "         ORDER BY nl.LALIENHECHINH DESC, nl.MANGUOILIENHE) AS CHUC_VU_LIEN_HE, " +
                "       nv.HOTEN AS TEN_NV, nv.SDT AS SDT_NV, nv.EMAILCONGVIEC AS EMAIL_NV, nd.HOTEN AS TEN_NV_DUYET " +
                "FROM BAOGIA b " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "JOIN NHANVIEN nv ON nv.MANV = b.MANV " +
                "LEFT JOIN NHANVIEN nd ON nd.MANV = b.MANV_DUYET " +
                "WHERE b.MABG = @id AND b.MANV = @nv",
                new SqlParameter("@id", maBG), new SqlParameter("@nv", maNV));
        }

        /// <summary>Tham số hệ thống (tên công ty, mã số thuế, hotline...) để in báo giá.</summary>
        public static Dictionary<string, string> LayThamSo()
        {
            Dictionary<string, string> kq = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            DataTable dt = DataProvider.ExecuteQuery("SELECT TENTHAMSO, GIATRI FROM THAMSO_HETHONG");
            foreach (DataRow r in dt.Rows)
                kq[Convert.ToString(r["TENTHAMSO"])] = Convert.ToString(r["GIATRI"]);
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  GHI
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Lập báo giá mới (trạng thái NHAP). Trả về MABG vừa tạo; số báo giá dạng BG-yyyy-nnnn sinh trong giao dịch.
        /// Ném InvalidOperationException (thông báo hiển thị được) nếu cơ hội không còn hợp lệ hoặc dòng sản phẩm không hợp lệ.
        /// </summary>
        public static int Them(BaoGiaDTO bg, int? nguoiThucHien)
        {
            int maMoi = 0;
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                KiemTraCoHoi(conn, tran, bg.MaCH, bg.MaNV);

                string soBg = TaoSoBG(conn, tran, bg.NgayBaoGia.Year);

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO BAOGIA (MACH, MANV, SOBG, NGAYBAOGIA, NGAYHETHAN, TONGTIENTRUOCGIAM, TIENGIAM, TIENTHUE, " +
                    "                    TONGTHANHTOAN, TRANGTHAI, GHICHU) " +
                    "VALUES (@ch, @nv, @so, @nbg, @nhh, @tr, @gi, @th, @tt, 'NHAP', @gc); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@ch", bg.MaCH);
                    cmd.Parameters.AddWithValue("@nv", bg.MaNV);
                    cmd.Parameters.AddWithValue("@so", soBg);
                    ThemThamSoTien(cmd, bg);
                    maMoi = Convert.ToInt32(cmd.ExecuteScalar());
                }

                GhiDong(conn, tran, maMoi, bg.ChiTiet, null);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "THEM", "BAOGIA", maMoi, null,
                    "{\"SOBG\":\"" + soBg + "\",\"TRANGTHAI\":\"" + Nhap + "\"}",
                    Cat("Lập báo giá " + soBg + " (" + bg.ChiTiet.Count + " dòng)"));
            });
            return maMoi;
        }

        /// <summary>
        /// Sửa báo giá đang ở trạng thái NHAP do chính nhân viên lập (đổi ngày, ghi chú, thay toàn bộ các dòng).
        /// Cơ hội của báo giá không đổi được; muốn đổi cơ hội hãy lập báo giá mới.
        /// </summary>
        public static void Sua(BaoGiaDTO bg, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                TrangThaiBG k = Khoa(conn, tran, bg.MaBG);
                if (k.MaNV != bg.MaNV) throw new InvalidOperationException(KhongPhaiCuaBan);
                if (k.TrangThai != Nhap)
                    throw new InvalidOperationException(
                        "Chỉ sửa được báo giá ở trạng thái nháp (báo giá này đang ở trạng thái khác). Hãy làm mới danh sách.");

                // Dòng đã có trong báo giá được giữ nguyên dù sản phẩm / gói giá nay đã ngừng
                HashSet<string> daCo = new HashSet<string>();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT MASP, MAGOIGIA FROM CHITIETBAOGIA WHERE MABG = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", bg.MaBG);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                            daCo.Add(rd.GetInt32(0) + "|" + (rd.IsDBNull(1) ? "" : rd.GetInt32(1).ToString()));
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOGIA SET NGAYBAOGIA = @nbg, NGAYHETHAN = @nhh, TONGTIENTRUOCGIAM = @tr, TIENGIAM = @gi, " +
                    "       TIENTHUE = @th, TONGTHANHTOAN = @tt, GHICHU = @gc " +
                    "WHERE MABG = @id AND TRANGTHAI = 'NHAP'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", bg.MaBG);
                    ThemThamSoTien(cmd, bg);
                    if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException(KhongTimThay);
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM CHITIETBAOGIA WHERE MABG = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", bg.MaBG);
                    cmd.ExecuteNonQuery();
                }
                GhiDong(conn, tran, bg.MaBG, bg.ChiTiet, daCo);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "SUA", "BAOGIA", bg.MaBG, null,
                    "{\"SOBG\":\"" + k.SoBG + "\",\"TONGTHANHTOAN\":" +
                    bg.TongThanhToan.ToString(System.Globalization.CultureInfo.InvariantCulture) + "}",
                    Cat("Sửa báo giá nháp " + k.SoBG + " (" + bg.ChiTiet.Count + " dòng)"));
            });
        }

        /// <summary>
        /// Gửi duyệt: NHAP → CHO_DUYET. Xóa kết quả duyệt / từ chối của lần trước để Quản lý xem như một đề nghị mới.
        /// </summary>
        public static void GuiDuyet(int maBG, int maNV, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                TrangThaiBG k = Khoa(conn, tran, maBG);
                if (k.MaNV != maNV) throw new InvalidOperationException(KhongPhaiCuaBan);
                if (k.TrangThai != Nhap)
                    throw new InvalidOperationException("Chỉ gửi duyệt được báo giá ở trạng thái nháp. Hãy làm mới danh sách.");
                if (k.TtKH == "NGUNG_GIAO_DICH")
                    throw new InvalidOperationException("Khách hàng của báo giá này đã ngừng giao dịch nên không thể gửi duyệt.");
                if (k.NgayHetHan.Date < DateTime.Today)
                    throw new InvalidOperationException(
                        "Báo giá đã quá ngày hết hạn (" + k.NgayHetHan.ToString("dd/MM/yyyy") + "). " +
                        "Hãy sửa ngày hết hạn trước khi gửi duyệt.");

                int soDong;
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM CHITIETBAOGIA WHERE MABG = @id", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maBG);
                    soDong = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (soDong == 0)
                    throw new InvalidOperationException("Báo giá chưa có dòng sản phẩm nào nên chưa thể gửi duyệt.");

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOGIA SET TRANGTHAI = 'CHO_DUYET', MANV_DUYET = NULL, NGAYDUYET = NULL, LYDODUYET = NULL " +
                    "WHERE MABG = @id AND TRANGTHAI = 'NHAP'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maBG);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "GUI_DUYET", "BAOGIA", maBG,
                    "{\"TRANGTHAI\":\"" + Nhap + "\"}", "{\"TRANGTHAI\":\"" + ChoDuyet + "\"}",
                    Cat("Gửi duyệt báo giá " + k.SoBG));
            });
        }

        /// <summary>Gửi khách hàng: DA_DUYET → DA_GUI, ghi nhận thời điểm gửi.</summary>
        public static void GuiKhachHang(int maBG, int maNV, int? nguoiThucHien)
        {
            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                TrangThaiBG k = Khoa(conn, tran, maBG);
                if (k.MaNV != maNV) throw new InvalidOperationException(KhongPhaiCuaBan);
                if (k.TrangThai != DaDuyet)
                    throw new InvalidOperationException("Chỉ gửi khách hàng được báo giá đã duyệt. Hãy làm mới danh sách.");
                if (k.TtKH == "NGUNG_GIAO_DICH")
                    throw new InvalidOperationException("Khách hàng của báo giá này đã ngừng giao dịch nên không thể gửi.");
                if (k.NgayHetHan.Date < DateTime.Today)
                    throw new InvalidOperationException(
                        "Báo giá đã quá ngày hết hạn (" + k.NgayHetHan.ToString("dd/MM/yyyy") + ") nên không gửi được. " +
                        "Hãy lập báo giá mới trên cùng cơ hội.");

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOGIA SET TRANGTHAI = 'DA_GUI', THOIGIANGUI = SYSDATETIME() " +
                    "WHERE MABG = @id AND TRANGTHAI = 'DA_DUYET'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@id", maBG);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "GUI_KHACH", "BAOGIA", maBG,
                    "{\"TRANGTHAI\":\"" + DaDuyet + "\"}", "{\"TRANGTHAI\":\"" + DaGui + "\"}",
                    Cat("Gửi báo giá " + k.SoBG + " cho khách hàng"));
            });
        }

        /// <summary>
        /// Ghi nhận phản hồi chính thức của khách cho báo giá đã gửi (DA_GUI):
        /// chấp nhận → CHAP_NHAN; từ chối → TU_CHOI; đề nghị điều chỉnh → giữ DA_GUI (lập báo giá mới trên cùng cơ hội).
        /// </summary>
        public static void GhiPhanHoi(int maBG, int maNV, string loai, string noiDung, int? nguoiThucHien)
        {
            if (loai != PhanHoiChapNhan && loai != PhanHoiTuChoi && loai != PhanHoiDieuChinh)
                throw new InvalidOperationException("Loại phản hồi không hợp lệ.");

            DataProvider.ExecuteTransaction((conn, tran) =>
            {
                TrangThaiBG k = Khoa(conn, tran, maBG);
                if (k.MaNV != maNV) throw new InvalidOperationException(KhongPhaiCuaBan);
                if (k.TrangThai != DaGui)
                    throw new InvalidOperationException(
                        "Chỉ ghi nhận phản hồi cho báo giá đã gửi khách hàng. Hãy làm mới danh sách.");

                string ttMoi = loai == PhanHoiChapNhan ? ChapNhan : loai == PhanHoiTuChoi ? TuChoi : DaGui;

                int n;
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOGIA SET TRANGTHAI = @tt, LOAIPHANHOI = @lp, PHANHOIKHACHHANG = @nd, " +
                    "       THOIGIANPHANHOI = SYSDATETIME() " +
                    "WHERE MABG = @id AND TRANGTHAI = 'DA_GUI'", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@tt", ttMoi);
                    cmd.Parameters.AddWithValue("@lp", loai);
                    cmd.Parameters.AddWithValue("@nd", string.IsNullOrWhiteSpace(noiDung) ? (object)DBNull.Value : noiDung.Trim());
                    cmd.Parameters.AddWithValue("@id", maBG);
                    n = cmd.ExecuteNonQuery();
                }
                if (n == 0) throw new InvalidOperationException(KhongTimThay);

                QuanLyKhachHangDAL.GhiNhatKy(conn, tran, nguoiThucHien, "PHAN_HOI", "BAOGIA", maBG,
                    "{\"TRANGTHAI\":\"" + DaGui + "\"}",
                    "{\"TRANGTHAI\":\"" + ttMoi + "\",\"LOAIPHANHOI\":\"" + loai + "\"}",
                    Cat("Ghi nhận phản hồi (" + loai + ") của khách cho báo giá " + k.SoBG));
            });
        }

        // ════════════════════════════════════════════════════════════
        //  NỘI BỘ
        // ════════════════════════════════════════════════════════════
        private sealed class TrangThaiBG
        {
            public string SoBG;
            public string TrangThai;
            public int MaNV;
            public int MaCH;
            public DateTime NgayHetHan;
            public string TtKH;
            public string TtCH;
        }

        /// <summary>Đọc và khóa dòng báo giá (UPDLOCK) trong giao dịch; ném lỗi nếu không tồn tại.</summary>
        private static TrangThaiBG Khoa(SqlConnection conn, SqlTransaction tran, int maBG)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT b.SOBG, b.TRANGTHAI, b.MANV, b.MACH, b.NGAYHETHAN, kh.TRANGTHAI, ch.TRANGTHAI " +
                "FROM BAOGIA b WITH (UPDLOCK, ROWLOCK) " +
                "JOIN COHOI ch ON ch.MACH = b.MACH " +
                "JOIN KHACHHANG kh ON kh.MAKH = ch.MAKH " +
                "WHERE b.MABG = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maBG);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException(KhongTimThay);
                    TrangThaiBG k = new TrangThaiBG();
                    k.SoBG = rd.GetString(0);
                    k.TrangThai = rd.GetString(1);
                    k.MaNV = rd.GetInt32(2);
                    k.MaCH = rd.GetInt32(3);
                    k.NgayHetHan = rd.GetDateTime(4);
                    k.TtKH = rd.GetString(5);
                    k.TtCH = rd.GetString(6);
                    return k;
                }
            }
        }

        /// <summary>Cơ hội phải do nhân viên phụ trách, đang mở và khách hàng còn hoạt động.</summary>
        private static void KiemTraCoHoi(SqlConnection conn, SqlTransaction tran, int maCH, int maNV)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT c.MANV_PHUTRACH, c.TRANGTHAI, kh.TRANGTHAI " +
                "FROM COHOI c WITH (UPDLOCK, ROWLOCK) JOIN KHACHHANG kh ON kh.MAKH = c.MAKH " +
                "WHERE c.MACH = @ch", conn, tran))
            {
                cmd.Parameters.AddWithValue("@ch", maCH);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                        throw new InvalidOperationException("Không tìm thấy cơ hội kinh doanh đã chọn.");
                    if (rd.GetInt32(0) != maNV)
                        throw new InvalidOperationException("Bạn chỉ lập được báo giá cho cơ hội do mình phụ trách.");
                    if (rd.GetString(1) != "DANG_MO")
                        throw new InvalidOperationException("Cơ hội đã đóng nên không lập được báo giá mới.");
                    if (rd.GetString(2) == "NGUNG_GIAO_DICH")
                        throw new InvalidOperationException("Khách hàng của cơ hội đã ngừng giao dịch nên không lập được báo giá.");
                }
            }
        }

        /// <summary>Số báo giá kế tiếp trong năm: BG-yyyy-nnnn (khóa HOLDLOCK để hai người lập cùng lúc không trùng số).</summary>
        private static string TaoSoBG(SqlConnection conn, SqlTransaction tran, int nam)
        {
            string tienTo = "BG-" + nam + "-";
            int ke;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(SOBG, 9, 4) AS INT)), 0) + 1 " +
                "FROM BAOGIA WITH (UPDLOCK, HOLDLOCK) " +
                "WHERE SOBG LIKE @mau", conn, tran))
            {
                cmd.Parameters.AddWithValue("@mau", tienTo + "[0-9][0-9][0-9][0-9]");
                ke = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return tienTo + ke.ToString("0000");
        }

        private static void ThemThamSoTien(SqlCommand cmd, BaoGiaDTO bg)
        {
            cmd.Parameters.AddWithValue("@nbg", bg.NgayBaoGia.Date);
            cmd.Parameters.AddWithValue("@nhh", bg.NgayHetHan.Date);
            cmd.Parameters.AddWithValue("@tr", bg.TongTienTruocGiam);
            cmd.Parameters.AddWithValue("@gi", bg.TienGiam);
            cmd.Parameters.AddWithValue("@th", bg.TienThue);
            cmd.Parameters.AddWithValue("@tt", bg.TongThanhToan);
            cmd.Parameters.AddWithValue("@gc", string.IsNullOrWhiteSpace(bg.GhiChu) ? (object)DBNull.Value : bg.GhiChu.Trim());
        }

        /// <summary>
        /// Ghi các dòng sản phẩm. Kiểm tra sản phẩm đang bán, gói giá thuộc đúng sản phẩm và đang áp dụng
        /// (bỏ qua với cặp sản phẩm / gói đã có sẵn trong báo giá, tham số daCo), và dòng không có gói giá không được giảm giá
        /// (kiểm tra vượt hạn mức của Quản lý chỉ áp dụng cho dòng có gói giá).
        /// </summary>
        private static void GhiDong(SqlConnection conn, SqlTransaction tran, int maBG,
                                    List<ChiTietBaoGiaDTO> dong, HashSet<string> daCo)
        {
            if (dong == null || dong.Count == 0)
                throw new InvalidOperationException("Báo giá cần có ít nhất một dòng sản phẩm.");

            foreach (ChiTietBaoGiaDTO d in dong)
            {
                string khoa = d.MaSP + "|" + (d.MaGoiGia.HasValue ? d.MaGoiGia.Value.ToString() : "");
                string ten = string.IsNullOrEmpty(d.TenSP) ? ("sản phẩm #" + d.MaSP) : d.TenSP;
                bool moi = daCo == null || !daCo.Contains(khoa);

                if (moi)
                {
                    string ttSp = null, ttGoi = null;
                    int? spCuaGoi = null;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT sp.TRANGTHAI, g.TRANGTHAI, g.MASP " +
                        "FROM SANPHAM sp LEFT JOIN GOIGIA g ON g.MAGOIGIA = @goi " +
                        "WHERE sp.MASP = @sp", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@sp", d.MaSP);
                        cmd.Parameters.AddWithValue("@goi", d.MaGoiGia.HasValue ? (object)d.MaGoiGia.Value : DBNull.Value);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) throw new InvalidOperationException("Không tìm thấy " + ten + ".");
                            ttSp = rd.GetString(0);
                            if (!rd.IsDBNull(1)) ttGoi = rd.GetString(1);
                            if (!rd.IsDBNull(2)) spCuaGoi = rd.GetInt32(2);
                        }
                    }
                    if (ttSp != "DANG_BAN")
                        throw new InvalidOperationException("Sản phẩm \"" + ten + "\" đã ngừng bán nên không thêm được vào báo giá.");
                    if (d.MaGoiGia.HasValue)
                    {
                        if (spCuaGoi != d.MaSP)
                            throw new InvalidOperationException("Gói giá của dòng \"" + ten + "\" không thuộc sản phẩm này.");
                        if (ttGoi != "AP_DUNG")
                            throw new InvalidOperationException("Gói giá của dòng \"" + ten + "\" đã ngừng áp dụng.");
                    }
                }

                if (!d.MaGoiGia.HasValue && d.TyLeGiam > 0m)
                    throw new InvalidOperationException(
                        "Dòng \"" + ten + "\" không gắn gói giá nên không được giảm giá. Hãy chọn gói giá hoặc đặt giảm giá về 0.");

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO CHITIETBAOGIA (MABG, MASP, MAGOIGIA, MOTATAITHOIDIEM, SOLUONG, DONGIA, TYLEGIAM, THUESUAT, THANHTIEN) " +
                    "VALUES (@bg, @sp, @goi, @mt, @sl, @dg, @tg, @ts, @tt)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@bg", maBG);
                    cmd.Parameters.AddWithValue("@sp", d.MaSP);
                    cmd.Parameters.AddWithValue("@goi", d.MaGoiGia.HasValue ? (object)d.MaGoiGia.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@mt", string.IsNullOrWhiteSpace(d.MoTa) ? (object)DBNull.Value : d.MoTa.Trim());
                    cmd.Parameters.AddWithValue("@sl", d.SoLuong);
                    cmd.Parameters.AddWithValue("@dg", d.DonGia);
                    cmd.Parameters.AddWithValue("@tg", d.TyLeGiam);
                    cmd.Parameters.AddWithValue("@ts", d.ThueSuat);
                    cmd.Parameters.AddWithValue("@tt", d.ThanhTien);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string Cat(string s)
        {
            return s.Length <= 500 ? s : s.Substring(0, 499) + "…";
        }
    }
}
