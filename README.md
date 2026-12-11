# Hệ thống thông tin quản lý bán hàng VNAI

Khóa luận tốt nghiệp: ứng dụng desktop quản lý quy trình bán giải pháp phần mềm cho đơn vị giáo dục.

## Công nghệ
- C# WinForms, .NET Framework 4.8
- SQL Server 2022
- Kiến trúc phân lớp GUI - BUS - DAL - DTO
- Xuất Excel và PDF (ClosedXML, iTextSharp, PDFsharp)

## Chức năng theo vai trò
- **Quản trị viên:** tài khoản, phân quyền, nhật ký, sao lưu và phục hồi
- **Quản lý kinh doanh:** giao chỉ tiêu, duyệt báo giá và hợp đồng, báo cáo
- **Nhân viên kinh doanh:** lead, cơ hội, báo giá, đơn hàng, nghiệm thu
- **Kế toán:** hợp đồng, hóa đơn, thanh toán, công nợ
- **Khách hàng:** phản hồi báo giá, theo dõi đơn hàng và hợp đồng

## Quy trình chính
Lead → Khách hàng → Cơ hội → Báo giá → Đơn hàng → Hợp đồng → Nghiệm thu → Thanh toán → Thanh lý

## Cài đặt
1. Mở `QuanLyBanHang_VNAI.sql` bằng SSMS và chạy (F5).
2. Sửa `Data Source` trong `03_VuNgocLinh/App.config`.
3. Mở `02_VuNgocLinh.sln` bằng Visual Studio 2022 và nhấn F5.

Tài khoản demo: `anh.ttm`, `ngoc.tb`, `ngan.ptk` / mật khẩu `Demo@123`.

Dữ liệu là dữ liệu mô phỏng do AI tạo.

## Tác giả
Vũ Ngọc Linh - Đại học Tài chính - Marketing
