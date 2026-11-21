using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using Tesseract;

namespace app_tram.AI
{
    /// <summary>
    /// Điều phối toàn bộ pipeline nhận diện biển số:
    /// Snapshot → YOLO Plate Detection (với HintRect fallback) → Cắt biển số →
    /// Chuẩn hóa dải sáng động (Min-Max Normalization) → Bicubic Upscaling → White Padding →
    /// Đa phương thức OCR (Multi-Pass với SingleBlock & SparseText) → Sửa lỗi ký tự → ScanResult
    /// </summary>
    public class LicensePlateScanner
    {
        private readonly YoloPlateDetector _yolo;
        private readonly OcrReader _ocr;

        public LicensePlateScanner(string onnxPath, string tessdataPath)
        {
            _yolo = new YoloPlateDetector(onnxPath);
            _ocr = new OcrReader(tessdataPath);
        }

        /// <summary>
        /// Quét biển số chuyên sâu từ ảnh chụp tĩnh (Snapshot) với toàn bộ tiền xử lý ảnh nâng cao.
        /// Chạy đa phương thức (Multi-Pass) để đạt độ chính xác cao nhất cho AI.
        /// Cho phép truyền hintRect từ LiveTracker để dự phòng nếu YOLO trên frame snapshot bị lệch.
        /// </summary>
        public ScanResult ScanWithAdvancedPreprocessing(Bitmap snapshot, Rectangle? hintRect = null)
        {
            // Bước 1: Phát hiện vùng biển số bằng YOLO
            Rectangle yoloRect = _yolo.Detect(snapshot);

            // Dự phòng 1: Dùng toạ độ từ LiveTracker gần nhất nếu frame hiện tại chưa bắt được
            if (yoloRect == Rectangle.Empty && hintRect.HasValue && hintRect.Value != Rectangle.Empty)
            {
                yoloRect = hintRect.Value;
            }

            // Dự phòng 2: Thử detect trên ảnh đã chuẩn hóa tương phản
            if (yoloRect == Rectangle.Empty)
            {
                using Bitmap normFull = ImagePreprocessor.NormalizeContrast(snapshot);
                yoloRect = _yolo.Detect(normFull);
            }

            // NẾU YOLO KHÔNG PHÁT HIỆN ĐƯỢC VÙNG BIỂN SỐ:
            // Chắc chắn không có xe/biển số trong khung hình. Tuyệt đối không OCR trên toàn ảnh để tránh biển số ảo!
            if (yoloRect == Rectangle.Empty)
            {
                return new ScanResult
                {
                    PlateText = "(Không nhận diện được)",
                    Confidence = -1f,
                    BoundingBox = Rectangle.Empty
                };
            }

            // Bước 2: Cắt vùng biển số từ snapshot gốc
            using Bitmap plateRaw = _yolo.Crop(snapshot, yoloRect);

            // Bước 3: Tiền xử lý ảnh biển số chuyên sâu
            // 3.1. Chuẩn hóa dải sáng động (Min-Max Normalization) để chữ đen tuyền và nền trắng sáng rõ nét
            using Bitmap plateNorm = ImagePreprocessor.NormalizeContrast(plateRaw);

            // 3.2. Phóng to Bicubic chất lượng cao (tối thiểu 160px chiều cao)
            using Bitmap plateResized = ImagePreprocessor.ResizeForOcr(plateNorm, minHeight: 160);

            // 3.3. Thêm viền trắng đệm 15px để Tesseract không bị cắt lẹm viền chữ
            using Bitmap platePadded = ImagePreprocessor.AddWhitePadding(plateResized, padding: 15);

            // 3.4. Tạo biến thể nhị phân hóa Otsu sạch
            using Bitmap plateOtsu = ImagePreprocessor.ApplyOtsuBinarization(platePadded);

            // Bước 4: Chạy Multi-Pass OCR trên các biến thể
            ScanResult bestResult = new ScanResult
            {
                PlateText = "(Không nhận diện được)",
                Confidence = -1f,
                BoundingBox = yoloRect
            };

            var passes = new (Bitmap Img, PageSegMode Psm)[]
            {
                (platePadded, PageSegMode.SingleBlock), // Chuẩn nhất cho biển 1-2 dòng đồng nhất
                (platePadded, PageSegMode.SparseText),  // Dự phòng khi các dòng phân tách rời rạc
                (plateOtsu,   PageSegMode.SingleBlock), // Nhị phân hóa Otsu cho trường hợp tương phản cao
                (plateOtsu,   PageSegMode.SparseText),  // Otsu phân đoạn thưa
                (plateRaw,    PageSegMode.Auto)         // Fallback ảnh gốc không can thiệp
            };

            foreach (var (img, psm) in passes)
            {
                try
                {
                    var lines = _ocr.ReadLines(img, psm);
                    var candidate = PickBestPlate(lines, yoloRect);

                    if (candidate.PlateText != "(Không nhận diện được)")
                    {
                        if (bestResult.PlateText == "(Không nhận diện được)" || candidate.Confidence > bestResult.Confidence)
                        {
                            bestResult = candidate;
                        }
                    }
                }
                catch { }
            }

            return bestResult;
        }

        /// <summary>
        /// Quét biển số từ Bitmap đầu vào bằng quy trình tiền xử lý ảnh chuyên sâu.
        /// </summary>
        public ScanResult Scan(Bitmap bitmap)
        {
            return ScanWithAdvancedPreprocessing(bitmap);
        }

        /// <summary>
        /// Quét nhanh OCR dựa trên khung YOLO đã biết (Dùng dự phòng).
        /// </summary>
        public string ScanLive(Bitmap fullFrame, Rectangle yoloRect)
        {
            if (yoloRect == Rectangle.Empty) return "";
            var res = ScanWithAdvancedPreprocessing(fullFrame, yoloRect);
            return res.PlateText == "(Không nhận diện được)" ? "" : res.PlateText;
        }

        private ScanResult PickBestPlate(
            List<(string Text, Tesseract.Rect Box, float Confidence)> lines,
            Rectangle yoloRect)
        {
            string bestPlate = "";
            Tesseract.Rect bestBox = default;
            float bestScore = -1f;

            // --- Ưu tiên 1: Biển vuông 2 dòng (VD: "30G" trên "53507" hoặc "12-B1" trên "168.88") ---
            for (int i = 0; i < lines.Count; i++)
            {
                for (int j = 0; j < lines.Count; j++)
                {
                    if (i == j) continue;
                    var top = lines[i];
                    var bottom = lines[j];

                    // bottom phải nằm dưới top
                    if (bottom.Box.Y1 < top.Box.Y1) continue;

                    string topClean = Regex.Replace(top.Text, @"[^A-Z0-9]", "");
                    string bottomClean = Regex.Replace(bottom.Text, @"[^A-Z0-9]", "");

                    // Xử lý nếu dòng trên dính ký tự rác mép viền (VD: "I12B1" -> "12B1")
                    if (topClean.Length > 4 && topClean.Length <= 6)
                    {
                        string sub = topClean.Substring(topClean.Length - 4);
                        if (Regex.IsMatch(sub, @"^[0-9]{2}[A-Z][0-9A-Z]$"))
                            topClean = sub;
                    }

                    // Dòng trên: 3-4 ký tự (VD: "30G", "12B1")
                    // Dòng dưới: 4-5 ký tự (VD: "53507", "16888", "1688")
                    if (!Regex.IsMatch(topClean, @"^[0-9A-Z]{3,4}$")) continue;
                    if (!Regex.IsMatch(bottomClean, @"^[0-9A-Z]{4,5}$")) continue;

                    string topFormatted = PlateTextCorrector.CorrectTopPart(topClean);
                    string bottomFormatted = PlateTextCorrector.CorrectBottomPart(bottomClean);

                    // Kiểm tra quy chuẩn biển số VN: Dòng trên phải bắt đầu bằng 2 số mã tỉnh (11-99)
                    if (!Regex.IsMatch(topFormatted, @"^[1-9][0-9]")) continue;

                    float score = (top.Confidence + bottom.Confidence) / 2f + 2000f;
                    if (score <= bestScore) continue;

                    bestScore = score;
                    bestPlate = topFormatted + "-" + bottomFormatted;

                    int x1 = Math.Min(top.Box.X1, bottom.Box.X1);
                    int y1 = Math.Min(top.Box.Y1, bottom.Box.Y1);
                    int x2 = Math.Max(top.Box.X2, bottom.Box.X2);
                    int y2 = Math.Max(top.Box.Y2, bottom.Box.Y2);
                    bestBox = new Tesseract.Rect(x1, y1, x2 - x1, y2 - y1);
                }
            }

            // --- Ưu tiên 2: Biển dài 1 dòng (VD: "30G53507" hoặc "29A12345") ---
            foreach (var line in lines)
            {
                string clean = Regex.Replace(line.Text, @"[^A-Z0-9]", "");
                if (!Regex.IsMatch(clean, @"^[0-9A-Z]{7,9}$")) continue;

                string formatted = PlateTextCorrector.CorrectFullPlate(clean);
                // Biển số Việt Nam hợp lệ luôn bắt đầu bằng 2 chữ số mã tỉnh (11-99):
                if (!Regex.IsMatch(formatted, @"^[1-9][0-9]")) continue;

                float score = line.Confidence + 1000f;
                if (score <= bestScore) continue;

                bestScore = score;
                bestPlate = formatted;
                bestBox = line.Box;
            }

            if (string.IsNullOrWhiteSpace(bestPlate))
                bestPlate = "(Không nhận diện được)";

            // Bounding box: ưu tiên toạ độ YOLO (chuẩn nhất)
            Rectangle finalBox = yoloRect != Rectangle.Empty
                ? yoloRect
                : new Rectangle(bestBox.X1, bestBox.Y1, bestBox.Width, bestBox.Height);

            return new ScanResult
            {
                PlateText = bestPlate,
                BoundingBox = finalBox,
                Confidence = bestScore
            };
        }
    }
}
