# HỆ THỐNG QUẢN LÝ BÃI ĐỖ XE THÔNG MINH (SMART PARKING SYSTEM)

> **Đồ án chuyên ngành** - Đề tài: Quản lý bãi đỗ xe thông minh bằng Thẻ từ/NFC kết hợp Nhận diện biển số xe (AI YOLOv8 + OCR), Trạm kiểm soát bảo vệ và Cổng Web Quản trị doanh thu & Vé tháng.

---

## 📌 1. Giới Thiệu & Kiến Trúc Dự Án

Hệ thống được thiết kế theo kiến trúc module hóa với các phân hệ hoạt động độc lập, đảm bảo độ ổn định cao và khả năng vận hành liên tục tại trạm kiểm soát:

1. **Cơ sở dữ liệu tập trung (Database):** Microsoft SQL Server (`hethong_baixe`), quản lý toàn bộ dữ liệu người dùng, loại xe, bảng giá, thẻ NFC, vé tháng định kỳ và các phiên gửi xe (`phien_gui_xe`).
2. **Cổng Web Quản Trị & Backend ([WebAdmin](WebAdmin)):** Ứng dụng ASP.NET Core (.NET 10) đóng vai trò trung tâm quản lý:
   - **Dashboard & Báo cáo:** Thống kê lượt xe, doanh thu hôm nay và biểu đồ doanh thu trực quan chuyển đổi linh hoạt theo **Tuần (7 ngày gần nhất)**, **Tháng** và **Năm**.
   - **Quản lý Vé Tháng:** Đăng ký, gia hạn, tạm khóa/mở khóa vé tháng cho cư dân. Một thẻ vé tháng có thể linh hoạt áp dụng cho **1 hoặc nhiều loại phương tiện** cùng lúc.
   - **Quản lý Thẻ NFC:** Quản lý danh mục mã thẻ NFC trong hệ thống, tìm kiếm thời gian thực.
   - **Cấu hình Bảng Giá:** Thiết lập giá vé linh hoạt theo loại phương tiện (Xe máy, Ô tô, Xe đạp/điện) theo hình thức Theo Lượt, Block Giờ, Phụ thu qua đêm và Giá vé tháng trọn gói.
   - **Tra cứu Lịch sử:** Tìm kiếm và lọc theo thời gian thực (realtime) biển số, mã thẻ, trạng thái xe Đang gửi / Đã ra.
3. **App Trạm Kiểm Soát Bảo Vệ ([app_tram](app_tram)):** Ứng dụng Desktop Windows Forms (.NET 10 WinForms với chế độ `[Design]` trực quan trong Visual Studio):
   - **Kiến trúc Trạm Đơn Làn (Single-Lane Architecture):** Mỗi cửa sổ ứng dụng WinForms chuyên trách duy nhất một làn: hoặc **Làn Vào (Check-In)** hoặc **Làn Ra (Check-Out)** và kết nối với duy nhất 1 camera tương ứng. Để quản lý cả hai làn cùng lúc trên một máy tính, trạm có thể mở song song 2 cửa sổ/tiến trình ứng dụng (hỗ trợ cờ dòng lệnh `--vao` và `--ra`).
   - **Xác thực nhân viên trực ca (Shift Authentication):** Yêu cầu nhân viên đăng nhập tài khoản trước khi vào ca trực ([FormDangNhap.cs](app_tram/FormDangNhap.cs), xác thực băm mật khẩu BCrypt từ bảng `nguoi_dung`). Tên và ID của nhân viên đăng nhập được gắn chặt với ca trực, tự động ghi nhận vào các cột `nhan_vien_vao_id` (khi tạo phiếu gửi xe ở làn vào) và `nhan_vien_ra_id` (khi thu tiền ở làn ra) trong bảng `phien_gui_xe` để truy vết trách nhiệm minh bạch.
   - **Thị giác máy tính & AI:** Tích hợp mô hình AI **YOLOv8** (`best.onnx`) kết hợp **Tesseract OCR** nhận diện biển số xe tự động theo thời gian thực.
   - **Camera giám sát an ninh liên tục (Always-on Camera):** Hỗ trợ cả Webcam USB vật lý lẫn Camera IP luồng mạng (RTSP). Camera luôn duy trì phát luồng trực tiếp liên tục trong suốt ca trực.
   - **Cơ chế đối soát biển số thông minh:** Tự động so khớp biển số lúc vào và lúc ra (Báo Xanh khớp biển số / Báo Đỏ cảnh báo lệch biển số chống mất cắp), tự động kích hoạt đóng/mở Barie.
   - **Tự động nhận diện Vé Tháng:** Tự động kiểm tra thẻ NFC quẹt vào có phải là vé tháng hợp lệ và còn hạn sử dụng hay không để miễn thu phí vãng lai.

---

## 🛠️ 2. Công Nghệ Sử Dụng

* **Nền tảng:** C# (.NET 10)
* **Cơ sở dữ liệu:** Microsoft SQL Server (Hỗ trợ SQL Server 2016 trở lên, SQL Server Express, LocalDB)
* **ORM:** Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`)
* **Xác thực & Bảo mật:** JWT Bearer & BCrypt Password Hashing (áp dụng đồng bộ cả trên WebAdmin lẫn App Trạm)
* **Desktop UI:** Windows Forms (.NET 10 WinForms, giao diện Command Center hiện đại, Dark Theme, hỗ trợ thiết kế kéo thả `[Design]`)
* **Thị giác máy tính & AI:**
  - `OpenCvSharp4` & `OpenCvSharp4.Extensions`: Thu nhận luồng video và xử lý ảnh (Grayscale, Adaptive Thresholding, Deskewing).
  - `Microsoft.ML.OnnxRuntime` & `Yolov8.Net`: Chạy mô hình suy luận YOLOv8 (`best.onnx`) phát hiện vùng biển số xe.
  - `Tesseract`: Trích xuất ký tự chữ và số từ vùng biển số xe.
* **Web UI:** HTML5, CSS3, FontAwesome 6, Chart.js (vẽ biểu đồ doanh thu).

---

## 📂 3. Cấu Trúc Thư Mục Dự Án

```text
DoAnChuyenNganh/
├── .gitignore                         # Loại trừ file rác, bin/obj, cấu hình cục bộ khi push GitHub
├── HeThongQuanLyBaiXe.slnx            # Solution Visual Studio quản lý toàn bộ dự án
├── README.md                          # Tài liệu hướng dẫn cài đặt và vận hành chi tiết
├── NapDuLieuAo_BieuDo.sql             # Script SQL tạo dữ liệu giả lập mẫu vẽ biểu đồ doanh thu
│
├── WebAdmin/                          # CỔNG WEB QUẢN TRỊ & BACKEND (ASP.NET Core)
│   ├── Controllers/                   # API Controllers (Tram, TheNfc, BangGia, VeThang, BaoCao, XacThuc)
│   ├── Data/                          # BaiXeDbContext & Cơ chế tự động Migration CSDL
│   ├── DTOs/                          # Data Transfer Objects (BaiXeDtos)
│   ├── Entities/                      # Entity CSDL (NguoiDung, LoaiXe, BangGia, TheNfc, VeThang, PhienGuiXe)
│   ├── Services/                      # Nghiệp vụ tính tiền (TinhTienService), TokenService
│   ├── wwwroot/                       # Giao diện Web Admin Dashboard (index.html)
│   ├── appsettings.json               # Cấu hình chuỗi kết nối SQL Server và JWT Key
│   └── WebAdmin.csproj                # File cấu hình Project WebAdmin
│
└── app_tram/                          # ỨNG DỤNG TRẠM BẢO VỆ ĐƠN LÀN (WinForms Desktop)
    ├── AI/                            # Module AI nhận diện biển số xe
    │   ├── YoloPlateDetector.cs       # Phát hiện khung biển số bằng model YOLOv8
    │   ├── ImagePreprocessor.cs       # Tiền xử lý ảnh (cắt, lọc nhiễu, cân bằng sáng)
    │   ├── OcrReader.cs               # Nhận dạng ký tự biển số qua Tesseract OCR
    │   ├── PlateTextCorrector.cs      # Chuẩn hóa định dạng biển số xe Việt Nam
    │   └── LicensePlateScanner.cs     # Pipeline tích hợp luồng quét biển số
    ├── Hardware/                      # Module giao tiếp phần cứng (NFC Reader, Barie)
    ├── Models/                        # Model dữ liệu và cài đặt cấu hình trạm
    │   ├── CauHinhTram.cs             # Quản lý đọc/ghi cài đặt trạm (cauhinh_tram.json)
    │   └── KetQuaNhanDien.cs          # Model kết quả nhận diện biển số
    ├── Services/                      # Dịch vụ tầng dữ liệu & camera
    │   ├── TramKiemSoatDbService.cs   # Kết nối trực tiếp SQL Server xử lý nghiệp vụ vào/ra
    │   └── RtspCameraService.cs       # Kết nối và giải mã luồng Camera IP RTSP
    ├── FormDangNhap.cs                # Màn hình đăng nhập tài khoản nhân viên trực ca (BCrypt)
    ├── FormTramKiemSoat.cs            # Màn hình chính trạm kiểm soát đơn làn (quản lý ca trực, khung video)
    ├── FormTramKiemSoat.LanVao.cs     # Luồng xử lý nghiệp vụ Làn Vào (Check-In)
    ├── FormTramKiemSoat.LanRa.cs      # Luồng xử lý nghiệp vụ Làn Ra (Check-Out)
    ├── FormCaiDat.cs                  # Cửa sổ cấu hình chế độ Làn, thiết bị Camera, cổng USB đầu đọc thẻ
    ├── Program.cs                     # Điểm khởi chạy (hỗ trợ cờ --vao, --ra và vòng lặp ca trực)
    ├── best.onnx                      # File weights mô hình YOLOv8 nhận diện biển số
    ├── tessdata/                      # Thư mục dữ liệu ngôn ngữ Tesseract OCR (eng.traineddata)
    ├── appsettings.json               # Cấu hình chuỗi kết nối SQL Server cho App Trạm
    └── app_tram.csproj                # File cấu hình Project Desktop WinForms
```

---

## 🚀 4. Hướng Dẫn Từng Bước Sau Khi Clone Dự Án Về Máy

### 📋 Yêu cầu môi trường tiên quyết:
* **Hệ điều hành:** Windows 10/11 (khuyên dùng để chạy WinForms và Webcam vật lý).
* **.NET SDK:** Phiên bản **.NET 10** (hoặc cài đặt qua Visual Studio 2026/2022 mới nhất).
* **Hệ quản trị CSDL:** Microsoft SQL Server (Bản SQL Server Express, Developer hoặc Enterprise).

---

### 🔹 BƯỚC 1: Clone dự án từ GitHub về máy
Mở Terminal (PowerShell hoặc CMD) và gõ lệnh:
```powershell
git clone <URL_REPO_CUA_BAN>
cd DoAnChuyenNganh
```

---

### 🔹 BƯỚC 2: Cấu hình chuỗi kết nối SQL Server (Connection String)
> ⚠️ **LƯU Ý QUAN TRỌNG:** Để bảo mật và tránh lộ mật khẩu khi đẩy lên GitHub, chuỗi kết nối mặc định trong dự án để **TRỐNG (`""`)**. Bạn cần điền thông tin kết nối SQL Server của máy tính bạn vào 2 file cấu hình dưới đây:

Mở 2 file:
1. `WebAdmin/appsettings.json`
2. `app_tram/appsettings.json`

Tìm đến khối `"ConnectionStrings"` và điền chuỗi kết nối phù hợp:

#### 👉 Cách 1: Sử dụng Windows Authentication (Khuyên dùng khi chạy trên máy cá nhân - Không cần mật khẩu)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=hethong_baixe;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```
*(Nếu máy bạn cài bản SQL Server mặc định không có instance `SQLEXPRESS`, bạn chỉ cần thay `Server=.\\SQLEXPRESS` thành `Server=localhost` hoặc `Server=.`).*

#### 👉 Cách 2: Sử dụng SQL Server Authentication (Tài khoản `sa`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=hethong_baixe;User Id=sa;Password=MatKhauSqlCuaBan;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```

> 💡 *Mẹo:* Bạn nên dán cùng 1 chuỗi kết nối này vào cả 2 file `WebAdmin/appsettings.json` và `app_tram/appsettings.json` để Cổng Web và Ứng dụng Trạm cùng chia sẻ một cơ sở dữ liệu `hethong_baixe`.

---

### 🔹 BƯỚC 3: Tự động khởi tạo Cơ sở dữ liệu (Database Migration & Seeding)
Dự án đã tích hợp sẵn cơ chế **Tự Động Tạo CSDL & Áp Dụng Migration**. Bạn **KHÔNG CẦN** phải tạo bảng hay viết câu lệnh SQL nào.

Mở Terminal tại thư mục gốc dự án và chạy lệnh sau:
```powershell
dotnet run --project WebAdmin -- --khoi-tao-csdl
```

Hệ thống sẽ tự động:
1. Tạo Database `hethong_baixe` trên SQL Server nếu chưa có.
2. Tự động tạo toàn bộ các bảng: `nguoi_dung`, `loai_xe`, `bang_gia`, `the_nfc`, `ve_thang`, `phien_gui_xe`.
3. Tự động nạp sẵn dữ liệu ban đầu:
   - Tài khoản Quản trị viên (`admin`) và Nhân viên ca trực (`nhanvien1`).
   - Danh mục loại xe: Xe máy, Xe ô tô 4-7 chỗ, Xe đạp / Xe điện.
   - Bảng giá gửi xe chi tiết cho từng loại xe.

---

### 🔹 BƯỚC 4 (Tùy chọn): Nạp dữ liệu giả lập để vẽ biểu đồ và xem báo cáo ngay
Sau khi khởi tạo CSDL ở Bước 3, hệ thống đã sẵn sàng hoạt động nhưng chưa có nhiều phiên xe cũ để vẽ biểu đồ. 
Nếu bạn muốn có ngay **1.000+ lượt xe ra/vào mẫu**, đầy đủ doanh thu theo **Tuần**, **Tháng 11**, **Năm 2026** và các năm trước:

* **Cách 1 (Bằng SQL Server Management Studio - SSMS):**
  - Mở file [NapDuLieuAo_BieuDo.sql](NapDuLieuAo_BieuDo.sql) trong SSMS.
  - Bấm nút **Execute** (hoặc phím `F5`).
* **Cách 2 (Bằng dòng lệnh CMD/PowerShell):**
  - Nếu dùng Windows Authentication:
    ```powershell
    sqlcmd -S ".\SQLEXPRESS" -d hethong_baixe -E -i "NapDuLieuAo_BieuDo.sql"
    ```
  - Nếu dùng tài khoản sa:
    ```powershell
    sqlcmd -S ".\SQLEXPRESS" -U sa -P "MatKhauCuaBan" -d hethong_baixe -C -i "NapDuLieuAo_BieuDo.sql"
    ```

---

### 🔹 BƯỚC 5: Khởi chạy Cổng Web Quản Trị & Backend ([WebAdmin](WebAdmin))
Mở cửa sổ Terminal thứ nhất:
```powershell
dotnet run --project WebAdmin
```
* Mở trình duyệt web truy cập địa chỉ: **`https://localhost:7169`** (hoặc `http://localhost:5125`).
* Đăng nhập bằng tài khoản Quản trị:
  - **Tên đăng nhập:** `admin`
  - **Mật khẩu:** `admin123`
* Các tính năng chính trên Web:
  - **Tổng Quan:** Xem thẻ KPI số xe đang gửi, xe vào/ra hôm nay, doanh thu hôm nay và biểu đồ động theo Tuần / Tháng / Năm.
  - **Lịch Sử Xe Vào / Ra:** Tra cứu lượt xe, xem hình ảnh xe, tìm kiếm biển số theo thời gian thực (tự động load không cần bấm nút).
  - **Quản Lý Vé Tháng:** Đăng ký vé tháng theo loại xe (hỗ trợ tích chọn nhiều xe), gia hạn, tạm khóa vé.
  - **Cấu Hình Bảng Giá:** Sửa mức phí gửi xe theo lượt, theo giờ, qua đêm và vé tháng.
  - **Quản Lý Thẻ NFC:** Quản lý kho thẻ, cấp thẻ mới.

---

### 🔹 BƯỚC 6: Khởi chạy Ứng dụng Trạm Bảo Vệ ([app_tram](app_tram))
Mở cửa sổ Terminal thứ hai:

#### 1. Khởi chạy Làn Vào (Check-In):
```powershell
dotnet run --project app_tram -- --vao
```

#### 2. Khởi chạy Làn Ra (Check-Out):
```powershell
dotnet run --project app_tram -- --ra
```

> 💡 **Chạy song song cả 2 làn trên cùng một máy:**
> Mở 2 cửa sổ terminal riêng biệt và chạy song song lệnh `--vao` và `--ra`. Trạm vào và trạm ra sẽ hoạt động độc lập và cùng tương tác với chung một database.

#### 3. Đăng nhập ca trực:
- Hộp thoại đăng nhập xuất hiện, nhập tài khoản nhân viên trực ca:
  - **Tên đăng nhập:** `nhanvien1`
  - **Mật khẩu:** `123456`
- Sau khi đăng nhập, tiêu đề ứng dụng sẽ hiển thị tên nhân viên trực và kết nối CSDL thành công.

---

## ⚙️ 5. Cài Đặt Thiết Bị Trạm Kiểm Soát (Camera & Đầu Đọc Thẻ)

1. Bấm nút **⚙ Cài Đặt** trên thanh tiêu đề của App Trạm.
2. Hộp thoại cấu hình hỗ trợ:
   - **Chức năng làn:** Đổi nhanh giữa Làn Vào hoặc Làn Ra.
   - **Nguồn Camera:** Chọn Webcam USB cắm vào laptop/máy trạm, hoặc nhập luồng IP Camera RTSP (`rtsp://admin:pass@ip:554/...`). Bấm *"Thử kết nối Camera"* để xem hình ảnh thử.
   - **Cổng USB Đầu đọc thẻ NFC:** Chọn cổng COM ảo hoặc để mặc định chế độ giả lập quẹt thẻ phím tắt.
3. Bấm **💾 LƯU CẤU HÌNH** để áp dụng ngay lập tức mà không cần khởi động lại app.

---

## 🎮 6. Quy Trình Vận Hành Tại Cổng Trạm

```mermaid
flowchart TD
    A([Nhân viên Đăng nhập ca trực]) --> B{Chế độ trạm}
    
    subgraph LAN_VAO ["🟢 QUY TRÌNH LÀN VÀO (CHECK-IN)"]
        B -->|Làn Vào| C1[Xe dừng trước cổng vào]
        C1 --> C2[Camera AI tự động quét biển số]
        C2 --> C3[Quẹt thẻ NFC]
        C3 --> C4["Tạo phiếu gửi xe\n(Ghi nhận nhan_vien_vao_id)"]
        C4 --> C5[Mở Barie cổng Vào cho xe vào bãi]
    end

    subgraph LAN_RA ["🔴 QUY TRÌNH LÀN RA (CHECK-OUT)"]
        B -->|Làn Ra| D1[Xe dừng trước cổng ra]
        D1 --> D2[Khách quẹt trả thẻ NFC]
        D2 --> D3[Camera AI quét biển số lúc ra]
        D3 --> D4{Đối soát biển số Vào - Ra}
        D4 -->|Khớp biển số| D5["🟢 Báo xanh: Khớp biển số\nTự động tính tiền (0đ nếu vé tháng)"]
        D4 -->|Lệch biển số| D6["🔴 Báo đỏ: Lệch biển số\nKhóa Barie & Cảnh báo an ninh"]
        D5 --> D7["Thu tiền & Xác nhận xe ra\n(Ghi nhận nhan_vien_ra_id)"]
        D7 --> D8[Mở Barie cổng Ra cho xe rời bãi]
    end

    C5 --> E([Bàn giao ca / Đăng xuất])
    D8 --> E
```

---

## 🔑 7. Danh Sách Tài Khoản Mặc Định

| Tên đăng nhập | Mật khẩu | Họ và tên | Vai trò | Quyền hạn |
| :--- | :--- | :--- | :--- | :--- |
| `admin` | `admin123` | Quản Trị Viên | **Admin** | Đăng nhập WebAdmin, quản lý toàn bộ hệ thống, bảng giá, thẻ, vé tháng và báo cáo doanh thu |
| `nhanvien1` | `123456` | Nhân Viên Trực Cổng 1 | **NhanVien** | Đăng nhập App Trạm kiểm soát bảo vệ trực ca xe vào/ra |

---

## 📄 Bản Quyền & Giấy Phép
Dự án được xây dựng phục vụ môn học **Đồ án chuyên ngành** ngành Công nghệ Thông tin / Kỹ thuật Phần mềm. Mọi đóng góp và mã nguồn đều tuân thủ giấy phép học tập và nghiên cứu.
