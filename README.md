# Xây dựng ứng dụng quản lý cửa hàng bán vật tư nông nghiệp

Đồ án Thực tập Cơ sở ngành — Khoa Công nghệ Thông tin, Trường Kỹ thuật và Công nghệ, Trường Đại học Trà Vinh (2026).

## Thông tin sinh viên
- **Họ và tên:** Lê Tấn Được
- **Lớp:** DA24TTA
- **MSSV:** 110124228
- **Giảng viên hướng dẫn:** Nguyễn Trần Diễm Hạnh
- **Email:** *110124228@st.tvu.edu.vn*
- **Điện thoại:** *0336226509*

## Poster giới thiệu
<p align="center">
  <img src="thesis/abs/poster-gioi-thieu.png" alt="Poster giới thiệu ứng dụng Quản lý cửa hàng vật tư nông nghiệp" width="75%">
</p>

Xem bản in chất lượng cao: [PDF](thesis/abs/BaoCao_DoAnCoSoNganh_LeTanDuoc_Poster_GioiThieu_60x90cm.pdf) · [PowerPoint](thesis/abs/BaoCao_DoAnCoSoNganh_LeTanDuoc_Poster_GioiThieu_60x90cm.pptx)

## Công nghệ sử dụng
- **Ngôn ngữ & Giao diện:** C# (.NET 10.0 Windows Forms)
- **Hệ quản trị CSDL:** Microsoft SQL Server Express (.\SQLEXPRESS)
- **Truy xuất dữ liệu:** ADO.NET (`Microsoft.Data.SqlClient 5.2.2`)

## Chức năng chính
- Đăng nhập, đổi mật khẩu, phân quyền menu theo chức vụ (Quản lý, Nhân viên bán hàng, Nhân viên kho).
- Quản lý danh mục: Sản phẩm, Nhóm sản phẩm, Nhà sản xuất, Thành phần hoạt chất, Cây trồng, liên kết TLTP/SLCT.
- Nhập kho cộng dồn số lượng và kiểm tra hạn sử dụng.
- Lập đơn hàng nhiều sản phẩm trong `SqlTransaction`, tự động trừ kho / hoàn kho bằng Trigger SQL Server.
- Quản lý đơn hàng, theo dõi thanh toán – giao hàng, hủy đơn an toàn.
- Thống kê doanh thu theo Quý và theo Năm (qua SQL Views).

## Cấu trúc thư mục
- `setup/`: Script khởi tạo CSDL `QuanLyCuaHangVatTuNongNghiep.sql` và hướng dẫn cài đặt.
- `scr/`: Mã nguồn ứng dụng WinForms C# (`QuanLyCuaHangVatTuNongNghiep.slnx`).
- `progress-report/`: Báo cáo tiến độ hàng tuần.
- `thesis/`:
  - `doc/`: File báo cáo Word (`.docx`).
  - `pdf/`: File báo cáo PDF (`.pdf`).
  - `html/`: Tài liệu dạng web (nếu có).
  - `abs/`: Slide thuyết trình báo cáo (`.ppt` / `.pdf`).
  - `refs/`: Danh mục tài liệu tham khảo (chuẩn IEEE).

## Hướng dẫn chạy nhanh
Xem chi tiết tại [setup/HUONG_DAN_CAI_DAT.md](setup/HUONG_DAN_CAI_DAT.md).
