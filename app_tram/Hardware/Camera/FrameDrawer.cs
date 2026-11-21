using System;
using System.Drawing;

namespace app_tram.Hardware.Camera
{
    /// <summary>
    /// Vẽ khung xanh và nhãn văn bản lên Bitmap.
    /// Tách biệt logic vẽ khỏi logic camera và logic UI.
    /// </summary>
    public static class FrameDrawer
    {
        private static readonly Color BoxColor = Color.LimeGreen;
        private static readonly float PenWidth = 3f;
        private static readonly Font LabelFont = new Font("Arial", 14, FontStyle.Bold);

        /// <summary>
        /// Vẽ khung chữ nhật màu xanh lá lên Bitmap tại vị trí rect.
        /// </summary>
        public static void DrawBoundingBox(Bitmap bitmap, Rectangle rect)
        {
            if (rect == Rectangle.Empty) return;
            using Graphics g = Graphics.FromImage(bitmap);
            using Pen pen = new Pen(BoxColor, PenWidth);
            g.DrawRectangle(pen, rect);
        }

        /// <summary>
        /// Vẽ khung và nhãn text (biển số) lên Bitmap.
        /// </summary>
        public static void DrawBoundingBoxWithLabel(Bitmap bitmap, Rectangle rect, string label)
        {
            if (rect == Rectangle.Empty) return;
            using Graphics g = Graphics.FromImage(bitmap);

            // Vẽ khung
            using (Pen pen = new Pen(BoxColor, PenWidth))
                g.DrawRectangle(pen, rect);

            // Vẽ nhãn biển số phía trên khung
            if (!string.IsNullOrEmpty(label))
            {
                float labelY = Math.Max(0, rect.Y - 25);
                g.DrawString(label, LabelFont, Brushes.LimeGreen, rect.X, labelY);
            }
        }
    }
}
