using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using _02_VuNgocLinh.DAL;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Nghiệp vụ trang frmBaoCaoThongKe: kiểm tra quyền và điều kiện lọc, gọi DAL, tính các thẻ chỉ số và dữ liệu biểu đồ.
    /// Quản lý kinh doanh xem được cả 6 báo cáo; kế toán chỉ xem báo cáo hợp đồng và công nợ (FR55).
    /// </summary>
    public class BaoCaoThongKeBUS
    {
        private const int SoThangToiDa = 120;
        private const int SoKyToiDaNgay = 62;
        private const int SoKyToiDaTuan = 53;
        private const int SoKyToiDaQuy = 40;
        private const int SoKyToiDaNam = 20;
        private const int SoMucBieuDo = 10;

        public bool LaQuanLyKinhDoanh
        {
            get { return string.Equals(Session.KyHieuVaiTro, "QLKD", StringComparison.OrdinalIgnoreCase); }
        }

        public bool LaKeToan
        {
            get { return string.Equals(Session.KyHieuVaiTro, "KETOAN", StringComparison.OrdinalIgnoreCase); }
        }

        public bool CoQuyenXem(LoaiBaoCao loai)
        {
            if (LaQuanLyKinhDoanh) return true;
            return LaKeToan && loai == LoaiBaoCao.HopDongCongNo;
        }

        public DanhMucBaoCao LayDanhMuc()
        {
            return new DanhMucBaoCao
            {
                NhanVien = BaoCaoThongKeDAL.LayNhanVien(),
                KhachHang = BaoCaoThongKeDAL.LayKhachHang(),
                NhomGiaiPhap = BaoCaoThongKeDAL.LayNhomGiaiPhap()
            };
        }

        /// <summary>
        /// Kiểm tra quyền xem và điều kiện lọc. Ném ArgumentException (thông báo tiếng Việt) nếu không hợp lệ.
        /// Giao diện gọi hàm này ở luồng giao diện trước khi lập báo cáo ở luồng nền, nên lỗi nhập liệu được bắt ngay tại form.
        /// </summary>
        public void KiemTraBoLoc(LoaiBaoCao loai, BoLocBaoCao f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            if (!CoQuyenXem(loai)) throw new ArgumentException("Vai trò hiện tại không được xem báo cáo này.");

            f.TuNgay = f.TuNgay.Date;
            f.DenNgay = f.DenNgay.Date;
            if (f.TuNgay > f.DenNgay) throw new ArgumentException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
            if (loai == LoaiBaoCao.DoanhThu)
                KiemTraSoKy(f);
        }

        /// <summary>Lập báo cáo. Ném ArgumentException (thông báo tiếng Việt) nếu điều kiện lọc không hợp lệ hoặc không đủ quyền.</summary>
        public KetQuaBaoCao TaoBaoCao(LoaiBaoCao loai, BoLocBaoCao f)
        {
            KiemTraBoLoc(loai, f);

            KetQuaBaoCao kq;
            switch (loai)
            {
                case LoaiBaoCao.DoanhThu: kq = BaoCaoDoanhThu(f); break;
                case LoaiBaoCao.NhanVienKinhDoanh: kq = BaoCaoNhanVien(f); break;
                case LoaiBaoCao.KhachHang: kq = BaoCaoKhachHang(f); break;
                case LoaiBaoCao.NhomGiaiPhapSanPham: kq = BaoCaoNhomSanPham(f); break;
                case LoaiBaoCao.HopDongCongNo: kq = BaoCaoHopDongCongNo(f); break;
                default: kq = BaoCaoCoHoi(f); break;
            }

            kq.Loai = loai;
            kq.ThoiDiemLap = DateTime.Now;
            kq.DieuKienLoc = MoTaLoc(loai, f);
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  1. DOANH THU
        // ════════════════════════════════════════════════════════════
        private static KetQuaBaoCao BaoCaoDoanhThu(BoLocBaoCao f)
        {
            string kyHan = ChonKyHan(f);
            string tenKy = TenKy(kyHan);
            DataTable dt = BaoCaoThongKeDAL.DoanhThu(f, kyHan);
            dt.Columns.Add("KY", typeof(string));
            foreach (DataRow r in dt.Rows)
                r["KY"] = NhanKy(kyHan, Convert.ToDateTime(r["KY_TU"]), Convert.ToDateTime(r["KY_DEN"]));

            KetQuaBaoCao kq = new KetQuaBaoCao
            {
                TieuDe = "Báo cáo doanh thu theo " + tenKy,
                CachTinh = "Giá trị giao dịch (báo giá đã gửi, đơn hàng không hủy, hợp đồng đã ký) tính theo ngày lập / ngày ký; " +
                           "thực thu là tiền thanh toán đã xác nhận theo ngày thanh toán. Hai nhóm chỉ tiêu này không đồng nhất. " +
                           "Khi lọc theo nhân viên, chứng từ được gán cho nhân viên phụ trách khách hàng. " +
                           "Kỳ báo cáo do người dùng chọn ở ô Xem theo (ngày, tuần, tháng, quý hoặc năm). Kỳ đầu và kỳ cuối chỉ tính trong khoảng đã chọn.",
                Bang = dt,
                TieuDeBieuDo = "Thực thu theo " + tenKy
            };

            kq.Cot.Add(new CotBaoCao("KY", "Kỳ", KieuCot.Chu, 20));
            kq.Cot.Add(new CotBaoCao("GT_BAOGIA", "Báo giá đã gửi", KieuCot.Tien, 22));
            kq.Cot.Add(new CotBaoCao("GT_DONHANG", "Đơn hàng", KieuCot.Tien, 22));
            kq.Cot.Add(new CotBaoCao("GT_HOPDONG", "Hợp đồng đã ký", KieuCot.Tien, 22));
            kq.Cot.Add(new CotBaoCao("THUC_THU", "Thực thu", KieuCot.Tien, 22));

            decimal bg = Tong(dt, "GT_BAOGIA"), dh = Tong(dt, "GT_DONHANG"), hd = Tong(dt, "GT_HOPDONG"), tt = Tong(dt, "THUC_THU");
            kq.The.Add(new TheChiSo { Nhan = "Báo giá đã gửi", GiaTri = RutGon(bg), GhiChu = "giá trị giao dịch" });
            kq.The.Add(new TheChiSo { Nhan = "Đơn hàng", GiaTri = RutGon(dh), GhiChu = "giá trị giao dịch, không tính đơn hủy" });
            kq.The.Add(new TheChiSo { Nhan = "Hợp đồng đã ký", GiaTri = RutGon(hd), GhiChu = "giá trị giao dịch" });
            kq.The.Add(new TheChiSo { Nhan = "Thực thu", GiaTri = RutGon(tt), GhiChu = "tiền đã xác nhận trong kỳ", MucDo = 1 });

            foreach (DataRow r in dt.Rows)
                kq.BieuDo.Add(new MucBieuDo
                {
                    Nhan = Convert.ToString(r["KY"]),
                    GiaTri = Convert.ToDecimal(r["THUC_THU"]),
                    LaTien = true
                });
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  2. NHÂN VIÊN KINH DOANH
        // ════════════════════════════════════════════════════════════
        private static KetQuaBaoCao BaoCaoNhanVien(BoLocBaoCao f)
        {
            DataTable dt = BaoCaoThongKeDAL.NhanVienKinhDoanh(f);
            KetQuaBaoCao kq = new KetQuaBaoCao
            {
                TieuDe = "Báo cáo theo nhân viên kinh doanh",
                CachTinh = "Khách hàng phụ trách và cơ hội đang mở là số hiện tại; hoạt động chăm sóc (không tính hoạt động hủy) và báo giá " +
                           "đã lập tính theo khoảng thời gian lọc. Đơn hàng thành công là đơn ở trạng thái đã xác nhận, đang triển khai hoặc hoàn thành.",
                Bang = dt,
                TieuDeBieuDo = "Giá trị đơn hàng thành công theo nhân viên"
            };

            kq.Cot.Add(new CotBaoCao("HOTEN", "Nhân viên", KieuCot.Chu, 20));
            kq.Cot.Add(new CotBaoCao("SO_KH", "Khách hàng phụ trách", KieuCot.So, 12));
            kq.Cot.Add(new CotBaoCao("SO_HOATDONG", "Hoạt động chăm sóc", KieuCot.So, 12));
            kq.Cot.Add(new CotBaoCao("SO_CH_MO", "Cơ hội đang mở", KieuCot.So, 11));
            kq.Cot.Add(new CotBaoCao("SO_BAOGIA", "Báo giá đã lập", KieuCot.So, 11));
            kq.Cot.Add(new CotBaoCao("SO_DON", "Đơn thành công", KieuCot.So, 11));
            kq.Cot.Add(new CotBaoCao("GT_DON", "Giá trị đơn hàng", KieuCot.Tien, 18));

            kq.The.Add(new TheChiSo { Nhan = "Nhân viên kinh doanh", GiaTri = dt.Rows.Count.ToString("N0"), GhiChu = "đang làm việc" });
            kq.The.Add(new TheChiSo { Nhan = "Khách hàng phụ trách", GiaTri = Tong(dt, "SO_KH").ToString("N0"), GhiChu = "đang hoạt động" });
            kq.The.Add(new TheChiSo { Nhan = "Báo giá đã lập", GiaTri = Tong(dt, "SO_BAOGIA").ToString("N0"), GhiChu = "trong khoảng thời gian lọc" });
            kq.The.Add(new TheChiSo
            {
                Nhan = "Giá trị đơn hàng",
                GiaTri = RutGon(Tong(dt, "GT_DON")),
                GhiChu = Tong(dt, "SO_DON").ToString("N0") + " đơn thành công",
                MucDo = 1
            });

            kq.BieuDo = Top(dt, "HOTEN", "GT_DON", true);
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  3. KHÁCH HÀNG
        // ════════════════════════════════════════════════════════════
        private static KetQuaBaoCao BaoCaoKhachHang(BoLocBaoCao f)
        {
            DataTable dt = BaoCaoThongKeDAL.KhachHang(f);
            KetQuaBaoCao kq = new KetQuaBaoCao
            {
                TieuDe = "Báo cáo theo khách hàng",
                CachTinh = "Chỉ liệt kê khách hàng có hoạt động, báo giá, đơn hàng, hợp đồng hoặc thanh toán trong khoảng thời gian lọc. " +
                           "Đơn hàng không tính đơn hủy; hợp đồng tính theo ngày ký; đã thu là thanh toán đã xác nhận trong kỳ.",
                Bang = dt,
                TieuDeBieuDo = "Giá trị đơn hàng theo khách hàng"
            };

            kq.Cot.Add(new CotBaoCao("TENDONVI", "Khách hàng", KieuCot.Chu, 22));
            kq.Cot.Add(new CotBaoCao("PHU_TRACH", "Phụ trách", KieuCot.Chu, 14));
            kq.Cot.Add(new CotBaoCao("SO_HOATDONG", "Hoạt động", KieuCot.So, 8));
            kq.Cot.Add(new CotBaoCao("SO_BAOGIA", "Báo giá", KieuCot.So, 8));
            kq.Cot.Add(new CotBaoCao("SO_DON", "Đơn hàng", KieuCot.So, 8));
            kq.Cot.Add(new CotBaoCao("GT_DON", "Giá trị đơn", KieuCot.Tien, 15));
            kq.Cot.Add(new CotBaoCao("SO_HD", "Hợp đồng", KieuCot.So, 8));
            kq.Cot.Add(new CotBaoCao("GT_HD", "Giá trị hợp đồng", KieuCot.Tien, 15));
            kq.Cot.Add(new CotBaoCao("DA_THU", "Đã thu", KieuCot.Tien, 15));

            kq.The.Add(new TheChiSo { Nhan = "Khách hàng có phát sinh", GiaTri = dt.Rows.Count.ToString("N0"), GhiChu = "trong khoảng thời gian lọc" });
            kq.The.Add(new TheChiSo { Nhan = "Giá trị đơn hàng", GiaTri = RutGon(Tong(dt, "GT_DON")), GhiChu = Tong(dt, "SO_DON").ToString("N0") + " đơn" });
            kq.The.Add(new TheChiSo { Nhan = "Giá trị hợp đồng", GiaTri = RutGon(Tong(dt, "GT_HD")), GhiChu = Tong(dt, "SO_HD").ToString("N0") + " hợp đồng" });
            kq.The.Add(new TheChiSo { Nhan = "Đã thu", GiaTri = RutGon(Tong(dt, "DA_THU")), GhiChu = "tiền đã xác nhận", MucDo = 1 });

            kq.BieuDo = Top(dt, "TENDONVI", "GT_DON", true);
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  4. NHÓM GIẢI PHÁP / SẢN PHẨM
        // ════════════════════════════════════════════════════════════
        private static KetQuaBaoCao BaoCaoNhomSanPham(BoLocBaoCao f)
        {
            DataTable dt = BaoCaoThongKeDAL.NhomGiaiPhapSanPham(f);
            decimal tongDon = Tong(dt, "GT_DH");
            bool theoDon = tongDon > 0;

            KetQuaBaoCao kq = new KetQuaBaoCao
            {
                TieuDe = "Báo cáo theo nhóm giải pháp và sản phẩm",
                CachTinh = "Số lượng và giá trị lấy từ các dòng chi tiết báo giá (báo giá đã gửi) và chi tiết đơn hàng (không tính đơn hủy) " +
                           "trong khoảng thời gian lọc. Sản phẩm được báo giá nhiều là sản phẩm có mức quan tâm cao.",
                Bang = dt,
                TieuDeBieuDo = theoDon ? "Giá trị đơn hàng theo nhóm giải pháp" : "Giá trị báo giá theo nhóm giải pháp"
            };

            kq.Cot.Add(new CotBaoCao("NHOM", "Nhóm giải pháp", KieuCot.Chu, 18));
            kq.Cot.Add(new CotBaoCao("TENSP", "Sản phẩm", KieuCot.Chu, 26));
            kq.Cot.Add(new CotBaoCao("SL_BG", "SL báo giá", KieuCot.So, 9));
            kq.Cot.Add(new CotBaoCao("GT_BG", "Giá trị báo giá", KieuCot.Tien, 16));
            kq.Cot.Add(new CotBaoCao("SL_DH", "SL đơn hàng", KieuCot.So, 9));
            kq.Cot.Add(new CotBaoCao("GT_DH", "Giá trị đơn hàng", KieuCot.Tien, 16));

            int soNhom = dt.AsEnumerable().Select(r => Convert.ToString(r["NHOM"])).Distinct().Count();
            kq.The.Add(new TheChiSo { Nhan = "Nhóm giải pháp có giao dịch", GiaTri = soNhom.ToString("N0"), GhiChu = "được báo giá hoặc bán" });
            kq.The.Add(new TheChiSo { Nhan = "Sản phẩm có giao dịch", GiaTri = dt.Rows.Count.ToString("N0"), GhiChu = "được báo giá hoặc bán" });
            kq.The.Add(new TheChiSo { Nhan = "Giá trị báo giá", GiaTri = RutGon(Tong(dt, "GT_BG")), GhiChu = "theo dòng chi tiết" });
            kq.The.Add(new TheChiSo { Nhan = "Giá trị đơn hàng", GiaTri = RutGon(tongDon), GhiChu = "theo dòng chi tiết", MucDo = 1 });

            string cotGiaTri = theoDon ? "GT_DH" : "GT_BG";
            kq.BieuDo = dt.AsEnumerable()
                .GroupBy(r => Convert.ToString(r["NHOM"]))
                .Select(g => new MucBieuDo
                {
                    Nhan = g.Key,
                    GiaTri = g.Sum(r => r.IsNull(cotGiaTri) ? 0m : Convert.ToDecimal(r[cotGiaTri])),
                    LaTien = true
                })
                .Where(m => m.GiaTri > 0)
                .OrderByDescending(m => m.GiaTri)
                .Take(SoMucBieuDo)
                .ToList();
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  5. HỢP ĐỒNG VÀ CÔNG NỢ
        // ════════════════════════════════════════════════════════════
        private static KetQuaBaoCao BaoCaoHopDongCongNo(BoLocBaoCao f)
        {
            DataTable dt = BaoCaoThongKeDAL.HopDongCongNo(f);
            KetQuaBaoCao kq = new KetQuaBaoCao
            {
                TieuDe = "Báo cáo hợp đồng và công nợ",
                CachTinh = "Gồm hợp đồng đã ký trong khoảng thời gian lọc (theo ngày ký). Còn phải thu = giá trị hợp đồng - đã thu (thanh toán " +
                           "đã xác nhận) - điều chỉnh giảm; số liệu thu và công nợ chốt tại thời điểm lập báo cáo, không giới hạn theo khoảng lọc. " +
                           "Sắp hết hạn: hợp đồng đang thực hiện còn trong số ngày cảnh báo của tham số hệ thống.",
                Bang = dt,
                TieuDeBieuDo = "Còn phải thu theo khách hàng"
            };

            kq.Cot.Add(new CotBaoCao("SOHOPDONG", "Số hợp đồng", KieuCot.Chu, 15));
            kq.Cot.Add(new CotBaoCao("TENDONVI", "Khách hàng", KieuCot.Chu, 20));
            kq.Cot.Add(new CotBaoCao("NGAYKY", "Ngày ký", KieuCot.Ngay, 10));
            kq.Cot.Add(new CotBaoCao("NGAYHETHAN", "Hết hạn", KieuCot.Ngay, 10));
            kq.Cot.Add(new CotBaoCao("TRANG_THAI", "Trạng thái", KieuCot.Chu, 12));
            kq.Cot.Add(new CotBaoCao("GIATRI", "Giá trị", KieuCot.Tien, 14));
            kq.Cot.Add(new CotBaoCao("DA_THU", "Đã thu", KieuCot.Tien, 14));
            kq.Cot.Add(new CotBaoCao("DIEU_CHINH", "Điều chỉnh", KieuCot.Tien, 11));
            kq.Cot.Add(new CotBaoCao("CON_PHAI_THU", "Còn phải thu", KieuCot.Tien, 14));
            kq.Cot.Add(new CotBaoCao("SO_NGAY_CON_LAI", "Còn (ngày)", KieuCot.So, 8));

            decimal giaTri = Tong(dt, "GIATRI"), daThu = Tong(dt, "DA_THU"), conPhaiThu = Tong(dt, "CON_PHAI_THU");
            int dangTH = dt.AsEnumerable().Count(r => Convert.ToString(r["TRANG_THAI"]) == "Đang thực hiện");
            int sapHet = dt.AsEnumerable().Count(r => Convert.ToInt32(r["SAP_HET_HAN"]) == 1);

            kq.The.Add(new TheChiSo { Nhan = "Hợp đồng đã ký", GiaTri = dt.Rows.Count.ToString("N0"), GhiChu = dangTH + " đang thực hiện" });
            kq.The.Add(new TheChiSo { Nhan = "Giá trị hợp đồng", GiaTri = RutGon(giaTri), GhiChu = "tổng giá trị" });
            kq.The.Add(new TheChiSo
            {
                Nhan = "Đã thu",
                GiaTri = RutGon(daThu),
                GhiChu = giaTri > 0 ? (daThu / giaTri * 100m).ToString("0.#", CultureInfo.InvariantCulture) + "% giá trị hợp đồng" : "chưa có hợp đồng",
                MucDo = 1
            });
            kq.The.Add(new TheChiSo
            {
                Nhan = "Còn phải thu",
                GiaTri = RutGon(conPhaiThu),
                GhiChu = sapHet > 0 ? sapHet + " hợp đồng sắp hết hạn" : "không có hợp đồng sắp hết hạn",
                MucDo = (conPhaiThu > 0 || sapHet > 0) ? 2 : 0
            });

            kq.BieuDo = dt.AsEnumerable()
                .GroupBy(r => Convert.ToString(r["TENDONVI"]))
                .Select(g => new MucBieuDo
                {
                    Nhan = g.Key,
                    GiaTri = g.Sum(r => r.IsNull("CON_PHAI_THU") ? 0m : Convert.ToDecimal(r["CON_PHAI_THU"])),
                    LaTien = true
                })
                .Where(m => m.GiaTri > 0)
                .OrderByDescending(m => m.GiaTri)
                .Take(SoMucBieuDo)
                .ToList();
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  6. CƠ HỘI KINH DOANH
        // ════════════════════════════════════════════════════════════
        private static KetQuaBaoCao BaoCaoCoHoi(BoLocBaoCao f)
        {
            DataTable dt = BaoCaoThongKeDAL.CoHoiKinhDoanh(f);
            string tenNhom = f.GopNhom == GopNhomCoHoi.NguonCoHoi ? "Nguồn khách hàng"
                           : f.GopNhom == GopNhomCoHoi.NhanVienPhuTrach ? "Nhân viên phụ trách" : "Giai đoạn";

            KetQuaBaoCao kq = new KetQuaBaoCao
            {
                TieuDe = "Báo cáo cơ hội kinh doanh theo " + tenNhom.ToLowerInvariant(),
                CachTinh = "Gồm cơ hội tạo trong khoảng thời gian lọc (theo ngày tạo), tính theo trạng thái hiện tại. " +
                           "Giá trị là giá trị dự kiến của cơ hội. Tỷ lệ thành công = thành công / (thành công + thất bại); " +
                           "cơ hội đã đóng không tính vào tỷ lệ.",
                Bang = dt,
                TieuDeBieuDo = "Số cơ hội theo " + tenNhom.ToLowerInvariant()
            };

            kq.Cot.Add(new CotBaoCao("NHOM", tenNhom, KieuCot.Chu, 20));
            kq.Cot.Add(new CotBaoCao("SO_CH", "Tổng", KieuCot.So, 8));
            kq.Cot.Add(new CotBaoCao("SO_DANG_MO", "Đang mở", KieuCot.So, 9));
            kq.Cot.Add(new CotBaoCao("SO_THANH_CONG", "Thành công", KieuCot.So, 10));
            kq.Cot.Add(new CotBaoCao("SO_THAT_BAI", "Thất bại", KieuCot.So, 9));
            kq.Cot.Add(new CotBaoCao("SO_DA_DONG", "Đã đóng", KieuCot.So, 9));
            kq.Cot.Add(new CotBaoCao("GT_TONG", "Giá trị dự kiến", KieuCot.Tien, 16));
            kq.Cot.Add(new CotBaoCao("GT_THANH_CONG", "Giá trị thành công", KieuCot.Tien, 16));
            kq.Cot.Add(new CotBaoCao("TY_LE", "Tỷ lệ thành công", KieuCot.PhanTram, 12));

            decimal tong = Tong(dt, "SO_CH"), mo = Tong(dt, "SO_DANG_MO"), tc = Tong(dt, "SO_THANH_CONG"), tb = Tong(dt, "SO_THAT_BAI");
            kq.The.Add(new TheChiSo { Nhan = "Tổng cơ hội", GiaTri = tong.ToString("N0"), GhiChu = "dự kiến " + RutGon(Tong(dt, "GT_TONG")) });
            kq.The.Add(new TheChiSo { Nhan = "Đang mở", GiaTri = mo.ToString("N0"), GhiChu = "dự kiến " + RutGon(Tong(dt, "GT_DANG_MO")) });
            kq.The.Add(new TheChiSo { Nhan = "Thành công", GiaTri = tc.ToString("N0"), GhiChu = "giá trị " + RutGon(Tong(dt, "GT_THANH_CONG")), MucDo = 1 });
            kq.The.Add(new TheChiSo
            {
                Nhan = "Tỷ lệ thành công",
                GiaTri = (tc + tb) > 0 ? (tc / (tc + tb) * 100m).ToString("0.#", CultureInfo.InvariantCulture) + "%" : "—",
                GhiChu = tb.ToString("N0") + " cơ hội thất bại",
                MucDo = (tc + tb) > 0 && tc / (tc + tb) < 0.5m ? 2 : 0
            });

            kq.BieuDo = Top(dt, "NHOM", "SO_CH", false);
            return kq;
        }

        // ════════════════════════════════════════════════════════════
        //  TIỆN ÍCH
        // ════════════════════════════════════════════════════════════
        /// <summary>Chọn cách chia kỳ theo độ dài khoảng lọc: tối đa 31 ngày theo ngày, tối đa 120 ngày theo tuần, còn lại theo tháng.</summary>
        private static string ChonKyHan(BoLocBaoCao f)
        {
            switch (f.Ky)
            {
                case KyBaoCao.Ngay: return "NGAY";
                case KyBaoCao.Tuan: return "TUAN";
                case KyBaoCao.Thang: return "THANG";
                case KyBaoCao.Quy: return "QUY";
                case KyBaoCao.Nam: return "NAM";
            }

            int soNgay = (int)(f.DenNgay.Date - f.TuNgay.Date).TotalDays + 1;
            if (soNgay <= 31) return "NGAY";
            if (soNgay <= 120) return "TUAN";
            return "THANG";
        }

        /// <summary>Cách chia kỳ đã chọn có cho ra số kỳ trong giới hạn của khoảng ngày này không. Giao diện dùng để khóa lựa chọn không phù hợp.</summary>
        public static bool KyPhuHop(KyBaoCao ky, DateTime tuNgay, DateTime denNgay)
        {
            BoLocBaoCao f = new BoLocBaoCao { TuNgay = tuNgay.Date, DenNgay = denNgay.Date, Ky = ky };
            if (f.TuNgay > f.DenNgay) return true;      // khoảng ngày sai đã có thông báo riêng ở KiemTraBoLoc

            int toiDa;
            return DemSoKy(ChonKyHan(f), f, out toiDa) <= toiDa;
        }

        /// <summary>Kiểm tra số kỳ của cách chia đã chọn không vượt giới hạn (biểu đồ quá nhiều cột sẽ không đọc được). Ném ArgumentException nếu vượt.</summary>
        private static void KiemTraSoKy(BoLocBaoCao f)
        {
            string kyHan = ChonKyHan(f);
            int toiDa;
            int soKy = DemSoKy(kyHan, f, out toiDa);

            if (soKy > toiDa)
                throw new ArgumentException("Chia báo cáo doanh thu theo " + TenKy(kyHan) + " chỉ hỗ trợ tối đa " + toiDa + " " + TenKy(kyHan) +
                                            ". Hãy rút ngắn khoảng thời gian hoặc chọn cách chia kỳ lớn hơn.");
        }

        /// <summary>Số kỳ của cách chia kỳ trong khoảng lọc, kèm số kỳ tối đa cho phép.</summary>
        private static int DemSoKy(string kyHan, BoLocBaoCao f, out int toiDa)
        {
            int soNgay = (int)(f.DenNgay.Date - f.TuNgay.Date).TotalDays + 1;
            int soKy;
            switch (kyHan)
            {
                case "NGAY":
                    soKy = soNgay;
                    toiDa = SoKyToiDaNgay;
                    break;
                case "TUAN":
                    soKy = (((int)f.TuNgay.DayOfWeek + 6) % 7 + soNgay + 6) / 7;
                    toiDa = SoKyToiDaTuan;
                    break;
                case "QUY":
                    soKy = (f.DenNgay.Year * 4 + (f.DenNgay.Month - 1) / 3) - (f.TuNgay.Year * 4 + (f.TuNgay.Month - 1) / 3) + 1;
                    toiDa = SoKyToiDaQuy;
                    break;
                case "NAM":
                    soKy = f.DenNgay.Year - f.TuNgay.Year + 1;
                    toiDa = SoKyToiDaNam;
                    break;
                default:
                    soKy = (f.DenNgay.Year - f.TuNgay.Year) * 12 + f.DenNgay.Month - f.TuNgay.Month + 1;
                    toiDa = SoThangToiDa;
                    break;
            }

            return soKy;
        }

        private static string TenKy(string kyHan)
        {
            switch (kyHan)
            {
                case "NGAY": return "ngày";
                case "TUAN": return "tuần";
                case "QUY": return "quý";
                case "NAM": return "năm";
                default: return "tháng";
            }
        }

        /// <summary>Nhãn hiển thị của một kỳ. Kỳ tháng chỉ có một phần tháng sẽ ghi rõ khoảng ngày.</summary>
        private static string NhanKy(string kyHan, DateTime tu, DateTime den)
        {
            if (kyHan == "NGAY")
            {
                string[] thu = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
                return tu.ToString("dd/MM/yyyy") + " (" + thu[(int)tu.DayOfWeek] + ")";
            }

            if (kyHan == "TUAN")
            {
                return tu.Year == den.Year
                    ? tu.ToString("dd/MM") + " – " + den.ToString("dd/MM/yyyy")
                    : tu.ToString("dd/MM/yyyy") + " – " + den.ToString("dd/MM/yyyy");
            }

            if (kyHan == "QUY")
            {
                string quy = "Quý " + ((tu.Month - 1) / 3 + 1) + "/" + tu.Year;
                bool tronQuy = tu.Day == 1 && (tu.Month - 1) % 3 == 0 && den.Date == new DateTime(tu.Year, tu.Month, 1).AddMonths(3).AddDays(-1);
                if (!tronQuy) quy += " (" + tu.ToString("dd/MM") + " – " + den.ToString("dd/MM") + ")";
                return quy;
            }

            if (kyHan == "NAM")
            {
                string nam = "Năm " + tu.Year;
                bool tronNam = tu.Month == 1 && tu.Day == 1 && den.Month == 12 && den.Day == 31;
                if (!tronNam) nam += " (" + tu.ToString("dd/MM") + " – " + den.ToString("dd/MM") + ")";
                return nam;
            }

            string nhan = "Tháng " + tu.ToString("MM/yyyy");
            bool tron = tu.Day == 1 && den.Day == DateTime.DaysInMonth(den.Year, den.Month);
            if (!tron) nhan += " (" + tu.ToString("dd/MM") + " – " + den.ToString("dd/MM") + ")";
            return nhan;
        }

        private static string MoTaLoc(LoaiBaoCao loai, BoLocBaoCao f)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("Từ ").Append(f.TuNgay.ToString("dd/MM/yyyy")).Append(" đến ").Append(f.DenNgay.ToString("dd/MM/yyyy"));
            if (loai == LoaiBaoCao.DoanhThu)
                sb.Append("  ·  Xem theo: ").Append(f.Ky == KyBaoCao.TuDong ? "tự động" : TenKy(ChonKyHan(f)));
            if (f.MaNV.HasValue) sb.Append("  ·  Nhân viên: ").Append(f.TenNV);
            if (f.MaKH.HasValue && loai != LoaiBaoCao.NhanVienKinhDoanh) sb.Append("  ·  Khách hàng: ").Append(f.TenKH);
            if (f.MaNhom.HasValue && (loai == LoaiBaoCao.NhomGiaiPhapSanPham || loai == LoaiBaoCao.CoHoiKinhDoanh))
                sb.Append("  ·  Nhóm giải pháp: ").Append(f.TenNhom);
            return sb.ToString();
        }

        private static decimal Tong(DataTable dt, string cot)
        {
            decimal s = 0m;
            foreach (DataRow r in dt.Rows)
                if (!r.IsNull(cot)) s += Convert.ToDecimal(r[cot]);
            return s;
        }

        /// <summary>Lấy tối đa SoMucBieuDo dòng có giá trị lớn nhất (bỏ giá trị 0) làm dữ liệu biểu đồ.</summary>
        private static List<MucBieuDo> Top(DataTable dt, string cotNhan, string cotGiaTri, bool laTien)
        {
            return dt.AsEnumerable()
                .Select(r => new MucBieuDo
                {
                    Nhan = Convert.ToString(r[cotNhan]),
                    GiaTri = r.IsNull(cotGiaTri) ? 0m : Convert.ToDecimal(r[cotGiaTri]),
                    LaTien = laTien
                })
                .Where(m => m.GiaTri > 0)
                .OrderByDescending(m => m.GiaTri)
                .Take(SoMucBieuDo)
                .ToList();
        }

        /// <summary>Tiền dạng gọn: 1,25 tỷ · 12,5 tr · 850.000 đ.</summary>
        public static string RutGon(decimal v)
        {
            CultureInfo vi = new CultureInfo("vi-VN");
            decimal a = Math.Abs(v);
            if (a >= 1000000000m) return (v / 1000000000m).ToString("0.##", vi) + " tỷ";
            if (a >= 1000000m) return (v / 1000000m).ToString("0.#", vi) + " tr";
            return v.ToString("N0", vi) + " đ";
        }
    }
}
