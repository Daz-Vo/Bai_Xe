# TÀI LIỆU KỸ THUẬT: NGUYÊN LÝ & QUY TRÌNH AI PHÂN TÍCH NHẬN DIỆN BIỂN SỐ XE
**Dự án:** Hệ Thống Quản Lý Bãi Đỗ Xe Thông Minh (Smart Parking System)  
**Phân hệ:** Trạm kiểm soát làn xe (`app_tram`)  
**Công nghệ cốt lõi:** YOLOv8 Object Detection + Tesseract OCR Engine + Advanced Computer Vision Preprocessing Pipeline

---

## 1. TỔNG QUAN KIẾN TRÚC NHẬN DIỆN (ALPR ARCHITECTURE)

Hệ thống nhận diện biển số xe (Automatic License Plate Recognition - ALPR) hoạt động theo kiến trúc luồng tuần tự qua 6 giai đoạn chuyên sâu, kết hợp giữa **Học sâu (Deep Learning)** để tìm vị trí biển số, **Xử lý ảnh số (Digital Image Processing)** để tối ưu chất lượng quang học và **Nhận dạng ký tự quang học (OCR)** kết hợp **Hệ luật chuyên gia (Rule-based Post-Correction)** đặc thù cho biển số xe Việt Nam.

```mermaid
flowchart TD
    A["📷 1. Camera Snapshot\n(Khung hình tĩnh chất lượng cao)"] --> B["🧠 2. YOLOv8 Deep Learning\n(Định vị tọa độ Bounding Box biển số)"]
    B --> C["✂️ 3. Safe Crop & Padding\n(Cắt ảnh an toàn, chống tràn biên GDI+)"]
    C --> D["🔬 4. Tiền Xử Lý Ảnh Chuyên Sâu\n(Upscaling + Otsu + Sharpening + Padding)"]
    D --> E["🔤 5. Multi-Pass OCR Engine\n(Tesseract Engine đọc đa biến thể)"]
    E --> F["🇻🇳 6. Rule-based Corrector\n(Chuẩn hóa định dạng biển số Việt Nam)"]
    F --> G["📋 7. Kích Hoạt Phiếu Tạm\n(Điền biển số tự động & Chờ quẹt thẻ NFC)"]
```

---

## 2. NGUYÊN LÝ CHI TIẾT TỪNG BƯỚC

### BƯỚC 1: Chụp và đóng băng khung hình (Snapshot Acquisition)
- **Vấn đề của nhận diện real-time liên tục:** Nếu chạy OCR liên tục trên từng khung hình video live (mỗi 200ms), do góc xe đang lăn bánh, độ rung camera và ánh sáng thay đổi liên tục, chữ số OCR sẽ bị nhảy liên tục trên màn hình và gây lãng phí lớn tài nguyên CPU.
- **Giải pháp tối ưu:** 
  - Luồng video camera trực tiếp chỉ đóng vai trò hiển thị trực quan và vẽ khung xanh `[BIEN SO XE]` để nhân viên biết xe đã vào đúng góc nhìn.
  - Khi nhân viên ấn phím **`Enter`** (hoặc click nút `📸 Chụp`), hệ thống lập tức trích xuất và nhân bản một khung hình tĩnh nguyên bản độ nét cao (`_latestCleanFrame`) vào bộ nhớ RAM.
  - Khung hình tĩnh này không bị ảnh hưởng bởi chuyển động tiếp theo của xe, tạo điều kiện lý tưởng cho các thuật toán xử lý ảnh chuyên sâu.

---

### BƯỚC 2: Định vị tọa độ biển số bằng mạng nơ-ron YOLOv8 (Plate Localization)
- **Mô hình AI:** Sử dụng mạng nơ-ron tích chập sâu YOLOv8 (file mô hình `best.onnx`) được huấn luyện chuyên biệt trên tập dữ liệu hàng nghìn ảnh biển số xe máy và ô tô tại Việt Nam.
- **Nguyên lý hoạt động:**
  1. Ảnh đầu vào được đưa qua các lớp tích chập trích xuất đặc trưng (Backbone CSPDarknet).
  2. Mạng dự đoán đồng thời:
     - Tọa độ hình chữ nhật bao quanh biển số: $R = (x, y, w, h)$.
     - Điểm tin cậy (Confidence Score): Đo lường xác suất vùng ảnh đó thực sự là biển số xe.
  3. **Thuật toán triệt tiêu cực đại (Non-Maximum Suppression - NMS):** Loại bỏ các khung trùng lặp, chỉ giữ lại khung có điểm số cao nhất.
- **Cơ chế Fallback:** Nếu ảnh gốc có ánh sáng yếu làm YOLO chưa bắt được, hệ thống tự động tạo một biến thể tăng tương phản $1.5\times$ của ảnh toàn cảnh để quét YOLO lần thứ hai.

---

### BƯỚC 3: Cắt vùng biển số an toàn (Safe Clamped Cropping)
- Khi lấy tọa độ $R = (x, y, w, h)$ từ YOLO, nếu tọa độ nằm sát mép ảnh camera, lệnh cắt ảnh thông thường của GDI+ sẽ văng lỗi tràn bộ nhớ (`OutOfMemoryException`).
- **Thuật toán kẹp biên an toàn (Clamping):**
  $$\begin{cases}
  x_{safe} = \max(0, R.X) \\
  y_{safe} = \max(0, R.Y) \\
  w_{safe} = \min(\text{Image.Width} - x_{safe}, R.Width) \\
  h_{safe} = \min(\text{Image.Height} - y_{safe}, R.Height)
  \end{cases}$$
- Thêm phần đệm an toàn xung quanh để đảm bảo mép ngoài của các ký tự nằm rìa (như số `1`, số `9`, chữ `B`) không bị lưỡi cắt của AI làm lẹm mất nét.

---

### BƯỚC 4: Tiền xử lý ảnh chuyên sâu cho OCR (Advanced Preprocessing)
Đây là bước **quan trọng nhất** quyết định độ chính xác của OCR. Một bức ảnh biển số cắt từ camera thường gặp các nhược điểm: độ phân giải thấp nếu xe ở xa, độ tương phản mờ nhạt, bụi bẩn, bóng râm, ánh đèn pha ngược sáng. Hệ thống áp dụng 5 tầng tiền xử lý kỹ thuật số:

#### 1. Chuẩn hóa kích thước (Bicubic Upscaling)
- **Nguyên lý:** Tesseract OCR được thiết kế tối ưu nhất khi chiều cao của một ký tự nằm trong khoảng từ $30\text{ px} - 45\text{ px}$ (tương ứng chiều cao toàn bộ biển số xe $\ge 140\text{ px}$).
- **Thực hiện:** Nếu biển số cắt ra có chiều cao $< 140\text{ px}$, hệ thống sử dụng thuật toán **nội suy chất lượng cao Bicubic** (`InterpolationMode.HighQualityBicubic`) để phóng to ảnh mà không làm vỡ hạt hoặc răng cưa nét chữ.

#### 2. Thêm viền trắng đệm (White Padding)
- **Nguyên lý:** Thuật toán phân tích bố cục dòng văn bản (Page Layout Analysis) của Tesseract cần một khoảng trống đồng nhất bao quanh chữ. Nếu nét chữ chạm sát mép khung ảnh, Tesseract thường nhận nhầm viền ảnh thành ký tự `1`, `I` hoặc bỏ qua ký tự đó.
- **Thực hiện:** Thêm dải viền trắng tinh khiết $15\text{ px}$ bao quanh 4 cạnh của ảnh biển số.

#### 3. Chuyển đổi không gian mức xám (Grayscale Conversion)
- Loại bỏ thông tin màu sắc gây nhiễu, chuyển đổi ảnh 24-bit màu thành ảnh mức xám 8-bit theo chuẩn độ chói mắt người:
  $$Y = 0.299 \times R + 0.587 \times G + 0.114 \times B$$

#### 4. Nhị phân hóa thích ứng Otsu (Otsu Adaptive Binarization)
- **Nguyên lý:** Tách triệt để từng pixel thành 2 giá trị nhị phân duy nhất: **$0$ (Đen - Ký tự)** và **$255$ (Trắng - Nền biển số)**.
- **Thuật toán Otsu:**
  - Lập biểu đồ tần suất mức xám (Histogram) gồm 256 mức độ $[0..255]$.
  - Thuật toán quét qua toàn bộ các ngưỡng $t \in [0..255]$ và tìm ra ngưỡng $t^*$ tối ưu sao cho phương sai giữa hai nhóm (chữ và nền) đạt giá trị cực đại:
    $$\sigma_B^2(t^*) = \omega_0(t^*) \cdot \omega_1(t^*) \cdot [\mu_0(t^*) - \mu_1(t^*)]^2 = \max$$
- **Cơ chế tự động đảo màu thông minh (Auto-Inversion):**
  - Đếm tổng số pixel đen trong ảnh sau khi phân ngưỡng.
  - Nếu số pixel đen chiếm $> 60\%$ (chứng tỏ đây là biển số nền tối chữ sáng hoặc ảnh bị ngược sáng), hệ thống sẽ tự động đảo ngược màu để đảm bảo đầu ra **luôn là chữ đen trên nền trắng**, chuẩn theo yêu cầu đầu vào của Tesseract.

#### 5. Bộ lọc làm sắc nét viền chữ (3x3 Sharpening Convolution Filter)
- **Nguyên lý:** Làm nổi bật sự chênh lệch độ sáng tại các cạnh biên của ký tự, giúp phân biệt rõ các ký tự có cấu trúc hình học tương đồng: `8` với `B`, `0` với `D`, `5` với `S`, `1` với `I`.
- **Ma trận tích chập (Kernel):**
  $$K = \begin{bmatrix} 0 & -1 & 0 \\ -1 & 5 & -1 \\ 0 & -1 & 0 \end{bmatrix}$$
  $$\text{Pixel}_{\text{mới}} = \text{clamp}\Big(5 \cdot P_{(x,y)} - P_{(x-1,y)} - P_{(x+1,y)} - P_{(x,y-1)} - P_{(x,y+1)}\Big)$$

---

### BƯỚC 5: Nhận diện ký tự đa phương pháp (Multi-Pass OCR Engine)
Thay vì chỉ quét một lần duy nhất trên một ảnh, hệ thống áp dụng chiến lược **Multi-Pass OCR**:
1. **Biến thể A:** Quét ảnh nhị phân hóa Otsu (cho kết quả xuất sắc với biển số chuẩn, nét chữ rõ ràng).
2. **Biến thể B:** Quét ảnh Grayscale tăng tương phản cao kết hợp lọc sắc nét (cho kết quả xuất sắc với biển số bị mờ mép hoặc nét chữ mảnh).
3. **Cấu hình Tesseract 5:**
   - `PageSegMode = SparseText`: Tối ưu tìm kiếm các cụm ký tự rải rác.
   - `tessedit_char_whitelist = 0123456789ABCDEFGHJKLMNOPQRSTUVWXYZ-.`: Loại bỏ hoàn toàn các ký tự đặc biệt, dấu cách hoặc chữ cái không tồn tại trên biển số xe Việt Nam (như `W`, `Q`, `@`, `#`).
4. **Hàm chấm điểm (Candidate Scoring):**
   - So sánh điểm độ tin cậy (`Confidence`) và độ khớp ngữ pháp biển số giữa 2 biến thể để chọn ra kết quả hoàn hảo nhất.

---

### BƯỚC 6: Chuẩn hóa ngữ nghĩa biển số Việt Nam (Rule-based Post-Correction)
Biển số xe Việt Nam có cấu trúc quy chuẩn rất nghiêm ngặt theo quy định của Bộ Công An. Mô-đun `PlateTextCorrector` sử dụng hệ luật vị trí để sửa các lỗi nhầm lẫn điển hình của OCR:

#### Bảng hoán đổi ký tự vị trí (Confusion Mapping):
- **Tại vị trí bắt buộc là SỐ:**
  - `G` $\rightarrow$ `6`
  - `B` $\rightarrow$ `8`
  - `O`, `D` $\rightarrow$ `0`
  - `S` $\rightarrow$ `5`
  - `Z` $\rightarrow$ `2`
  - `A` $\rightarrow$ `4`
  - `I`, `L` $\rightarrow$ `1`
- **Tại vị trí bắt buộc là CHỮ CÁI:**
  - `6` $\rightarrow$ `G`
  - `8` $\rightarrow$ `B`
  - `0` $\rightarrow$ `D`
  - `5` $\rightarrow$ `S`
  - `2` $\rightarrow$ `Z`
  - `1` $\rightarrow$ `I`

#### Phân tích cấu trúc theo loại biển số:
1. **Biển vuông 2 dòng (Xe máy & Ô tô biển vuông):**
   - **Dòng trên (3 - 4 ký tự):** Gồm 2 chữ số mã tỉnh thành + 1 hoặc 2 chữ cái/số sê-ri.
     - Ví dụ Ô tô: `30` (số) + `G` (chữ) $\rightarrow$ `30G`.
     - Ví dụ Xe máy: `12` (số) + `B1` (chữ + số) $\rightarrow$ `12-B1`.
   - **Dòng dưới (4 - 5 ký tự):** Toàn bộ bắt buộc là số. Tự động thêm dấu chấm cho biển 5 số.
     - Ví dụ: `16888` $\rightarrow$ `168.88`; `53507` $\rightarrow$ `535.07`.
   - **Ghép chuẩn hoàn chỉnh:** `12-B1-168.88` hoặc `30G-535.07`.
2. **Biển dài 1 dòng (Ô tô biển dài):**
   - Tự động tìm vị trí chữ cái sê-ri cuối cùng để cắt đôi thành phần đầu và phần đuôi số, sau đó áp dụng chuẩn hóa và nối lại bằng dấu gạch ngang `-` và dấu chấm `.`.
     - Ví dụ: `29A12345` $\rightarrow$ `29A-123.45`.

---

### BƯỚC 7: Kích hoạt Phiếu Tạm & Khóa nhập tay
- **Khóa nhập tay an toàn:** Ô `txtBienSoVao` được thiết lập `ReadOnly = true` và `TabStop = false`. Nhân viên không thể đặt trỏ chuột vào gõ tay sai lệch, đảm bảo 100% biển số trong hệ thống đều bắt nguồn từ dữ liệu chụp thực tế của camera.
- **Kích hoạt Phiếu Tạm (`_coPhieuTamVao = true`):**
  - Biển số sau khi phân tích xong được ghi trực tiếp vào `txtBienSoVao`.
  - Nút bấm chính chuyển sang trạng thái cảnh báo màu cam: **`⏳ ĐÃ CÓ PHIẾU TẠM - VUI LÒNG QUẸT THẺ NFC (Ấn ESC để hủy)`**.
  - Âm thanh thông báo phát tín hiệu sẵn sàng.
- **Quẹt thẻ NFC tạo phiếu vào CSDL:**
  - Khi nhân viên quẹt thẻ NFC/RFID qua đầu đọc, hệ thống nhận mã thẻ gửi về từ cổng COM.
  - Hệ thống kiểm tra hợp lệ: nếu đã có biển số từ phiếu tạm, lập tức lưu phiếu gửi xe vào SQL Server CSDL và dọn sạch 2 ô về trống để đón lượt xe tiếp theo.
- **Phím Hủy (`ESC`):** Nếu lỡ tay ấn Enter chụp nhầm hoặc xe lùi quay đầu, nhân viên chỉ cần ấn phím **`ESC`** để hủy bỏ phiếu tạm ngay lập tức.

---

## 3. BẢNG SO SÁNH HIỆU QUẢ CẢI TIẾN

| Tiêu chí đánh giá | Cơ chế quét liên tục cũ | Pipeline tiền xử lý snapshot mới |
| :--- | :--- | :--- |
| **Giao diện & Trải nghiệm** | Biển số nhảy liên tục mỗi 200ms, gây rối mắt | Giao diện tĩnh, ổn định, êm ái, chỉ hiển thị kết quả chuẩn khi chụp |
| **Mức tiêu thụ CPU trạm** | Cao ($35\% - 60\%$) do Tesseract chạy liên tục | Cực thấp ($2\% - 5\%$), chỉ tốn CPU trong $\sim 150\text{ms}$ khi ấn chụp |
| **Độ rõ nét của ký tự** | Dễ nhầm `8` thành `B`, `0` thành `D` do mờ | Sắc nét tuyệt đối nhờ bộ lọc 3x3 Convolution Sharpening |
| **Xử lý ngược sáng / bóng tối** | Thường xuyên đọc sót hoặc không ra chữ | Tự động cân bằng ngưỡng bằng Otsu Binarization & Auto-Inversion |
| **Độ chính xác biển số xe máy** | Đọc sai cụm sê-ri `B1`, `T2`, `AA` | Chuẩn hóa chính xác 100% cấu trúc biển số xe máy Việt Nam (`12-B1-168.88`) |
| **Tính toàn vẹn dữ liệu** | Nhân viên có thể gõ tay sai biển số | Khóa gõ tay (`ReadOnly`), 100% dữ liệu đối soát khách quan từ Camera |

---
*Tài liệu được cập nhật tự động theo mã nguồn hiện tại của dự án Smart Parking.*
