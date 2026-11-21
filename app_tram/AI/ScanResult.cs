using System.Drawing;

namespace app_tram.AI
{
    /// <summary>
    /// Kết quả trả về sau khi quét biển số xe.
    /// </summary>
    public class ScanResult
    {
        /// <summary>Chuỗi biển số đã được nhận diện và sửa lỗi.</summary>
        public string PlateText { get; set; } = "";

        /// <summary>Toạ độ vùng chứa biển số trên ảnh gốc (từ YOLO hoặc Tesseract).</summary>
        public Rectangle BoundingBox { get; set; } = Rectangle.Empty;

        /// <summary>Điểm độ tin cậy (confidence score) của kết quả nhận diện.</summary>
        public float Confidence { get; set; } = 0f;

        /// <summary>Trả về true nếu nhận diện được biển số hợp lệ.</summary>
        public bool IsValid => !string.IsNullOrEmpty(PlateText) && PlateText != "(Không nhận diện được)";
    }
}
