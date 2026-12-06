using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace app_tram.Services;

public record NganHangInfo(string Ma, string Bin, string TenHienThi);

/// <summary>
/// Tiện ích tạo chuỗi EMVCo VietQR (NAPAS 24/7) và vẽ mã QR thuần C# (hoạt động 100% offline, chuẩn ISO/IEC 18004).
/// </summary>
public static class VietQrHelper
{
    public static readonly IReadOnlyList<NganHangInfo> DanhSachNganHang =
    [
        new("MB", "970422", "MB Bank - Ngân hàng Quân Đội (MB)"),
        new("VCB", "970436", "Vietcombank - Ngoại Thương VN (VCB)"),
        new("TCB", "970407", "Techcombank - Kỹ Thương VN (TCB)"),
        new("BIDV", "970418", "BIDV - Đầu tư và Phát triển VN"),
        new("ICB", "970415", "VietinBank - Công Thương VN (CTG)"),
        new("ACB", "970416", "ACB - Ngân hàng Á Châu"),
        new("VPB", "970432", "VPBank - Việt Nam Thịnh Vượng"),
        new("TPB", "970423", "TPBank - Ngân hàng Tiên Phong"),
        new("VBA", "970405", "Agribank - Nông nghiệp & PTNT VN"),
        new("STB", "970403", "Sacombank - Sài Gòn Thương Tín"),
        new("VIB", "970441", "VIB - Ngân hàng Quốc Tế"),
        new("HDB", "970437", "HDBank - Phát triển TP.HCM"),
        new("MSB", "970426", "MSB - Ngân hàng Hàng Hải"),
        new("SHB", "970443", "SHB - Sài Gòn - Hà Nội"),
        new("OCB", "970448", "OCB - Ngân hàng Phương Đông"),
        new("SEAB", "970440", "SeABank - Đông Nam Á"),
        new("EIB", "970431", "Eximbank - Xuất Nhập Khẩu VN"),
        new("LPB", "970449", "LPBank - Lộc Phát Việt Nam"),
        new("NAB", "970428", "Nam A Bank - Ngân hàng Nam Á"),
        new("VCCB", "970454", "BVBank - Ngân hàng Bản Việt")
    ];

    /// <summary>
    /// Tạo chuỗi dữ liệu thanh toán chuẩn EMVCo VietQR (NAPAS 24/7).
    /// </summary>
    public static string TaoChuoiVietQr(string nganHangBin, string soTaiKhoan, decimal soTien, string? noiDung)
    {
        string bin = (nganHangBin ?? "").Trim();
        string stk = (soTaiKhoan ?? "").Trim().Replace(" ", "");
        if (string.IsNullOrEmpty(bin) || string.IsNullOrEmpty(stk))
        {
            throw new ArgumentException("Thiếu mã BIN ngân hàng hoặc số tài khoản.");
        }

        // Sub-tag 01 trong Tag 38: Acquirer ID (BIN) + Consumer ID (STK)
        string thongTinNguoiNhan = Tlv("00", bin) + Tlv("01", stk);
        string tag38 = Tlv("00", "A000000727") + Tlv("01", thongTinNguoiNhan) + Tlv("02", "QRIBFTTA");

        var sb = new StringBuilder();
        sb.Append(Tlv("00", "01"));                                  // Payload Format Indicator
        sb.Append(Tlv("01", soTien > 0 ? "12" : "11"));              // 12: Dynamic QR (có tiền), 11: Static QR
        sb.Append(Tlv("38", tag38));                                 // VietQR NAPAS 24/7
        sb.Append(Tlv("53", "704"));                                 // Currency: VND (704)

        if (soTien > 0)
        {
            long tienNguyen = (long)Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
            if (tienNguyen > 0)
            {
                sb.Append(Tlv("54", tienNguyen.ToString(CultureInfo.InvariantCulture)));
            }
        }

        sb.Append(Tlv("58", "VN"));                                  // Country Code

        string noiDungSach = ChuanHoaNoiDungAscii(noiDung);
        if (!string.IsNullOrEmpty(noiDungSach))
        {
            if (noiDungSach.Length > 50) noiDungSach = noiDungSach[..50];
            sb.Append(Tlv("62", Tlv("08", noiDungSach)));            // Purpose of Transaction
        }

        // Tag 63: CRC-16/CCITT-FALSE
        string payloadKhongCrc = sb + "6304";
        ushort crc = TinhCrc16CcittFalse(Encoding.ASCII.GetBytes(payloadKhongCrc));
        return payloadKhongCrc + crc.ToString("X4", CultureInfo.InvariantCulture);
    }

    private static string Tlv(string tag, string value)
    {
        return $"{tag}{value.Length:D2}{value}";
    }

    public static string ChuanHoaNoiDungAscii(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        string normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char ch in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat == UnicodeCategory.NonSpacingMark) continue;

            char mapped = ch switch
            {
                'đ' => 'd',
                'Đ' => 'D',
                _ => ch
            };

            if ((mapped >= 'A' && mapped <= 'Z') ||
                (mapped >= 'a' && mapped <= 'z') ||
                (mapped >= '0' && mapped <= '9') ||
                mapped == ' ' || mapped == '-' || mapped == '.')
            {
                sb.Append(mapped);
            }
        }
        return sb.ToString().Trim();
    }

    private static ushort TinhCrc16CcittFalse(byte[] data)
    {
        ushort crc = 0xFFFF;
        foreach (byte b in data)
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
            {
                crc = (crc & 0x8000) != 0
                    ? (ushort)((crc << 1) ^ 0x1021)
                    : (ushort)(crc << 1);
            }
        }
        return crc;
    }

    /// <summary>
    /// Render mã QR thành Bitmap sắc nét có viền trắng chuẩn (Quiet Zone = 4 modules).
    /// </summary>
    public static Bitmap TaoAnhQrCode(string payload, int pixelPerModule = 8)
    {
        bool[,] matrix = QrEncoder.Encode(payload);
        int n = matrix.GetLength(0);
        const int quietZone = 4;
        int imgSize = (n + quietZone * 2) * pixelPerModule;

        var bmp = new Bitmap(imgSize, imgSize);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);

        using var brushDark = new SolidBrush(Color.FromArgb(15, 23, 42));
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                if (matrix[r, c])
                {
                    g.FillRectangle(
                        brushDark,
                        (c + quietZone) * pixelPerModule,
                        (r + quietZone) * pixelPerModule,
                        pixelPerModule,
                        pixelPerModule);
                }
            }
        }

        return bmp;
    }

    /// <summary>
    /// Bộ mã hóa QR Code chuẩn ISO/IEC 18004 (Byte mode, ECC Level M, Version 1..12).
    /// </summary>
    private static class QrEncoder
    {
        private readonly record struct VersionSpec(
            int Version,
            int TotalDataCodewords,
            int EcCodewordsPerBlock,
            int Group1Blocks,
            int Group1DataCodewords,
            int Group2Blocks,
            int Group2DataCodewords,
            int[] AlignmentPositions);

        private static readonly VersionSpec[] Specs =
        [
            new(1,  16,  10, 1, 16, 0, 0,  []),
            new(2,  28,  16, 1, 28, 0, 0,  [6, 18]),
            new(3,  44,  26, 1, 44, 0, 0,  [6, 22]),
            new(4,  64,  18, 2, 32, 0, 0,  [6, 26]),
            new(5,  86,  24, 2, 43, 0, 0,  [6, 30]),
            new(6,  108, 16, 4, 27, 0, 0,  [6, 34]),
            new(7,  124, 18, 4, 31, 0, 0,  [6, 22, 38]),
            new(8,  154, 22, 2, 38, 2, 39, [6, 24, 42]),
            new(9,  182, 22, 3, 36, 2, 37, [6, 26, 46]),
            new(10, 216, 26, 4, 43, 1, 44, [6, 28, 50]),
            new(11, 254, 30, 1, 50, 4, 51, [6, 30, 54]),
            new(12, 290, 22, 6, 36, 2, 37, [6, 32, 58])
        ];

        private static readonly int[] ExpTable = new int[512];
        private static readonly int[] LogTable = new int[256];

        static QrEncoder()
        {
            int x = 1;
            for (int i = 0; i < 255; i++)
            {
                ExpTable[i] = x;
                LogTable[x] = i;
                x <<= 1;
                if ((x & 0x100) != 0) x ^= 0x11D;
            }
            for (int i = 255; i < 512; i++)
            {
                ExpTable[i] = ExpTable[i - 255];
            }
        }

        public static bool[,] Encode(string text)
        {
            byte[] rawBytes = Encoding.UTF8.GetBytes(text);
            VersionSpec spec = ChonVersion(rawBytes.Length);

            // 1. Tạo luồng bit dữ liệu (Mode Byte = 0100)
            var bits = new List<bool>(spec.TotalDataCodewords * 8);
            AppendBits(bits, 0b0100, 4);
            int charCountBits = spec.Version <= 9 ? 8 : 16;
            AppendBits(bits, rawBytes.Length, charCountBits);
            foreach (byte b in rawBytes) AppendBits(bits, b, 8);

            int maxDataBits = spec.TotalDataCodewords * 8;
            int terminatorBits = Math.Min(4, maxDataBits - bits.Count);
            AppendBits(bits, 0, terminatorBits);

            while (bits.Count % 8 != 0) bits.Add(false);

            byte[] dataCodewords = new byte[spec.TotalDataCodewords];
            int idx = 0;
            for (int i = 0; i < bits.Count; i += 8)
            {
                byte val = 0;
                for (int b = 0; b < 8; b++)
                {
                    if (bits[i + b]) val |= (byte)(1 << (7 - b));
                }
                dataCodewords[idx++] = val;
            }

            byte padToggle = 0xEC;
            while (idx < dataCodewords.Length)
            {
                dataCodewords[idx++] = padToggle;
                padToggle = padToggle == 0xEC ? (byte)0x11 : (byte)0xEC;
            }

            // 2. Chia block và tính mã sửa lỗi Reed-Solomon
            var dataBlocks = new List<byte[]>();
            var ecBlocks = new List<byte[]>();
            int offset = 0;
            for (int i = 0; i < spec.Group1Blocks; i++)
            {
                byte[] blk = new byte[spec.Group1DataCodewords];
                Array.Copy(dataCodewords, offset, blk, 0, blk.Length);
                offset += blk.Length;
                dataBlocks.Add(blk);
                ecBlocks.Add(TinhReedSolomon(blk, spec.EcCodewordsPerBlock));
            }
            for (int i = 0; i < spec.Group2Blocks; i++)
            {
                byte[] blk = new byte[spec.Group2DataCodewords];
                Array.Copy(dataCodewords, offset, blk, 0, blk.Length);
                offset += blk.Length;
                dataBlocks.Add(blk);
                ecBlocks.Add(TinhReedSolomon(blk, spec.EcCodewordsPerBlock));
            }

            // 3. Đan xen codewords (Interleave)
            var finalBits = new List<bool>();
            int maxBlockLen = Math.Max(spec.Group1DataCodewords, spec.Group2DataCodewords);
            for (int i = 0; i < maxBlockLen; i++)
            {
                foreach (var blk in dataBlocks)
                {
                    if (i < blk.Length) AppendBits(finalBits, blk[i], 8);
                }
            }
            for (int i = 0; i < spec.EcCodewordsPerBlock; i++)
            {
                foreach (var ec in ecBlocks)
                {
                    AppendBits(finalBits, ec[i], 8);
                }
            }

            // 4. Dựng ma trận QR chuẩn và chọn Mask tối ưu nhất
            int n = 17 + 4 * spec.Version;
            bool[,] isFunction = new bool[n, n];
            bool[,] baseMatrix = new bool[n, n];

            DatMauChucNang(baseMatrix, isFunction, spec);
            DatDuLieuZigZag(baseMatrix, isFunction, finalBits);

            int bestMask = 0;
            int bestPenalty = int.MaxValue;
            bool[,] bestMatrix = baseMatrix;

            for (int mask = 0; mask < 8; mask++)
            {
                bool[,] candidate = (bool[,])baseMatrix.Clone();
                ApDungMask(candidate, isFunction, mask);
                DatFormatInfo(candidate, mask);
                if (spec.Version >= 7) DatVersionInfo(candidate, spec.Version);

                int penalty = TinhDiemPhat(candidate);
                if (penalty < bestPenalty)
                {
                    bestPenalty = penalty;
                    bestMask = mask;
                    bestMatrix = candidate;
                }
            }

            _ = bestMask;
            return bestMatrix;
        }

        private static VersionSpec ChonVersion(int byteCount)
        {
            foreach (var spec in Specs)
            {
                int headerBits = 4 + (spec.Version <= 9 ? 8 : 16);
                if (headerBits + byteCount * 8 <= spec.TotalDataCodewords * 8)
                {
                    return spec;
                }
            }
            throw new InvalidOperationException("Dữ liệu QR vượt quá dung lượng tối đa hỗ trợ (290 bytes).");
        }

        private static void AppendBits(List<bool> bits, int value, int count)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                bits.Add(((value >> i) & 1) != 0);
            }
        }

        private static byte[] TinhReedSolomon(byte[] data, int ecCount)
        {
            byte[] poly = [1];
            for (int i = 0; i < ecCount; i++)
            {
                byte[] next = new byte[poly.Length + 1];
                byte a = (byte)ExpTable[i];
                for (int j = 0; j < poly.Length; j++)
                {
                    next[j] ^= poly[j];
                    next[j + 1] ^= GfMul(poly[j], a);
                }
                poly = next;
            }

            byte[] rem = new byte[ecCount];
            foreach (byte b in data)
            {
                byte factor = (byte)(b ^ rem[0]);
                Array.Copy(rem, 1, rem, 0, ecCount - 1);
                rem[ecCount - 1] = 0;
                for (int j = 0; j < ecCount; j++)
                {
                    rem[j] ^= GfMul(poly[j + 1], factor);
                }
            }
            return rem;
        }

        private static byte GfMul(byte a, byte b)
        {
            if (a == 0 || b == 0) return 0;
            return (byte)ExpTable[LogTable[a] + LogTable[b]];
        }

        private static void DatMauChucNang(bool[,] m, bool[,] fn, VersionSpec spec)
        {
            int n = m.GetLength(0);

            // 3 Finder Patterns + vùng phân cách 8x8
            DatFinderPattern(m, fn, 0, 0);
            DatFinderPattern(m, fn, 0, n - 7);
            DatFinderPattern(m, fn, n - 7, 0);

            // Alignment Patterns
            int[] pos = spec.AlignmentPositions;
            foreach (int r in pos)
            {
                foreach (int c in pos)
                {
                    if ((r <= 8 && c <= 8) || (r <= 8 && c >= n - 8) || (r >= n - 8 && c <= 8))
                        continue;

                    for (int dr = -2; dr <= 2; dr++)
                    {
                        for (int dc = -2; dc <= 2; dc++)
                        {
                            bool dark = Math.Max(Math.Abs(dr), Math.Abs(dc)) != 1;
                            m[r + dr, c + dc] = dark;
                            fn[r + dr, c + dc] = true;
                        }
                    }
                }
            }

            // Timing Patterns
            for (int i = 8; i < n - 8; i++)
            {
                bool dark = (i % 2) == 0;
                m[6, i] = dark;
                fn[6, i] = true;
                m[i, 6] = dark;
                fn[i, 6] = true;
            }

            // Dark Module
            m[4 * spec.Version + 9, 8] = true;
            fn[4 * spec.Version + 9, 8] = true;

            // Dành vùng cho Format Info
            for (int i = 0; i <= 8; i++)
            {
                fn[8, i] = true;
                fn[i, 8] = true;
            }
            for (int i = 0; i < 8; i++)
            {
                fn[8, n - 1 - i] = true;
                if (i < 7) fn[n - 1 - i, 8] = true;
            }

            // Dành vùng cho Version Info (nếu Version >= 7)
            if (spec.Version >= 7)
            {
                for (int r = 0; r < 6; r++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        fn[r, n - 11 + k] = true;
                        fn[n - 11 + k, r] = true;
                    }
                }
            }
        }

        private static void DatFinderPattern(bool[,] m, bool[,] fn, int top, int left)
        {
            int n = m.GetLength(0);
            for (int dr = -1; dr <= 7; dr++)
            {
                for (int dc = -1; dc <= 7; dc++)
                {
                    int r = top + dr;
                    int c = left + dc;
                    if (r < 0 || r >= n || c < 0 || c >= n) continue;

                    bool dark = dr >= 0 && dr <= 6 && dc >= 0 && dc <= 6 &&
                                (dr == 0 || dr == 6 || dc == 0 || dc == 6 ||
                                 (dr >= 2 && dr <= 4 && dc >= 2 && dc <= 4));
                    m[r, c] = dark;
                    fn[r, c] = true;
                }
            }
        }

        private static void DatDuLieuZigZag(bool[,] m, bool[,] fn, List<bool> bits)
        {
            int n = m.GetLength(0);
            int bitIdx = 0;
            bool goingUp = true;

            for (int right = n - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5;

                for (int step = 0; step < n; step++)
                {
                    int r = goingUp ? (n - 1 - step) : step;
                    for (int offset = 0; offset < 2; offset++)
                    {
                        int c = right - offset;
                        if (!fn[r, c])
                        {
                            m[r, c] = bitIdx < bits.Count && bits[bitIdx];
                            bitIdx++;
                        }
                    }
                }
                goingUp = !goingUp;
            }
        }

        private static void ApDungMask(bool[,] m, bool[,] fn, int mask)
        {
            int n = m.GetLength(0);
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    if (fn[r, c]) continue;
                    bool invert = mask switch
                    {
                        0 => (r + c) % 2 == 0,
                        1 => r % 2 == 0,
                        2 => c % 3 == 0,
                        3 => (r + c) % 3 == 0,
                        4 => (r / 2 + c / 3) % 2 == 0,
                        5 => (r * c) % 2 + (r * c) % 3 == 0,
                        6 => ((r * c) % 2 + (r * c) % 3) % 2 == 0,
                        7 => ((r + c) % 2 + (r * c) % 3) % 2 == 0,
                        _ => false
                    };
                    if (invert) m[r, c] = !m[r, c];
                }
            }
        }

        private static void DatFormatInfo(bool[,] m, int mask)
        {
            int n = m.GetLength(0);
            // ECC Level M = 00
            int data = (0b00 << 3) | mask;
            int rem = data << 10;
            for (int i = 14; i >= 10; i--)
            {
                if (((rem >> i) & 1) != 0)
                    rem ^= 0x537 << (i - 10);
            }
            int format = ((data << 10) | rem) ^ 0x5412;

            // Bản sao 1 (góc trên-trái)
            int[] cols = [0, 1, 2, 3, 4, 5, 7, 8];
            for (int i = 0; i < 8; i++)
            {
                bool bit = ((format >> (14 - i)) & 1) != 0;
                m[8, cols[i]] = bit;
            }
            int[] rows = [7, 5, 4, 3, 2, 1, 0];
            for (int i = 0; i < 7; i++)
            {
                bool bit = ((format >> (6 - i)) & 1) != 0;
                m[rows[i], 8] = bit;
            }

            // Bản sao 2 (góc dưới-trái & góc trên-phải)
            for (int i = 0; i < 7; i++)
            {
                bool bit = ((format >> (14 - i)) & 1) != 0;
                m[n - 1 - i, 8] = bit;
            }
            for (int i = 0; i < 8; i++)
            {
                bool bit = ((format >> (7 - i)) & 1) != 0;
                m[8, n - 8 + i] = bit;
            }
        }

        private static void DatVersionInfo(bool[,] m, int version)
        {
            int n = m.GetLength(0);
            int rem = version << 12;
            for (int i = 17; i >= 12; i--)
            {
                if (((rem >> i) & 1) != 0)
                    rem ^= 0x1F25 << (i - 12);
            }
            int bits = (version << 12) | rem;

            for (int i = 0; i < 18; i++)
            {
                bool bit = ((bits >> i) & 1) != 0;
                int a = i / 3;
                int b = n - 11 + (i % 3);
                m[a, b] = bit;
                m[b, a] = bit;
            }
        }

        private static int TinhDiemPhat(bool[,] m)
        {
            int n = m.GetLength(0);
            int penalty = 0;

            // Rule 1: 5+ ô liên tiếp cùng màu theo hàng / cột
            for (int r = 0; r < n; r++)
            {
                int runRow = 1;
                int runCol = 1;
                for (int c = 1; c < n; c++)
                {
                    if (m[r, c] == m[r, c - 1]) runRow++;
                    else
                    {
                        if (runRow >= 5) penalty += 3 + (runRow - 5);
                        runRow = 1;
                    }

                    if (m[c, r] == m[c - 1, r]) runCol++;
                    else
                    {
                        if (runCol >= 5) penalty += 3 + (runCol - 5);
                        runCol = 1;
                    }
                }
                if (runRow >= 5) penalty += 3 + (runRow - 5);
                if (runCol >= 5) penalty += 3 + (runCol - 5);
            }

            // Rule 2: Khối 2x2 cùng màu
            for (int r = 0; r < n - 1; r++)
            {
                for (int c = 0; c < n - 1; c++)
                {
                    bool color = m[r, c];
                    if (m[r, c + 1] == color && m[r + 1, c] == color && m[r + 1, c + 1] == color)
                        penalty += 3;
                }
            }

            // Rule 3: Mẫu giống finder 1:1:3:1:1 kèm 4 ô trắng
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c <= n - 11; c++)
                {
                    if (KhopMauFinder(m, r, c, true)) penalty += 40;
                    if (KhopMauFinder(m, c, r, false)) penalty += 40;
                }
            }

            // Rule 4: Tỉ lệ ô tối
            int darkCount = 0;
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    if (m[r, c]) darkCount++;
            int total = n * n;
            int k = Math.Abs(darkCount * 20 - total * 10) / total;
            penalty += k * 10;

            return penalty;
        }

        private static bool KhopMauFinder(bool[,] m, int r, int c, bool theoHang)
        {
            bool[] p1 = [true, false, true, true, true, false, true, false, false, false, false];
            bool[] p2 = [false, false, false, false, true, false, true, true, true, false, true];
            bool m1 = true, m2 = true;
            for (int i = 0; i < 11; i++)
            {
                bool v = theoHang ? m[r, c + i] : m[r + i, c];
                if (v != p1[i]) m1 = false;
                if (v != p2[i]) m2 = false;
                if (!m1 && !m2) return false;
            }
            return true;
        }
    }
}
