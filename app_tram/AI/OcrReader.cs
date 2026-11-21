using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using Tesseract;

namespace app_tram.AI
{
    /// <summary>
    /// Gọi Tesseract OCR để đọc text từ một Bitmap đã được crop/tiền xử lý.
    /// Trả về danh sách các dòng text (nội dung, bounding box, confidence).
    /// </summary>
    public class OcrReader
    {
        private readonly string _tessdataPath;

        // Whitelist: chỉ nhận các ký tự hợp lệ trên biển số VN
        private const string CharWhitelist = "0123456789ABCDEFGHJKLMNOPQRSTUVWXYZ-.";

        public OcrReader(string tessdataPath)
        {
            _tessdataPath = tessdataPath;
        }

        /// <summary>
        /// Đọc các dòng text từ Bitmap theo chế độ phân đoạn trang (PageSegMode).
        /// Mỗi phần tử: (text đã lọc, bounding rect, confidence score).
        /// </summary>
        public List<(string Text, Tesseract.Rect Box, float Confidence)> ReadLines(Bitmap bitmap, PageSegMode psm = PageSegMode.SingleBlock)
        {
            var result = new List<(string, Tesseract.Rect, float)>();

            using (var engine = new TesseractEngine(_tessdataPath, "eng", EngineMode.Default))
            {
                engine.DefaultPageSegMode = psm;
                engine.SetVariable("tessedit_char_whitelist", CharWhitelist);

                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    using (Pix pixImage = Pix.LoadFromMemory(ms.ToArray()))
                    using (var page = engine.Process(pixImage))
                    using (var iter = page.GetIterator())
                    {
                        iter.Begin();
                        do
                        {
                            string rawText = iter.GetText(PageIteratorLevel.TextLine);
                            if (string.IsNullOrWhiteSpace(rawText)) continue;

                            // Giữ lại chấm và gạch ngang (phân biệt biển vuông dạng 30G-535.07)
                            string cleanText = Regex.Replace(rawText.Trim().ToUpper(), @"[^A-Z0-9\.\-]", "");
                            if (cleanText.Length < 2) continue;

                            if (iter.TryGetBoundingBox(PageIteratorLevel.TextLine, out var rect))
                            {
                                float conf = iter.GetConfidence(PageIteratorLevel.TextLine);
                                result.Add((cleanText, rect, conf));
                            }
                        }
                        while (iter.Next(PageIteratorLevel.TextLine));
                    }
                }
            }

            return result;
        }
    }
}
