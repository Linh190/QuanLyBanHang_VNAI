using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using ClosedXML.Excel;
using _02_VuNgocLinh.DTO;

namespace _02_VuNgocLinh.BUS
{
    /// <summary>Xuất kết quả báo cáo ra tệp Excel (.xlsx, ClosedXML) hoặc PDF (iTextSharp), chọn theo đuôi tệp.</summary>
    public static class BaoCaoXuatTep
    {
        private static readonly CultureInfo ViVN = new CultureInfo("vi-VN");

        public static void Xuat(KetQuaBaoCao kq, string duongDan)
        {
            if (kq == null || kq.Bang == null) throw new ArgumentException("Chưa có dữ liệu báo cáo để xuất.");
            if (string.IsNullOrWhiteSpace(duongDan)) throw new ArgumentException("Chưa chọn nơi lưu tệp.");

            string duoi = Path.GetExtension(duongDan).ToLowerInvariant();
            if (duoi == ".pdf") XuatPdf(kq, duongDan);
            else XuatExcel(kq, duongDan);
        }

        // ════════════════════════════════════════════════════════════
        //  EXCEL
        // ════════════════════════════════════════════════════════════
        private static void XuatExcel(KetQuaBaoCao kq, string duongDan)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                IXLWorksheet ws = wb.Worksheets.Add("Báo cáo");
                int soCot = Math.Max(kq.Cot.Count, 4);
                int dong = 1;

                ws.Cell(dong, 1).Value = kq.TieuDe;
                ws.Cell(dong, 1).Style.Font.Bold = true;
                ws.Cell(dong, 1).Style.Font.FontSize = 16;
                dong++;

                ws.Cell(dong++, 1).Value = kq.DieuKienLoc;
                ws.Cell(dong++, 1).Value = "Lập lúc " + kq.ThoiDiemLap.ToString("HH:mm dd/MM/yyyy");
                dong++;

                // Các thẻ chỉ số
                foreach (TheChiSo the in kq.The)
                {
                    ws.Cell(dong, 1).Value = the.Nhan;
                    ws.Cell(dong, 2).Value = the.GiaTri;
                    ws.Cell(dong, 3).Value = the.GhiChu;
                    ws.Cell(dong, 1).Style.Font.Bold = true;
                    ws.Cell(dong, 2).Style.Font.Bold = true;
                    ws.Cell(dong, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    dong++;
                }
                dong++;

                // Tiêu đề cột
                int dongTieuDe = dong;
                for (int c = 0; c < kq.Cot.Count; c++)
                {
                    IXLCell o = ws.Cell(dong, c + 1);
                    o.Value = kq.Cot[c].TieuDe;
                    o.Style.Font.Bold = true;
                    o.Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF2FF");
                    o.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    o.Style.Alignment.WrapText = true;
                    o.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    if (kq.Cot[c].Kieu != KieuCot.Chu) o.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }
                dong++;

                // Dữ liệu
                foreach (DataRow r in kq.Bang.Rows)
                {
                    for (int c = 0; c < kq.Cot.Count; c++)
                    {
                        CotBaoCao cot = kq.Cot[c];
                        IXLCell o = ws.Cell(dong, c + 1);
                        if (r.IsNull(cot.Ten)) continue;

                        object v = r[cot.Ten];
                        switch (cot.Kieu)
                        {
                            case KieuCot.Tien:
                                o.Value = Convert.ToDecimal(v);
                                o.Style.NumberFormat.Format = "#,##0";
                                break;
                            case KieuCot.So:
                                o.Value = Convert.ToDecimal(v);
                                o.Style.NumberFormat.Format = "#,##0.##";
                                break;
                            case KieuCot.PhanTram:
                                o.Value = Convert.ToDecimal(v) / 100m;
                                o.Style.NumberFormat.Format = "0.0%";
                                break;
                            case KieuCot.Ngay:
                                o.Value = Convert.ToDateTime(v);
                                o.Style.NumberFormat.Format = "dd/MM/yyyy";
                                break;
                            case KieuCot.Thang:
                                o.Value = Convert.ToDateTime(v);
                                o.Style.NumberFormat.Format = "MM/yyyy";
                                o.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                break;
                            default:
                                o.Value = Convert.ToString(v);
                                break;
                        }
                    }
                    dong++;
                }

                // Dòng tổng cộng cho các cột tiền / số lượng đếm được (không cộng phần trăm, ngày, số ngày còn lại)
                if (kq.Bang.Rows.Count > 0)
                {
                    ws.Cell(dong, 1).Value = "Tổng cộng";
                    ws.Cell(dong, 1).Style.Font.Bold = true;
                    for (int c = 1; c < kq.Cot.Count; c++)
                    {
                        CotBaoCao cot = kq.Cot[c];
                        if (cot.Kieu != KieuCot.Tien && !(cot.Kieu == KieuCot.So && cot.Ten != "SO_NGAY_CON_LAI")) continue;
                        decimal s = 0m;
                        foreach (DataRow r in kq.Bang.Rows)
                            if (!r.IsNull(cot.Ten)) s += Convert.ToDecimal(r[cot.Ten]);
                        IXLCell o = ws.Cell(dong, c + 1);
                        o.Value = s;
                        o.Style.Font.Bold = true;
                        o.Style.NumberFormat.Format = cot.Kieu == KieuCot.Tien ? "#,##0" : "#,##0.##";
                    }
                    ws.Range(dong, 1, dong, kq.Cot.Count).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    dong++;
                }

                dong++;
                IXLCell ghi = ws.Cell(dong, 1);
                ghi.Value = "Cách tính: " + kq.CachTinh;
                ghi.Style.Font.Italic = true;
                ghi.Style.Alignment.WrapText = true;
                ws.Range(dong, 1, dong, Math.Max(soCot, kq.Cot.Count)).Merge();
                ws.Row(dong).Height = 48;

                ws.Columns().AdjustToContents(dongTieuDe, dong - 3);
                for (int c = 1; c <= kq.Cot.Count; c++)
                    if (ws.Column(c).Width > 45) ws.Column(c).Width = 45;
                ws.SheetView.FreezeRows(dongTieuDe);

                wb.SaveAs(duongDan);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PDF
        // ════════════════════════════════════════════════════════════
        private static void XuatPdf(KetQuaBaoCao kq, string duongDan)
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

            iTextSharp.text.Font fTieuDe = new iTextSharp.text.Font(bfDam, 15);
            iTextSharp.text.Font fPhu = new iTextSharp.text.Font(bfThuong, 9, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(100, 116, 139));
            iTextSharp.text.Font fThe = new iTextSharp.text.Font(bfDam, 10);
            iTextSharp.text.Font fDau = new iTextSharp.text.Font(bfDam, 8.5f);
            iTextSharp.text.Font fO = new iTextSharp.text.Font(bfThuong, 8.5f);
            iTextSharp.text.Font fGhi = new iTextSharp.text.Font(bfThuong, 8, iTextSharp.text.Font.ITALIC, new iTextSharp.text.BaseColor(71, 85, 105));

            using (FileStream fs = new FileStream(duongDan, FileMode.Create, FileAccess.Write))
            {
                iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 28, 28, 28, 28);
                iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                doc.Open();

                doc.Add(new iTextSharp.text.Paragraph(kq.TieuDe, fTieuDe));
                doc.Add(new iTextSharp.text.Paragraph(kq.DieuKienLoc, fPhu));
                doc.Add(new iTextSharp.text.Paragraph("Lập lúc " + kq.ThoiDiemLap.ToString("HH:mm dd/MM/yyyy"), fPhu) { SpacingAfter = 8 });

                // Thẻ chỉ số: mỗi thẻ một ô
                if (kq.The.Count > 0)
                {
                    iTextSharp.text.pdf.PdfPTable the = new iTextSharp.text.pdf.PdfPTable(kq.The.Count) { WidthPercentage = 100, SpacingAfter = 10 };
                    foreach (TheChiSo t in kq.The)
                    {
                        iTextSharp.text.Phrase p = new iTextSharp.text.Phrase();
                        p.Add(new iTextSharp.text.Chunk(t.Nhan + "\n", fPhu));
                        p.Add(new iTextSharp.text.Chunk(t.GiaTri + "\n", fThe));
                        p.Add(new iTextSharp.text.Chunk(t.GhiChu, fPhu));
                        iTextSharp.text.pdf.PdfPCell o = new iTextSharp.text.pdf.PdfPCell(p)
                        {
                            Padding = 6,
                            BorderColor = new iTextSharp.text.BaseColor(229, 231, 235)
                        };
                        the.AddCell(o);
                    }
                    doc.Add(the);
                }

                // Bảng dữ liệu
                float[] doRong = new float[kq.Cot.Count];
                for (int c = 0; c < kq.Cot.Count; c++) doRong[c] = kq.Cot[c].TrongSo;
                iTextSharp.text.pdf.PdfPTable bang = new iTextSharp.text.pdf.PdfPTable(doRong) { WidthPercentage = 100, HeaderRows = 1 };

                foreach (CotBaoCao cot in kq.Cot)
                {
                    bang.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(cot.TieuDe, fDau))
                    {
                        BackgroundColor = new iTextSharp.text.BaseColor(238, 242, 255),
                        Padding = 5,
                        HorizontalAlignment = cot.Kieu == KieuCot.Chu ? iTextSharp.text.Element.ALIGN_LEFT : iTextSharp.text.Element.ALIGN_RIGHT
                    });
                }

                foreach (DataRow r in kq.Bang.Rows)
                {
                    foreach (CotBaoCao cot in kq.Cot)
                    {
                        bang.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(DinhDang(r, cot), fO))
                        {
                            Padding = 4,
                            BorderColor = new iTextSharp.text.BaseColor(229, 231, 235),
                            HorizontalAlignment = cot.Kieu == KieuCot.Chu || cot.Kieu == KieuCot.Thang
                                ? iTextSharp.text.Element.ALIGN_LEFT : iTextSharp.text.Element.ALIGN_RIGHT
                        });
                    }
                }
                doc.Add(bang);

                doc.Add(new iTextSharp.text.Paragraph("Cách tính: " + kq.CachTinh, fGhi) { SpacingBefore = 10 });
                doc.Close();
            }
        }

        private static string DinhDang(DataRow r, CotBaoCao cot)
        {
            if (r.IsNull(cot.Ten)) return string.Empty;
            object v = r[cot.Ten];
            switch (cot.Kieu)
            {
                case KieuCot.Tien: return Convert.ToDecimal(v).ToString("N0", ViVN);
                case KieuCot.So: return Convert.ToDecimal(v).ToString("#,##0.##", ViVN);
                case KieuCot.PhanTram: return Convert.ToDecimal(v).ToString("0.0", ViVN) + "%";
                case KieuCot.Ngay: return Convert.ToDateTime(v).ToString("dd/MM/yyyy");
                case KieuCot.Thang: return Convert.ToDateTime(v).ToString("MM/yyyy");
                default: return Convert.ToString(v);
            }
        }
    }
}
