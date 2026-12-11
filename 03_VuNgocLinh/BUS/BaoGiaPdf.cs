using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>
    /// Xuất báo giá ra tệp PDF khổ A4 (iTextSharp, phông Arial của Windows để in tiếng Việt, cùng cách với BaoCaoXuatTep).
    /// Nội dung: thông tin công ty (THAMSO_HETHONG), khách hàng và người liên hệ, bảng sản phẩm, tổng tiền,
    /// ghi chú, người lập / người duyệt.
    /// </summary>
    internal static class BaoGiaPdf
    {
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        public static void Xuat(DataRow bg, List<DataRow> dong, DataRow tt,
                                Dictionary<string, string> thamSo, string duongDan)
        {
            string thuMucFont = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string fontThuong = Path.Combine(thuMucFont, "arial.ttf");
            string fontDam = Path.Combine(thuMucFont, "arialbd.ttf");
            if (!File.Exists(fontThuong))
                throw new FileNotFoundException("Không tìm thấy phông Arial để in tiếng Việt: " + fontThuong);

            iTextSharp.text.pdf.BaseFont bfThuong = iTextSharp.text.pdf.BaseFont.CreateFont(
                fontThuong, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);
            iTextSharp.text.pdf.BaseFont bfDam = File.Exists(fontDam)
                ? iTextSharp.text.pdf.BaseFont.CreateFont(fontDam, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED)
                : bfThuong;

            iTextSharp.text.BaseColor xam = new iTextSharp.text.BaseColor(100, 116, 139);
            iTextSharp.text.BaseColor vien = new iTextSharp.text.BaseColor(229, 231, 235);
            iTextSharp.text.BaseColor nen = new iTextSharp.text.BaseColor(238, 242, 255);

            iTextSharp.text.Font fCongTy = new iTextSharp.text.Font(bfDam, 12);
            iTextSharp.text.Font fPhu = new iTextSharp.text.Font(bfThuong, 8.5f, iTextSharp.text.Font.NORMAL, xam);
            iTextSharp.text.Font fTieuDe = new iTextSharp.text.Font(bfDam, 18);
            iTextSharp.text.Font fThuong = new iTextSharp.text.Font(bfThuong, 9.5f);
            iTextSharp.text.Font fDam = new iTextSharp.text.Font(bfDam, 9.5f);
            iTextSharp.text.Font fDau = new iTextSharp.text.Font(bfDam, 8.5f);
            iTextSharp.text.Font fO = new iTextSharp.text.Font(bfThuong, 8.5f);
            iTextSharp.text.Font fOMo = new iTextSharp.text.Font(bfThuong, 7.5f, iTextSharp.text.Font.NORMAL, xam);
            iTextSharp.text.Font fTong = new iTextSharp.text.Font(bfDam, 11);

            iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 36, 36, 36, 36);
            using (FileStream fs = new FileStream(duongDan, FileMode.Create, FileAccess.Write))
            {
                try
                {
                    iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    // ── Công ty ──
                    doc.Add(new iTextSharp.text.Paragraph(TS(thamSo, "TEN_CONG_TY", "Công ty"), fCongTy));
                    string dongCT = "";
                    string mst = TS(thamSo, "MA_SO_THUE", "");
                    if (mst.Length > 0) dongCT += "MST: " + mst;
                    string hotline = TS(thamSo, "HOTLINE", "");
                    if (hotline.Length > 0) dongCT += (dongCT.Length > 0 ? "  ·  " : "") + "Hotline: " + hotline;
                    string emailHt = TS(thamSo, "EMAIL_HO_TRO", "");
                    if (emailHt.Length > 0) dongCT += (dongCT.Length > 0 ? "  ·  " : "") + emailHt;
                    string web = TS(thamSo, "WEBSITE", "");
                    if (web.Length > 0) dongCT += (dongCT.Length > 0 ? "  ·  " : "") + web;
                    if (dongCT.Length > 0) doc.Add(new iTextSharp.text.Paragraph(dongCT, fPhu));

                    // ── Tiêu đề ──
                    iTextSharp.text.Paragraph tieuDe = new iTextSharp.text.Paragraph("BÁO GIÁ", fTieuDe);
                    tieuDe.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    tieuDe.SpacingBefore = 14;
                    doc.Add(tieuDe);

                    iTextSharp.text.Paragraph so = new iTextSharp.text.Paragraph(
                        "Số: " + Chuoi(bg, "SOBG") + "   ·   Ngày lập: " + Ngay(bg, "NGAYBAOGIA") +
                        "   ·   Hiệu lực đến: " + Ngay(bg, "NGAYHETHAN"), fPhu);
                    so.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    so.SpacingAfter = 12;
                    doc.Add(so);

                    // ── Khách hàng ──
                    iTextSharp.text.Paragraph kg = new iTextSharp.text.Paragraph();
                    kg.Add(new iTextSharp.text.Chunk("Kính gửi: ", fThuong));
                    kg.Add(new iTextSharp.text.Chunk(Chuoi(tt, "TENDONVI"), fDam));
                    doc.Add(kg);

                    string lh = Chuoi(tt, "NGUOI_LIEN_HE");
                    if (lh.Length > 0)
                    {
                        string cv = Chuoi(tt, "CHUC_VU_LIEN_HE");
                        doc.Add(new iTextSharp.text.Paragraph("Người liên hệ: " + lh + (cv.Length > 0 ? " (" + cv + ")" : ""), fThuong));
                    }
                    string dc = Chuoi(tt, "DIACHI");
                    if (dc.Length > 0) doc.Add(new iTextSharp.text.Paragraph("Địa chỉ: " + dc, fThuong));
                    string mstKh = Chuoi(tt, "MASOTHUE");
                    if (mstKh.Length > 0) doc.Add(new iTextSharp.text.Paragraph("Mã số thuế: " + mstKh, fThuong));

                    iTextSharp.text.Paragraph coHoi = new iTextSharp.text.Paragraph(
                        "Công ty xin gửi báo giá cho nội dung: " + Chuoi(bg, "TENCOHOI"), fThuong);
                    coHoi.SpacingBefore = 8;
                    coHoi.SpacingAfter = 8;
                    doc.Add(coHoi);

                    // ── Bảng sản phẩm ──
                    iTextSharp.text.pdf.PdfPTable bang = new iTextSharp.text.pdf.PdfPTable(8) { WidthPercentage = 100, HeaderRows = 1 };
                    bang.SetWidths(new float[] { 4f, 33f, 7f, 6f, 14f, 7f, 15f, 6f });
                    string[] dau = { "STT", "Sản phẩm / gói giá", "ĐVT", "SL", "Đơn giá", "Giảm", "Thành tiền", "Thuế" };
                    for (int i = 0; i < dau.Length; i++)
                    {
                        iTextSharp.text.pdf.PdfPCell o = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(dau[i], fDau));
                        o.BackgroundColor = nen;
                        o.BorderColor = vien;
                        o.Padding = 4;
                        o.HorizontalAlignment = (i == 1 || i == 2) ? iTextSharp.text.Element.ALIGN_LEFT : iTextSharp.text.Element.ALIGN_RIGHT;
                        bang.AddCell(o);
                    }

                    int stt = 0;
                    foreach (DataRow r in dong)
                    {
                        stt++;
                        iTextSharp.text.Phrase sp = new iTextSharp.text.Phrase();
                        sp.Add(new iTextSharp.text.Chunk(Chuoi(r, "TENSP"), fO));
                        string goi = Chuoi(r, "TENGOI");
                        if (goi.Length > 0) sp.Add(new iTextSharp.text.Chunk("\n" + goi, fO));
                        string mt = Chuoi(r, "MOTATAITHOIDIEM");
                        if (mt.Length > 0) sp.Add(new iTextSharp.text.Chunk("\n" + mt, fOMo));

                        decimal giam = Dec(r, "TYLEGIAM");
                        string[] giaTri =
                        {
                            stt.ToString(ViVN), null, Chuoi(r, "DONVITINH"), Dec(r, "SOLUONG").ToString("0.##", ViVN),
                            Dec(r, "DONGIA").ToString("N0", ViVN),
                            giam > 0m ? giam.ToString("0.##", ViVN) + "%" : "—",
                            Dec(r, "THANHTIEN").ToString("N0", ViVN),
                            Dec(r, "THUESUAT").ToString("0.##", ViVN) + "%"
                        };
                        for (int i = 0; i < giaTri.Length; i++)
                        {
                            iTextSharp.text.Phrase noiDung = i == 1 ? sp : new iTextSharp.text.Phrase(giaTri[i] ?? "", fO);
                            iTextSharp.text.pdf.PdfPCell o = new iTextSharp.text.pdf.PdfPCell(noiDung);
                            o.BorderColor = vien;
                            o.Padding = 4;
                            o.HorizontalAlignment = (i == 1 || i == 2) ? iTextSharp.text.Element.ALIGN_LEFT : iTextSharp.text.Element.ALIGN_RIGHT;
                            bang.AddCell(o);
                        }
                    }
                    doc.Add(bang);

                    // ── Tổng tiền ──
                    iTextSharp.text.pdf.PdfPTable tong = new iTextSharp.text.pdf.PdfPTable(2) { WidthPercentage = 55, HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT, SpacingBefore = 8 };
                    tong.SetWidths(new float[] { 55f, 45f });
                    DongTong(tong, "Tổng tiền trước giảm", Tien(bg, "TONGTIENTRUOCGIAM"), fO, vien);
                    DongTong(tong, "Giảm giá", "- " + Tien(bg, "TIENGIAM"), fO, vien);
                    DongTong(tong, "Thuế", Tien(bg, "TIENTHUE"), fO, vien);
                    DongTong(tong, "TỔNG THANH TOÁN", Tien(bg, "TONGTHANHTOAN"), fTong, vien);
                    doc.Add(tong);

                    // ── Ghi chú ──
                    string ghiChu = Chuoi(bg, "GHICHU");
                    if (ghiChu.Length > 0)
                    {
                        iTextSharp.text.Paragraph gc = new iTextSharp.text.Paragraph("Ghi chú: " + ghiChu, fThuong);
                        gc.SpacingBefore = 10;
                        doc.Add(gc);
                    }

                    // ── Người lập / duyệt ──
                    iTextSharp.text.pdf.PdfPTable ky = new iTextSharp.text.pdf.PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 24 };
                    ky.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    string nguoiLap = Chuoi(tt, "TEN_NV");
                    string lienLac = Chuoi(tt, "SDT_NV");
                    string emailNv = Chuoi(tt, "EMAIL_NV");
                    string dongLap = "Người lập báo giá\n" + nguoiLap;
                    if (lienLac.Length > 0) dongLap += "\nĐT: " + lienLac;
                    if (emailNv.Length > 0) dongLap += "\n" + emailNv;
                    string nguoiDuyet = Chuoi(tt, "TEN_NV_DUYET");

                    ky.AddCell(OKy(dongLap, fThuong));
                    ky.AddCell(OKy("Người duyệt\n" + nguoiDuyet, fThuong));
                    doc.Add(ky);

                    iTextSharp.text.Paragraph chan = new iTextSharp.text.Paragraph(
                        "Báo giá in lúc " + DateTime.Now.ToString("HH:mm dd/MM/yyyy", ViVN), fPhu);
                    chan.SpacingBefore = 16;
                    doc.Add(chan);
                }
                finally
                {
                    if (doc.IsOpen()) doc.Close();
                }
            }
        }

        private static iTextSharp.text.pdf.PdfPCell OKy(string noiDung, iTextSharp.text.Font f)
        {
            iTextSharp.text.pdf.PdfPCell o = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(noiDung, f));
            o.Border = iTextSharp.text.Rectangle.NO_BORDER;
            o.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
            o.MinimumHeight = 70;
            return o;
        }

        private static void DongTong(iTextSharp.text.pdf.PdfPTable t, string nhan, string giaTri,
                                     iTextSharp.text.Font f, iTextSharp.text.BaseColor vien)
        {
            iTextSharp.text.pdf.PdfPCell a = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(nhan, f));
            a.BorderColor = vien;
            a.Padding = 4;
            iTextSharp.text.pdf.PdfPCell b = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(giaTri, f));
            b.BorderColor = vien;
            b.Padding = 4;
            b.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT;
            t.AddCell(a);
            t.AddCell(b);
        }

        private static string TS(Dictionary<string, string> thamSo, string ten, string macDinh)
        {
            string v;
            return thamSo != null && thamSo.TryGetValue(ten, out v) && !string.IsNullOrWhiteSpace(v) ? v.Trim() : macDinh;
        }

        private static string Chuoi(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot)) return string.Empty;
            object v = r[cot];
            return v == null || v == DBNull.Value ? string.Empty : Convert.ToString(v).Trim();
        }

        private static decimal Dec(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return 0m;
            return Convert.ToDecimal(r[cot]);
        }

        private static string Ngay(DataRow r, string cot)
        {
            if (!r.Table.Columns.Contains(cot) || r[cot] == DBNull.Value) return "—";
            return Convert.ToDateTime(r[cot]).ToString("dd/MM/yyyy", ViVN);
        }

        private static string Tien(DataRow r, string cot)
        {
            return Dec(r, cot).ToString("N0", ViVN) + " đ";
        }
    }
}
