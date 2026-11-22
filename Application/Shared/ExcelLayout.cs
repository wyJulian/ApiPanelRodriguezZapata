using ClosedXML.Excel;
using Domain.Companies;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Shared
{
    public static class ExcelLayout
    {
        public const string DefaultCompanyName = "SERVICIOS Y TRANSPORTES RODRÍGUEZ ZAPATA S.A.S.";
        public const string MoneyFormat = "\"$\" #,##0";
        public static readonly XLColor Yellow = XLColor.FromHtml("#F5B70F");
        public static readonly XLColor Grey = XLColor.FromHtml("#F2F2F2");
        public static readonly XLColor Border = XLColor.FromHtml("#BFBFBF");

        public static void Box(IXLRange range)
        {
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = Border;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorderColor = Border;
        }

        public static int WriteCompanyHeader(IXLWorksheet sheet, Company? company, int lastColumn)
        {
            var logo = ReadLogo(company?.Logo);
            var firstColumn = logo == null ? 1 : 3;
            var row = 1;

            if (logo != null)
            {
                sheet.Row(1).Height = 24;
                sheet.Row(2).Height = 30;
                sheet.Row(3).Height = 18;
                sheet.Row(4).Height = 18;
            }

            var companyName = sheet.Range(row, firstColumn, row, lastColumn).Merge();
            companyName.FirstCell().Value = string.IsNullOrWhiteSpace(company?.Name) ? DefaultCompanyName : company.Name;
            companyName.Style.Font.Bold = true;
            companyName.Style.Font.FontSize = 15;
            row++;

            var companyData = sheet.Range(row, firstColumn, row, lastColumn).Merge();
            companyData.FirstCell().Value = CompanyData(company);
            companyData.Style.Font.FontSize = 9;
            companyData.Style.Font.FontColor = XLColor.FromHtml("#595959");
            if (logo != null)
            {
                companyData.Style.Alignment.WrapText = true;
                companyData.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            }
            row++;

            row++;
            if (logo != null)
            {
                row++;
                var picture = sheet.AddPicture(new MemoryStream(logo.Value.Bytes)).MoveTo(sheet.Cell(1, 1));
                var scale = Math.Min(114d / picture.OriginalHeight, 175d / picture.OriginalWidth);
                picture.WithSize((int)(picture.OriginalWidth * scale), (int)(picture.OriginalHeight * scale));
            }

            return row;
        }

        public static string CompanyData(Company? company)
        {
            if (company == null)
            {
                return "";
            }

            var parts = new[]
            {
                string.IsNullOrWhiteSpace(company.TaxId) ? "" : $"NIT {company.TaxId}",
                string.Join(", ", new[] { company.Address, company.City }.Where(x => !string.IsNullOrWhiteSpace(x))),
                string.IsNullOrWhiteSpace(company.Phones) ? "" : $"Tel. {company.Phones}",
                company.Email ?? ""
            };
            return string.Join(" · ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));
        }

        public static (byte[] Bytes, string Extension)? ReadLogo(string? dataUrl)
        {
            var match = Regex.Match(dataUrl ?? "", "^data:image/(png|jpeg);base64,(.+)$", RegexOptions.Singleline);
            if (!match.Success)
            {
                return null;
            }

            try
            {
                var bytes = Convert.FromBase64String(match.Groups[2].Value);
                var isPng = bytes.Length > 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47;
                var isJpeg = bytes.Length > 2 && bytes[0] == 0xFF && bytes[1] == 0xD8;
                return (match.Groups[1].Value == "png" && isPng) || (match.Groups[1].Value == "jpeg" && isJpeg) ? (bytes, match.Groups[1].Value) : null;
            }
            catch (FormatException)
            {
                return null;
            }
        }

        public static string FileName(string text)
        {
            var ascii = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(text.Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray()));
            return Regex.Replace(ascii.ToUpperInvariant(), "[^A-Za-z0-9-]+", "_").Trim('_') + ".xlsx";
        }
    }
}
