# HỆ THỐNG QUẢN LÝ BÃI ĐỖ XE THÔNG MINH (SMART PARKING SYSTEM)

> **Đồ án chuyên ngành** - Đề tài: Quản lý bãi đỗ xe thông minh bằng Thẻ từ/NFC kết hợp Nhận diện biển số và Trạm kiểm soát bảo vệ.

---

## 📌 1. Giới Thiệu & Kiến Trúc Dự Án

Hệ thống bao gồm các phân hệ chính:
1. **Cơ sở dữ liệu:** Microsoft SQL Server 2022 (chạy độc lập, an toàn qua Docker).
2. **Backend API (`server_api`):** C# ASP.NET Core Web API (.NET 10) chịu trách nhiệm xác thực, nghiệp vụ tính phí theo block giờ/lượt/đêm và lưu trữ lịch sử lượt xe.
3. **App Trạm Kiểm Soát (`app_tram`):** Ứng dụng Desktop C# .NET (Avalonia UI chạy đa nền tảng Linux & Windows) dành cho máy tính bảo vệ tại cổng: hiển thị 2 làn camera Vào/Ra, quét biển số, chạm thẻ NFC và điều khiển mở Barie.
4. **Web Quản Trị (`web_admin`):** Web Dashboard dành cho ban quản lý xem biểu đồ doanh thu, cấu hình giá và quản lý danh mục thẻ.

---

## 🛠️ 2. Công Nghệ Sử Dụng

* **Ngôn ngữ chính:** C# (.NET 10)
* **CSDL:** Microsoft SQL Server 2022 (Docker container `baixe_sqlserver`)
* **ORM:** Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`)
* **Xác thực:** JWT Bearer & BCrypt Password Hashing
* **UI Desktop:** Avalonia UI (XAML chuẩn, Dark theme hiện đại phong cách Command Center)
* **Quy chuẩn mã nguồn:** Tuân thủ 100% [AGENTS.md](AGENTS.md) (Đặt tên Tiếng Việt không dấu: `bienSo`, `maTheNfc`, `PhienGuiXe`, `XuLyXeVao`...).

---

## 📂 3. Cấu Trúc Thư Mục

```text
DoAnChuyenNganh/
├── AGENTS.md               # Quy tắc cốt lõi đặt tên tiếng Việt không dấu
├── HeThongQuanLyBaiXe.slnx # Solution C# quản lý toàn bộ project
├── docker-compose.yml      # Cấu hình container SQL Server 2022
├── README.md               # Hướng dẫn dự án và cách chạy
├── server_api/             # Backend ASP.NET Core Web API
│   ├── Controllers/        # TramController, TheNfcController, BangGiaController, BaoCaoController...
│   ├── Data/               # BaiXeDbContext & Seed data ban đầu
│   ├── DTOs/               # Các DTO nhận và trả dữ liệu
│   ├── Entities/           # NguoiDung, LoaiXe, BangGia, TheNfc, PhienGuiXe
│   ├── Services/           # TinhTienService, TokenService
│   └── appsettings.json    # Cấu hình chuỗi kết nối SQL Server và khóa JWT
└── app_tram/               # App Desktop trạm kiểm soát xe Vào/Ra
    ├── MainWindow.axaml    # Giao diện XAML 2 làn Vào & Ra
    ├── MainWindow.axaml.cs # Logic quẹt thẻ, nhận diện biển số, tính tiền, mở barie
    └── Services/           # ApiService gọi HTTP tới server_api
```

---

## 🚀 4. Hướng Dẫn Cài Đặt & Khởi Chạy

### Yêu cầu môi trường:
* **Docker & Docker Compose** đã cài đặt.
* **.NET SDK 10** (hoặc .NET 8 trở lên).

---

### Bước 1: Khởi động Cơ sở dữ liệu SQL Server

Mở Terminal tại thư mục gốc của đồ án:
```bash
docker compose up -d
```
> Database `hethong_baixe` sẽ tự động chạy tại cổng `1433`.

Kiểm tra trạng thái container:
```bash
docker ps
```
*(Thấy container `baixe_sqlserver` có trạng thái `Up` là thành công).*

---

### Bước 2: Chạy Backend API (`server_api`)

Mở Terminal thứ nhất:
```bash
cd server_api
dotnet run
```
* Backend sẽ tự động kết nối SQL Server, khởi tạo 5 bảng CSDL và nạp sẵn dữ liệu mẫu (`loai_xe`, `bang_gia`, `nguoi_dung`).
* API lắng nghe tại: **`http://localhost:5125`**

---

### Bước 3: Chạy App Trạm Bảo Vệ (`app_tram`)

Mở Terminal thứ hai:
```bash
cd app_tram
dotnet run
```
Cửa sổ **Trạm Bảo Vệ Kiểm Soát Bãi Xe** sẽ xuất hiện trên màn hình với giao diện 2 làn trực quan.

---

## 🔑 5. Tài Khoản & Dữ Liệu Mẫu

### Tài khoản đăng nhập hệ thống:
| Tên đăng nhập | Mật khẩu | Họ và tên | Vai trò |
| :--- | :--- | :--- | :--- |
| `admin` | `admin123` | Quản Trị Viên | **Admin** (Quản lý toàn quyền) |
| `nhanvien1` | `123456` | Nhân Viên Trực Cổng 1 | **NhanVien** (Trực ca trạm) |

### Thông tin kết nối SQL Server:
* **Host:** `localhost,1433`
* **User:** `sa`
* **Password:** `YourStrong@Passw0rd`
* **Database:** `hethong_baixe`

---

## 🎮 6. Quy Trình Vận Hành Thực Tế Trên App Trạm

### 🟢 Làn Vào (Check-In) - Bên Trái:
1. **Xe vào vị trí:** Camera AI (mô hình YOLO) tự động quét và nhận diện biển số xe theo thời gian thực (Realtime).
2. **Đặt thẻ:** Nhân viên đặt thẻ NFC lên đầu đọc RFID.
3. **Tạo phiếu 1 chạm:** Khi thấy camera quét đúng biển số, nhân viên chỉ cần **bấm 1 nút** (hoặc nhấn Enter): **[ 🎯 TẠO PHIẾU GỬI XE & MỞ BARIE ]**.
   * Hệ thống lập tức tạo phiếu gửi xe, liên kết biển số với mã thẻ và tự động mở Barie Vào trong 3 giây.
   * Thẻ vừa vào được hệ thống tự động ghi nhớ để tiện kiểm tra bên Làn Ra.

### 🔴 Làn Ra (Check-Out) - Bên Phải:
1. **Áp thẻ:** Nhân viên áp thẻ NFC của khách vào đầu đọc thẻ.
2. **Kiểm tra tự động & Đối soát:**
   * Hệ thống tìm phiếu gửi xe tương ứng với thẻ.
   * Camera cổng ra đồng thời quét biển số xe đang dừng trước vạch ra.
3. **Cảnh báo Thông minh (Báo Xanh / Báo Đỏ):**
   * 🟢 **BÁO XANH (Trùng khớp):** Nếu biển số xe đang đỗ khớp hoàn toàn với biển số trong phiếu đã check-in -> Báo xanh hợp lệ, tự động tính tiền, kích hoạt nút cho xe ra.
   * 🔴 **BÁO ĐỎ (Cảnh báo lệch biển số):** Nếu phát hiện biển số xe khác với phiếu -> Báo đỏ cảnh báo, tự động khóa nút mở cổng để bảo vệ chặn xe lại xử lý.
4. **Mở cổng:** Bấm **[ 💰 XÁC NHẬN THU TIỀN, XE RA & MỞ BARIE ]** để kết thúc phiên gửi, Barie mở và doanh thu tự động ghi nhận vào CSDL.
