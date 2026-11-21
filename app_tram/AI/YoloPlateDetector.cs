using System;
using System.Drawing;
using System.IO;
using Yolov8Net;

namespace app_tram.AI
{
    /// <summary>
    /// Tải model YOLOv8 (best.onnx) và detect vùng chứa biển số trên ảnh.
    /// Trả về Rectangle của biển số có confidence cao nhất.
    /// </summary>
    public class YoloPlateDetector : IDisposable
    {
        private IPredictor? _predictor;
        private readonly string _onnxPath;
        private const int PaddingPx = 5;

        // Model này chỉ có 1 class
        private static readonly string[] Labels = { "license_plate" };

        public YoloPlateDetector(string onnxPath)
        {
            _onnxPath = onnxPath;
        }

        /// <summary>Lazy-load model lần đầu khi cần.</summary>
        private void EnsureLoaded()
        {
            if (_predictor != null) return;
            if (!File.Exists(_onnxPath)) return;
            _predictor = YoloV8Predictor.Create(_onnxPath, Labels);
        }

        /// <summary>
        /// Detect biển số trong ảnh Bitmap.
        /// Trả về Rectangle vị trí biển số (có padding), hoặc Rectangle.Empty nếu không tìm thấy.
        /// </summary>
        public Rectangle Detect(Bitmap bitmap)
        {
            EnsureLoaded();
            if (_predictor == null) return Rectangle.Empty;

            var predictions = _predictor.Predict(bitmap);
            if (predictions.Length == 0) return Rectangle.Empty;

            // Lấy prediction có score cao nhất
            var best = predictions[0];
            foreach (var p in predictions)
                if (p.Score > best.Score) best = p;

            if (best.Score < 0.40f) return Rectangle.Empty;

            var r = best.Rectangle;

            // Thêm padding để không cắt lẹm viền chữ
            int x = Math.Max(0, (int)r.X - PaddingPx);
            int y = Math.Max(0, (int)r.Y - PaddingPx);
            int w = Math.Min(bitmap.Width - x, (int)r.Width + PaddingPx * 2);
            int h = Math.Min(bitmap.Height - y, (int)r.Height + PaddingPx * 2);

            return new Rectangle(x, y, w, h);
        }

        /// <summary>
        /// Crop vùng biển số từ Bitmap theo Rectangle detect được.
        /// Trả về Bitmap đã crop (caller chịu trách nhiệm Dispose).
        /// Nếu rect là Empty, trả về clone của toàn bộ ảnh gốc.
        /// </summary>
        public Bitmap Crop(Bitmap bitmap, Rectangle rect)
        {
            if (rect == Rectangle.Empty) return (Bitmap)bitmap.Clone();
            int x = Math.Max(0, rect.X);
            int y = Math.Max(0, rect.Y);
            int w = Math.Min(bitmap.Width - x, rect.Width);
            int h = Math.Min(bitmap.Height - y, rect.Height);
            if (w <= 0 || h <= 0) return (Bitmap)bitmap.Clone();
            return bitmap.Clone(new Rectangle(x, y, w, h), bitmap.PixelFormat);
        }

        public void Dispose() => _predictor = null;
    }
}
