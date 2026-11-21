using System;
using System.Drawing;
using System.IO;
using Yolov8Net;

namespace app_tram.Hardware.Camera
{
    /// <summary>
    /// Chạy YOLO real-time trên luồng frame camera để tracking vị trí biển số liên tục.
    /// Giới hạn tần suất chạy (throttle) để tránh lag khung hình.
    /// </summary>
    public class LiveTracker
    {
        private IPredictor? _predictor;
        private readonly string _onnxPath;
        private readonly int _throttleMs;

        private DateTime _lastRunTime = DateTime.MinValue;

        /// <summary>Rectangle biển số được detect gần nhất (Empty nếu không tìm thấy).</summary>
        public Rectangle LastDetectedRect { get; private set; } = Rectangle.Empty;

        private static readonly string[] Labels = { "license_plate" };

        /// <param name="onnxPath">Đường dẫn tới file best.onnx</param>
        /// <param name="throttleMs">Khoảng cách tối thiểu giữa 2 lần chạy YOLO (ms). Mặc định 200ms.</param>
        public LiveTracker(string onnxPath, int throttleMs = 200)
        {
            _onnxPath = onnxPath;
            _throttleMs = throttleMs;
        }

        /// <summary>
        /// Gọi mỗi khi có frame mới. Cập nhật LastDetectedRect theo tần suất throttle.
        /// </summary>
        public void ProcessFrame(Bitmap frame)
        {
            if ((DateTime.Now - _lastRunTime).TotalMilliseconds < _throttleMs) return;
            _lastRunTime = DateTime.Now;

            EnsureLoaded();
            if (_predictor == null) return;

            try
            {
                var preds = _predictor.Predict(frame);
                if (preds.Length == 0) { LastDetectedRect = Rectangle.Empty; return; }

                var best = preds[0];
                foreach (var p in preds)
                    if (p.Score > best.Score) best = p;

                if (best.Score < 0.40f)
                {
                    LastDetectedRect = Rectangle.Empty;
                    return;
                }

                var r = best.Rectangle;
                int x = Math.Max(0, (int)r.X);
                int y = Math.Max(0, (int)r.Y);
                int w = Math.Min(frame.Width - x, (int)r.Width);
                int h = Math.Min(frame.Height - y, (int)r.Height);
                LastDetectedRect = (w > 0 && h > 0) ? new Rectangle(x, y, w, h) : Rectangle.Empty;
            }
            catch (Exception)
            {
                LastDetectedRect = Rectangle.Empty;
            }
        }

        private void EnsureLoaded()
        {
            if (_predictor != null) return;
            if (!File.Exists(_onnxPath)) return;
            _predictor = YoloV8Predictor.Create(_onnxPath, Labels);
        }
    }
}
