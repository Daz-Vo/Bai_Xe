# QUY TẮC DỰ ÁN (PROJECT GUIDELINES)

> **QUY TẮC BẮT BUỘC:** Luôn luôn ưu tiên đặt tên bằng **Tiếng Việt không dấu** cho toàn bộ project (Biến, hàm, class, database, API, component).

---

## 1. Biến & Thuộc tính (Variables & Properties)
* **Quy tắc:** `camelCase` (tiếng Việt không dấu).
* **Ví dụ:**
  * `bienSo`: Biển số xe
  * `bienSoVao`, `bienSoRa`: Biển số lúc xe vào / ra
  * `maTheNfc`: Mã thẻ NFC
  * `thoiGianVao`, `thoiGianRa`: Thời gian vào / ra
  * `soTien`: Số tiền cần thu / đã thanh toán
  * `loaiXe`: Loại xe (xe máy, ô tô, xe điện...)
  * `trangThai`: Trạng thái (dangGui, daRa, canhBao)
  * `hinhAnhVaoUrl`, `hinhAnhRaUrl`: Đường dẫn ảnh xe chụp từ camera

---

## 2. Lớp, Entity, Model & DTOs (Classes & Types)
* **Quy tắc:** `PascalCase` (tiếng Việt không dấu).
* **Ví dụ:**
  * `PhienGuiXe`: Thông tin lượt gửi xe
  * `TheNfc`: Thông tin thẻ NFC
  * `BangGia`: Bảng giá tính phí gửi xe
  * `LoaiXe`: Danh mục loại xe
  * `NguoiDung`: Tài khoản người dùng / nhân viên
  * `YeuCauXeVaoDto`, `YeuCauXeRaDto`: DTO nhận request từ trạm kiểm soát
  * `KetQuaTinhTienDto`: DTO trả về số tiền và thông tin thanh toán

---

## 3. Hàm & Phương thức (Functions & Methods)
* **C#:** `PascalCase` tiếng Việt không dấu.
  * `XuLyXeVao()`
  * `XuLyXeRa()`
  * `TinhTienGuiXe()`
  * `KiemTraTheHopLe()`
* **JavaScript / TypeScript:** `camelCase` tiếng Việt không dấu.
  * `xuLyXeVao()`
  * `layDanhSachThe()`
  * `capNhatBangGia()`
  * `xuatBaoCaoDoanhThu()`

---

## 4. Cơ sở dữ liệu (Database Tables & Columns)
* **Tên bảng:** `snake_case` tiếng Việt không dấu.
  * `nguoi_dung`, `loai_xe`, `bang_gia`, `the_nfc`, `phien_gui_xe`
* **Tên cột:** `snake_case` tiếng Việt không dấu.
  * `id`, `ma_the_nfc`, `bien_so_vao`, `bien_so_ra`, `thoi_gian_vao`, `thoi_gian_ra`, `so_tien`, `trang_thai`, `hinh_anh_vao`, `hinh_anh_ra`

---

## 5. API Endpoints
* **Quy tắc:** `kebab-case` tiếng Việt không dấu.
* **Ví dụ:**
  * `POST /api/tram/xe-vao`
  * `POST /api/tram/xe-ra`
  * `GET  /api/the-nfc`
  * `POST /api/the-nfc/gan-the`
  * `GET  /api/bang-gia`
  * `GET  /api/bao-cao/doanh-thu`

---

## 6. Giao diện (Frontend Components)
* **Quy tắc:** `PascalCase` tiếng Việt không dấu.
* **Ví dụ:**
  * `TramKiemSoat.tsx`: Giao diện trạm bảo vệ xe vào/ra
  * `QuanLyThe.tsx`: Quản lý danh mục thẻ NFC
  * `QuanLyBangGia.tsx`: Quản lý bảng giá
  * `LichSuRaVao.tsx`: Tra cứu lịch sử
  * `BaoCaoDoanhThu.tsx`: Biểu đồ thống kê doanh thu
