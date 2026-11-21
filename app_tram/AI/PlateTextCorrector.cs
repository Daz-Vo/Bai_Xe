namespace app_tram.AI
{
    /// <summary>
    /// Sửa lỗi nhầm lẫn ký tự do OCR gây ra dựa trên vị trí của ký tự trong biển số VN.
    /// Biển số VN: [2 số mã tỉnh][1-2 chữ sê-ri / chữ+số][4-5 số biển].
    /// </summary>
    public static class PlateTextCorrector
    {
        // Bảng chuyển đổi: chữ → số (dùng cho vị trí PHẢI là số)
        private static char CharToDigit(char c) => c switch
        {
            'G' => '6',
            'B' => '8',
            'O' => '0',
            'D' => '0',
            'Q' => '0',
            'U' => '0',
            'S' => '5',
            'Z' => '2',
            'A' => '4',
            'I' => '1',
            'L' => '1',
            'T' => '1',
            'J' => '1',
            _ => c
        };

        // Bảng chuyển đổi: số → chữ (dùng cho vị trí PHẢI là chữ cái)
        private static char DigitToChar(char c) => c switch
        {
            '6' => 'G',
            '8' => 'B',
            '0' => 'D',
            '5' => 'S',
            '2' => 'Z',
            '1' => 'I',
            _ => c
        };

        /// <summary>
        /// Sửa phần đầu biển số (dòng trên của biển vuông, hoặc 3-4 ký tự đầu biển dài).
        /// VD: "3OG" → "30G", "12-b1" → "12-B1", "12B1" → "12-B1", "306" → "30G"
        /// </summary>
        public static string CorrectTopPart(string part)
        {
            if (string.IsNullOrWhiteSpace(part)) return "";
            string clean = part.Trim().ToUpper();
            char[] chars = clean.ToCharArray();

            int digitIndex = 0;
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] == '-' || chars[i] == '.') continue;

                if (digitIndex < 2)
                {
                    // 2 ký tự đầu: luôn là mã tỉnh (2 chữ số: 29, 30, 51, 12, ...)
                    chars[i] = CharToDigit(chars[i]);
                }
                else if (digitIndex == 2)
                {
                    // Ký tự thứ 3: luôn là chữ cái sê-ri (A, B, C, ...)
                    chars[i] = char.IsLetter(chars[i]) ? chars[i] : DigitToChar(chars[i]);
                }
                else if (digitIndex == 3)
                {
                    // Ký tự thứ 4 (nếu có): biển xe máy như 12-B1, 29-V2
                    if (char.IsDigit(chars[i]) || chars[i] == 'I' || chars[i] == 'L' || chars[i] == 'B' || chars[i] == 'T')
                    {
                        chars[i] = CharToDigit(chars[i]);
                    }
                }
                digitIndex++;
            }

            string res = new string(chars);
            string noSep = res.Replace("-", "").Replace(".", "");
            // Nếu biển dạng 4 ký tự xe máy chưa có gạch ngang (VD: 12B1 -> 12-B1)
            if (noSep.Length == 4 && !res.Contains('-'))
            {
                return noSep.Substring(0, 2) + "-" + noSep.Substring(2);
            }

            return res;
        }

        /// <summary>
        /// Sửa phần cuối biển số (dòng dưới biển vuông, hoặc từ sau sê-ri trở đi).
        /// Tất cả các ký tự phải là số hoặc dấu chấm. Tự động chấm biển 5 số (VD: 168.88).
        /// </summary>
        public static string CorrectBottomPart(string part)
        {
            if (string.IsNullOrWhiteSpace(part)) return "";
            char[] chars = part.Trim().ToUpper().ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] != '.' && chars[i] != '-')
                    chars[i] = CharToDigit(chars[i]);
            }
            string res = new string(chars);

            // Chuẩn hóa biển 5 số chưa có dấu chấm: VD 16888 -> 168.88
            string digitsOnly = res.Replace(".", "").Replace("-", "");
            if (digitsOnly.Length == 5 && !res.Contains('.'))
            {
                return digitsOnly.Substring(0, 3) + "." + digitsOnly.Substring(3);
            }
            return res;
        }

        public static string CorrectFullPlate(string plate)
        {
            // Xóa hết các dấu cũ để phân tích lại từ đầu
            string cleaned = plate.Replace("-", "").Replace(".", "").Replace(" ", "").Trim();
            if (cleaned.Length < 4) return plate;

            // 1. Tìm vị trí chữ cái cuối cùng trong chuỗi.
            // Giới hạn tìm trong 5 ký tự đầu tiên để tránh lỗi OCR đọc nhầm số ở đuôi thành chữ (VD: 5 -> S)
            int searchLen = System.Math.Min(5, cleaned.Length);
            int lastLetterIdx = -1;
            for (int i = searchLen - 1; i >= 0; i--)
            {
                if (char.IsLetter(cleaned[i]))
                {
                    lastLetterIdx = i;
                    break;
                }
            }

            // Nếu không tìm thấy chữ nào, ép vị trí thứ 3 (index 2) phải là chữ theo chuẩn VN
            if (lastLetterIdx < 2) lastLetterIdx = 2;

            // Cắt biển số làm 2 phần tại vị trí chữ cái cuối cùng
            string topRaw = cleaned.Substring(0, lastLetterIdx + 1);
            string bottomRaw = cleaned.Substring(lastLetterIdx + 1);

            // Sửa lỗi phần đầu (ép số/chữ theo đúng quy luật của phần đầu)
            string top = CorrectTopPart(topRaw);

            // 2. Sau ký tự chữ cuối cùng có dấu '-' -> Phần sau chỉ toàn là số
            string bottom = CorrectBottomPart(bottomRaw);

            // 3. Sau 3 số chắc chắn sẽ có dấu '.' (Chỉ áp dụng cho biển 5 số trở lên)
            if (bottom.Length > 4 && !bottom.Contains('.'))
            {
                bottom = bottom.Substring(0, 3) + "." + bottom.Substring(3);
            }

            return $"{top}-{bottom}";
        }
    }
}
