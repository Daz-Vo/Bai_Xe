using System.IO.Compression;
using System.Security;
using System.Text;

namespace WebAdmin.Services;

/// <summary>
/// Helper thuần .NET tạo tệp tin Excel (.xlsx) chuẩn OpenXML 
/// Không phụ thuộc thư viện bên ngoài, tốc độ cực cao, dung lượng nhẹ.
/// </summary>
public static class BaoCaoXlsxHelper
{
    public class BangDuLieu
    {
        public string TieuDe { get; set; } = "BÁO CÁO";
        public string? MoTa { get; set; }
        public string TenSheet { get; set; } = "BaoCao";
        public List<string> CotTieuDe { get; set; } = [];
        public List<List<object?>> HangDuLieu { get; set; } = [];
        public List<object?>? HangTongCong { get; set; }
    }

    public static byte[] TaoTepExcel(BangDuLieu bang)
    {
        using var memoryStream = new MemoryStream();
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
        {
            // 1. [Content_Types].xml
            ThemFileVaoZip(archive, "[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                </Types>
                """);

            // 2. _rels/.rels
            ThemFileVaoZip(archive, "_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);

            // 3. xl/_rels/workbook.xml.rels
            ThemFileVaoZip(archive, "xl/_rels/workbook.xml.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """);

            // 4. xl/workbook.xml
            var tenSheetXml = SecurityElement.Escape(bang.TenSheet);
            ThemFileVaoZip(archive, "xl/workbook.xml", $"""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                  <sheets>
                    <sheet name="{tenSheetXml}" sheetId="1" r:id="rId1"/>
                  </sheets>
                </workbook>
                """);

            // 5. xl/styles.xml
            ThemFileVaoZip(archive, "xl/styles.xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <fonts count="4">
                    <font><name val="Calibri"/><sz val="11"/></font>
                    <font><b/><name val="Calibri"/><sz val="11"/><color rgb="FFFFFFFF"/></font>
                    <font><b/><name val="Calibri"/><sz val="14"/><color rgb="FF1E3A8A"/></font>
                    <font><b/><name val="Calibri"/><sz val="11"/><color rgb="FF0F172A"/></font>
                  </fonts>
                  <fills count="4">
                    <fill><patternFill patternType="none"/></fill>
                    <fill><patternFill patternType="gray125"/></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FF0284C7"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFF1F5F9"/></patternFill></fill>
                  </fills>
                  <borders count="3">
                    <border><left/><right/><top/><bottom/></border>
                    <border>
                      <left style="thin"><color rgb="FFCBD5E1"/></left>
                      <right style="thin"><color rgb="FFCBD5E1"/></right>
                      <top style="thin"><color rgb="FFCBD5E1"/></top>
                      <bottom style="thin"><color rgb="FFCBD5E1"/></bottom>
                    </border>
                    <border>
                      <left style="thin"><color rgb="FFCBD5E1"/></left>
                      <right style="thin"><color rgb="FFCBD5E1"/></right>
                      <top style="thin"><color rgb="FF475569"/></top>
                      <bottom style="double"><color rgb="FF0F172A"/></bottom>
                    </border>
                  </borders>
                  <cellStyleXfs count="1">
                    <xf numFmtId="0" fontId="0" fillId="0" borderId="0"/>
                  </cellStyleXfs>
                  <cellXfs count="6">
                    <!-- 0: Thường -->
                    <xf numFmtId="0" fontId="0" fillId="0" borderId="1" xfId="0" applyFont="1" applyBorder="1"/>
                    <!-- 1: Header bảng (Xanh đậm, chữ trắng) -->
                    <xf numFmtId="0" fontId="1" fillId="2" borderId="1" xfId="0" applyFont="1" applyFill="1" applyBorder="1" applyAlignment="1">
                      <alignment horizontal="center" vertical="center"/>
                    </xf>
                    <!-- 2: Tiêu đề lớn -->
                    <xf numFmtId="0" fontId="2" fillId="0" borderId="0" xfId="0" applyFont="1"/>
                    <!-- 3: Dữ liệu số (Căn phải) -->
                    <xf numFmtId="3" fontId="0" fillId="0" borderId="1" xfId="0" applyFont="1" applyBorder="1" applyAlignment="1">
                      <alignment horizontal="right"/>
                    </xf>
                    <!-- 4: Hàng Tổng Cộng - Chữ (Đậm, Nền F1F5F9, Border đôi dưới) -->
                    <xf numFmtId="0" fontId="3" fillId="3" borderId="2" xfId="0" applyFont="1" applyFill="1" applyBorder="1" applyAlignment="1">
                      <alignment horizontal="left" vertical="center"/>
                    </xf>
                    <!-- 5: Hàng Tổng Cộng - Số (Đậm, Căn phải, Nền F1F5F9, Border đôi dưới) -->
                    <xf numFmtId="3" fontId="3" fillId="3" borderId="2" xfId="0" applyFont="1" applyFill="1" applyBorder="1" applyAlignment="1">
                      <alignment horizontal="right" vertical="center"/>
                    </xf>
                  </cellXfs>
                </styleSheet>
                """);

            // 6. xl/worksheets/sheet1.xml
            var sheetXml = TaoNoiDungSheetXml(bang);
            ThemFileVaoZip(archive, "xl/worksheets/sheet1.xml", sheetXml);
        }

        return memoryStream.ToArray();
    }

    private static string TaoNoiDungSheetXml(BangDuLieu bang)
    {
        var sb = new StringBuilder();
        sb.AppendLine("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>""");
        sb.AppendLine("""<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">""");

        // Chiều rộng cột
        sb.AppendLine("<cols>");
        for (int i = 1; i <= Math.Max(bang.CotTieuDe.Count, 6); i++)
        {
            var width = i == 1 ? 8 : (i == 2 ? 18 : 22);
            sb.AppendLine($"""  <col min="{i}" max="{i}" width="{width}" customWidth="1"/>""");
        }
        sb.AppendLine("</cols>");

        sb.AppendLine("<sheetData>");

        int hangIndex = 1;

        // Dòng 1: Tiêu đề lớn
        sb.AppendLine($"""  <row r="{hangIndex}">""");
        sb.AppendLine($"""    <c r="A{hangIndex}" s="2" t="inlineStr"><is><t>{SecurityElement.Escape(bang.TieuDe)}</t></is></c>""");
        sb.AppendLine("  </row>");
        hangIndex++;

        // Dòng 2: Ngày xuất / Mô tả
        var moTa = bang.MoTa ?? $"Xuất ngày: {DateTime.Now:dd/MM/yyyy HH:mm} - Hệ thống Quản lý Bãi xe Thông minh";
        sb.AppendLine($"""  <row r="{hangIndex}">""");
        sb.AppendLine($"""    <c r="A{hangIndex}" t="inlineStr"><is><t>{SecurityElement.Escape(moTa)}</t></is></c>""");
        sb.AppendLine("  </row>");
        hangIndex++;

        // Dòng 3: Trống
        hangIndex++;

        // Dòng 4: Header của bảng
        sb.AppendLine($"""  <row r="{hangIndex}" height="24">""");
        for (int c = 0; c < bang.CotTieuDe.Count; c++)
        {
            var colLetter = LayKyTuCot(c + 1);
            var headerText = SecurityElement.Escape(bang.CotTieuDe[c]);
            sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="1" t="inlineStr"><is><t>{headerText}</t></is></c>""");
        }
        sb.AppendLine("  </row>");
        hangIndex++;

        // Dữ liệu từng dòng
        foreach (var hang in bang.HangDuLieu)
        {
            sb.AppendLine($"""  <row r="{hangIndex}">""");
            for (int c = 0; c < hang.Count; c++)
            {
                var colLetter = LayKyTuCot(c + 1);
                var val = hang[c];

                if (val == null)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="0"/>""");
                }
                else if (val is int || val is long || val is short || val is byte)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="3"><v>{val}</v></c>""");
                }
                else if (val is decimal dec)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="3"><v>{dec:F0}</v></c>""");
                }
                else if (val is double dbl)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="3"><v>{dbl:F0}</v></c>""");
                }
                else if (val is DateTime dt)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="0" t="inlineStr"><is><t>{dt.ToLocalTime():dd/MM/yyyy HH:mm}</t></is></c>""");
                }
                else
                {
                    var textStr = SecurityElement.Escape(val.ToString() ?? "");
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="0" t="inlineStr"><is><t>{textStr}</t></is></c>""");
                }
            }
            sb.AppendLine("  </row>");
            hangIndex++;
        }

        // Hàng Tổng Cộng (nếu có)
        if (bang.HangTongCong != null && bang.HangTongCong.Count > 0)
        {
            sb.AppendLine($"""  <row r="{hangIndex}" height="24">""");
            for (int c = 0; c < bang.HangTongCong.Count; c++)
            {
                var colLetter = LayKyTuCot(c + 1);
                var val = bang.HangTongCong[c];

                if (val == null || (val is string s && string.IsNullOrEmpty(s)))
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="4"/>""");
                }
                else if (val is int || val is long || val is short || val is byte)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="5"><v>{val}</v></c>""");
                }
                else if (val is decimal dec)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="5"><v>{dec:F0}</v></c>""");
                }
                else if (val is double dbl)
                {
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="5"><v>{dbl:F0}</v></c>""");
                }
                else
                {
                    var textStr = SecurityElement.Escape(val.ToString() ?? "");
                    sb.AppendLine($"""    <c r="{colLetter}{hangIndex}" s="4" t="inlineStr"><is><t>{textStr}</t></is></c>""");
                }
            }
            sb.AppendLine("  </row>");
            hangIndex++;
        }

        sb.AppendLine("</sheetData>");
        sb.AppendLine("</worksheet>");
        return sb.ToString();
    }

    private static string LayKyTuCot(int cotIndex)
    {
        string cot = "";
        while (cotIndex > 0)
        {
            int du = (cotIndex - 1) % 26;
            cot = (char)(65 + du) + cot;
            cotIndex = (cotIndex - du) / 26;
        }
        return cot;
    }

    private static void ThemFileVaoZip(ZipArchive archive, string duongDan, string noiDung)
    {
        var entry = archive.CreateEntry(duongDan, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
        writer.Write(noiDung);
    }
}
