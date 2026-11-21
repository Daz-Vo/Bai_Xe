using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace app_tram.AI
{
    /// <summary>
    /// Bộ tiền xử lý ảnh chuyên sâu cho nhận diện biển số xe (ALPR):
    /// - Chuẩn hóa dải sáng động (Min-Max Contrast Normalization)
    /// - Chuẩn hóa kích thước (Bicubic Upscaling)
    /// - Nhị phân hóa thích ứng Otsu sạch (Otsu Adaptive Binarization)
    /// - Khử mờ / Làm sắc nét ký tự (Sharpening Convolution Filter không viền đen)
    /// - Thêm viền trắng (Padding) để Tesseract nhận dạng viền chữ hoàn hảo
    /// </summary>
    public static class ImagePreprocessor
    {
        /// <summary>
        /// Chuẩn hóa dải sáng động (Min-Max Contrast Stretching).
        /// Khắc phục hoàn toàn tình trạng camera trong phòng/ngược sáng làm biển số bị tối,
        /// kéo dải sáng về chuẩn [0..255] giúp chữ đen tuyền và nền trắng sáng rõ nét.
        /// </summary>
        public static Bitmap NormalizeContrast(Bitmap original)
        {
            int w = original.Width;
            int h = original.Height;
            Bitmap normalized = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = original.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = normalized.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = srcData.Stride;
                byte[] buf = new byte[Math.Abs(stride) * h];
                Marshal.Copy(srcData.Scan0, buf, 0, buf.Length);

                byte min = 255;
                byte max = 0;

                // 1. Quét tìm điểm sáng tối nhất và sáng nhất
                for (int y = 0; y < h; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        byte b = buf[row + x * 3];
                        byte g = buf[row + x * 3 + 1];
                        byte r = buf[row + x * 3 + 2];
                        byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);
                        if (gray < min) min = gray;
                        if (gray > max) max = gray;
                    }
                }

                int range = Math.Max(1, max - min);

                // 2. Kéo dãn dải tương phản về toàn dải 0..255
                for (int y = 0; y < h; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        byte b = buf[row + x * 3];
                        byte g = buf[row + x * 3 + 1];
                        byte r = buf[row + x * 3 + 2];
                        byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);

                        byte val = (byte)Math.Clamp((gray - min) * 255 / range, 0, 255);
                        buf[row + x * 3] = val;
                        buf[row + x * 3 + 1] = val;
                        buf[row + x * 3 + 2] = val;
                    }
                }

                Marshal.Copy(buf, 0, dstData.Scan0, buf.Length);
            }
            finally
            {
                original.UnlockBits(srcData);
                normalized.UnlockBits(dstData);
            }

            return normalized;
        }

        /// <summary>
        /// Phóng to ảnh biển số bằng thuật toán Bicubic chất lượng cao nếu kích thước nhỏ,
        /// giúp các nét chữ đạt độ phân giải tối ưu cho Tesseract OCR nhận diện.
        /// </summary>
        public static Bitmap ResizeForOcr(Bitmap original, int minHeight = 160)
        {
            if (original.Height >= minHeight && original.Width >= 200)
            {
                return (Bitmap)original.Clone();
            }

            float scale = (float)minHeight / Math.Max(1, original.Height);
            int newWidth = Math.Max(120, (int)(original.Width * scale));
            int newHeight = minHeight;

            Bitmap resized = new Bitmap(newWidth, newHeight, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.DrawImage(original, 0, 0, newWidth, newHeight);
            }
            return resized;
        }

        /// <summary>
        /// Thêm viền trắng xung quanh ảnh biển số để tránh ký tự sát mép bị Tesseract bỏ sót
        /// </summary>
        public static Bitmap AddWhitePadding(Bitmap original, int padding = 15)
        {
            int w = original.Width + padding * 2;
            int h = original.Height + padding * 2;
            Bitmap padded = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(padded))
            {
                g.Clear(Color.White);
                g.DrawImage(original, padding, padding, original.Width, original.Height);
            }

            return padded;
        }

        /// <summary>
        /// Nhị phân hóa Otsu sạch: Tự động tính ngưỡng tối ưu phân tách hoàn hảo chữ đen trên nền trắng.
        /// </summary>
        public static Bitmap ApplyOtsuBinarization(Bitmap original)
        {
            int width = original.Width;
            int height = original.Height;
            int totalPixels = width * height;

            Bitmap binarized = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            BitmapData srcData = original.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = binarized.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int srcStride = srcData.Stride;
                int dstStride = dstData.Stride;
                byte[] srcBuffer = new byte[Math.Abs(srcStride) * height];
                byte[] dstBuffer = new byte[Math.Abs(dstStride) * height];

                Marshal.Copy(srcData.Scan0, srcBuffer, 0, srcBuffer.Length);

                // Tính biểu đồ mức xám (Histogram)
                int[] histogram = new int[256];
                for (int y = 0; y < height; y++)
                {
                    int row = y * srcStride;
                    for (int x = 0; x < width; x++)
                    {
                        byte b = srcBuffer[row + x * 3];
                        histogram[b]++;
                    }
                }

                // Thuật toán tìm ngưỡng Otsu tối ưu
                float sum = 0;
                for (int i = 0; i < 256; i++) sum += i * histogram[i];

                float sumB = 0;
                int weightBackground = 0;
                float maxVariance = 0;
                int threshold = 128;

                for (int t = 0; t < 256; t++)
                {
                    weightBackground += histogram[t];
                    if (weightBackground == 0) continue;

                    int weightForeground = totalPixels - weightBackground;
                    if (weightForeground == 0) break;

                    sumB += t * histogram[t];
                    float meanB = sumB / weightBackground;
                    float meanF = (sum - sumB) / weightForeground;

                    float varBetween = (float)weightBackground * weightForeground * (meanB - meanF) * (meanB - meanF);
                    if (varBetween > maxVariance)
                    {
                        maxVariance = varBetween;
                        threshold = t;
                    }
                }

                // Chữ trên biển số là màu đen (nhỏ hơn ngưỡng), nền là màu trắng (lớn hơn ngưỡng)
                for (int y = 0; y < height; y++)
                {
                    int rowSrc = y * srcStride;
                    int rowDst = y * dstStride;
                    for (int x = 0; x < width; x++)
                    {
                        byte val = srcBuffer[rowSrc + x * 3];
                        byte outVal = (val < threshold) ? (byte)0 : (byte)255;

                        int idx = rowDst + x * 3;
                        dstBuffer[idx] = outVal;
                        dstBuffer[idx + 1] = outVal;
                        dstBuffer[idx + 2] = outVal;
                    }
                }

                Marshal.Copy(dstBuffer, 0, dstData.Scan0, dstBuffer.Length);
            }
            finally
            {
                original.UnlockBits(srcData);
                binarized.UnlockBits(dstData);
            }

            return binarized;
        }

        /// <summary>
        /// Làm sắc nét cạnh chữ bằng bộ lọc 3x3 Sharpen Convolution không tạo viền đen quanh biên.
        /// </summary>
        public static Bitmap ApplySharpen(Bitmap original)
        {
            int width = original.Width;
            int height = original.Height;
            Bitmap sharpened = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            BitmapData srcData = original.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = sharpened.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = srcData.Stride;
                byte[] src = new byte[Math.Abs(stride) * height];
                byte[] dst = new byte[Math.Abs(stride) * height];

                Marshal.Copy(srcData.Scan0, src, 0, src.Length);
                Array.Copy(src, dst, src.Length); // Sao chép toàn bộ để biên viền ngoài cùng giữ nguyên không bị đen

                // Kernel làm nét:
                // [ 0, -1,  0]
                // [-1,  5, -1]
                // [ 0, -1,  0]
                for (int y = 1; y < height - 1; y++)
                {
                    int row = y * stride;
                    int rowPrev = (y - 1) * stride;
                    int rowNext = (y + 1) * stride;

                    for (int x = 1; x < width - 1; x++)
                    {
                        for (int c = 0; c < 3; c++)
                        {
                            int val = 5 * src[row + x * 3 + c]
                                    - src[rowPrev + x * 3 + c]
                                    - src[rowNext + x * 3 + c]
                                    - src[row + (x - 1) * 3 + c]
                                    - src[row + (x + 1) * 3 + c];

                            val = Math.Clamp(val, 0, 255);
                            dst[row + x * 3 + c] = (byte)val;
                        }
                    }
                }

                Marshal.Copy(dst, 0, dstData.Scan0, dst.Length);
            }
            finally
            {
                original.UnlockBits(srcData);
                sharpened.UnlockBits(dstData);
            }

            return sharpened;
        }
    }
}
