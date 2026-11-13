using ClosedXML.Excel;
using Domain.BillingStatements;
using Domain.Clients;
using Domain.Companies;
using Domain.Trips;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;
using MediatR;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.BillingStatements.Export
{
    public class ExportBillingStatementHandler : IRequestHandler<ExportBillingStatementQuery, BillingStatementExcelDTO?>
    {
        private const string DefaultCompanyName = "SERVICIOS Y TRANSPORTES RODRÍGUEZ ZAPATA S.A.S.";
        private const string NoWorksite = "Sin obra";
        private static readonly XLColor Yellow = XLColor.FromHtml("#F5B70F");
        private static readonly XLColor Grey = XLColor.FromHtml("#F2F2F2");
        private static readonly XLColor Border = XLColor.FromHtml("#BFBFBF");
        private const string MoneyFormat = "\"$\" #,##0";

        private readonly IBillingStatementRepository _repository;
        private readonly ITripRepository _tripRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly IClientRepository _clientRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IValidator<ExportBillingStatementQuery> _validator;

        public ExportBillingStatementHandler(IBillingStatementRepository repository, ITripRepository tripRepository, ITruckRepository truckRepository, IWorksiteRepository worksiteRepository, IClientRepository clientRepository, ICompanyRepository companyRepository, IValidator<ExportBillingStatementQuery> validator)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _truckRepository = truckRepository;
            _worksiteRepository = worksiteRepository;
            _clientRepository = clientRepository;
            _companyRepository = companyRepository;
            _validator = validator;
        }

        public async Task<BillingStatementExcelDTO?> Handle(ExportBillingStatementQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var statement = await _repository.GetBillingStatementByIdAsync(request.Id);
            if (statement == null)
            {
                return null;
            }

            var client = await _clientRepository.GetClientByIdAsync(statement.ClientId);
            var company = (await _companyRepository.GetAllCompaniesAsync()).FirstOrDefault();
            var trips = await _tripRepository.GetAllTripsAsync(billingStatementId: statement.Id);
            var plates = (await _truckRepository.GetAllTrucksAsync()).ToDictionary(x => x.Id, x => x.LicensePlate);
            var worksites = (await _worksiteRepository.GetAllWorksitesAsync(statement.ClientId)).ToDictionary(x => x.Id, x => x.Name);

            string WorksiteName(Trip trip) => trip.WorksiteId.HasValue ? worksites.GetValueOrDefault(trip.WorksiteId.Value) ?? NoWorksite : NoWorksite;

            var names = trips.Select(WorksiteName).Distinct().OrderBy(x => x, StringComparer.CurrentCulture).ToList();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add($"Relación {statement.Number}");
            sheet.ShowGridLines = false;
            sheet.Style.Font.FontName = "Calibri";
            sheet.Style.Font.FontSize = 11;
            foreach (var (column, width) in new[] { (1, 12), (2, 11), (3, 13), (4, 10), (5, 20), (6, 9), (7, 16), (8, 16) })
            {
                sheet.Column(column).Width = width;
            }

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

            var companyName = sheet.Range(row, firstColumn, row, 8).Merge();
            companyName.FirstCell().Value = string.IsNullOrWhiteSpace(company?.Name) ? DefaultCompanyName : company.Name;
            companyName.Style.Font.Bold = true;
            companyName.Style.Font.FontSize = 15;
            row++;

            var companyData = sheet.Range(row, firstColumn, row, 8).Merge();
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

            var title = sheet.Range(row, 1, row, 8).Merge();
            title.FirstCell().Value = $"RELACIÓN N.º {statement.Number} · " + (names.Count == 1 ? $"OBRA {names[0].ToUpperInvariant()}" : "OBRAS " + string.Join(", ", names.Select(x => x.ToUpperInvariant())));
            title.Style.Font.Bold = true;
            title.Style.Font.FontSize = 13;
            row++;

            sheet.Cell(row, 1).Value = "Cliente:";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Range(row, 2, row, 5).Merge().FirstCell().Value = client?.Name ?? "";
            sheet.Cell(row, 6).Value = "NIT:";
            sheet.Cell(row, 6).Style.Font.Bold = true;
            sheet.Range(row, 7, row, 8).Merge().FirstCell().Value = string.IsNullOrWhiteSpace(client?.TaxId) ? "—" : client.TaxId;
            row++;

            sheet.Cell(row, 1).Value = "Fecha:";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            var dateCell = sheet.Range(row, 2, row, 5).Merge().FirstCell();
            dateCell.Value = statement.Date.ToDateTime(TimeOnly.MinValue);
            dateCell.Style.DateFormat.Format = "dd/mm/yyyy";
            dateCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            sheet.Cell(row, 6).Value = "Período:";
            sheet.Cell(row, 6).Style.Font.Bold = true;
            sheet.Range(row, 7, row, 8).Merge().FirstCell().Value = string.Join(" al ", new[] { statement.FromDate, statement.ToDate }.Where(x => x.HasValue).Select(x => x!.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
            row += 2;

            var subtotalRows = new List<int>();
            foreach (var name in names)
            {
                var banner = sheet.Range(row, 1, row, 8).Merge();
                banner.FirstCell().Value = $"OBRA {name.ToUpperInvariant()}";
                banner.Style.Font.Bold = true;
                banner.Style.Fill.BackgroundColor = Yellow;
                Box(banner);
                row++;

                foreach (var (type, numberHeader, subtotalLabel) in new[] { ("material", "# REMISIÓN", "SUBTOTAL MATERIAL"), ("dump", "# BOTADERO", "SUBTOTAL BOTADERO") })
                {
                    var group = trips
                        .Where(t => WorksiteName(t) == name && t.Type == type)
                        .OrderBy(t => t.Date)
                        .ThenBy(t => t.ReceiptNumber, StringComparer.Ordinal)
                        .ToList();
                    if (group.Count == 0)
                    {
                        continue;
                    }

                    var headers = new[] { "FECHA", "# RECIBO", numberHeader, "PLACA", "MATERIAL", "CUBO", "VALOR UNITARIO", "VALOR TOTAL" };
                    for (var i = 0; i < headers.Length; i++)
                    {
                        sheet.Cell(row, i + 1).Value = headers[i];
                    }
                    var headerRange = sheet.Range(row, 1, row, 8);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = Grey;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    Box(headerRange);
                    row++;

                    var first = row;
                    foreach (var trip in group)
                    {
                        sheet.Cell(row, 1).Value = trip.Date.ToDateTime(TimeOnly.MinValue);
                        sheet.Cell(row, 1).Style.DateFormat.Format = "dd/mm/yyyy";
                        sheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        SetNumberOrText(sheet.Cell(row, 2), trip.ReceiptNumber);
                        SetNumberOrText(sheet.Cell(row, 3), trip.DispatchNote);
                        sheet.Cell(row, 4).Value = plates.GetValueOrDefault(trip.TruckId) ?? "";
                        sheet.Cell(row, 5).Value = trip.Material.ToUpperInvariant();
                        sheet.Cell(row, 6).Value = trip.VolumeM3;
                        sheet.Cell(row, 6).Style.NumberFormat.Format = "0.00";
                        sheet.Cell(row, 7).Value = trip.PricePerM3;
                        sheet.Cell(row, 7).Style.NumberFormat.Format = MoneyFormat;
                        sheet.Cell(row, 8).FormulaA1 = $"F{row}*G{row}";
                        sheet.Cell(row, 8).Style.NumberFormat.Format = MoneyFormat;
                        Box(sheet.Range(row, 1, row, 8));
                        row++;
                    }

                    var last = row - 1;
                    sheet.Cell(row, 5).Value = subtotalLabel;
                    sheet.Cell(row, 6).FormulaA1 = $"SUM(F{first}:F{last})";
                    sheet.Cell(row, 6).Style.NumberFormat.Format = "0.00";
                    sheet.Cell(row, 8).FormulaA1 = $"SUM(H{first}:H{last})";
                    sheet.Cell(row, 8).Style.NumberFormat.Format = MoneyFormat;
                    var subtotal = sheet.Range(row, 1, row, 8);
                    subtotal.Style.Font.Bold = true;
                    Box(subtotal);
                    sheet.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    subtotalRows.Add(row);
                    row += 2;
                }
            }

            if (subtotalRows.Count > 0)
            {
                sheet.Cell(row, 5).Value = "TOTAL RELACIÓN";
                sheet.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                sheet.Cell(row, 6).FormulaA1 = string.Join("+", subtotalRows.Select(r => $"F{r}"));
                sheet.Cell(row, 6).Style.NumberFormat.Format = "0.00";
                sheet.Cell(row, 8).FormulaA1 = string.Join("+", subtotalRows.Select(r => $"H{r}"));
                sheet.Cell(row, 8).Style.NumberFormat.Format = MoneyFormat;
                var total = sheet.Range(row, 5, row, 8);
                total.Style.Font.Bold = true;
                total.Style.Fill.BackgroundColor = Yellow;
                Box(total);
            }

            sheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            sheet.PageSetup.FitToPages(1, 0);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return new BillingStatementExcelDTO
            {
                FileName = FileNameFor(statement, names, client?.Name),
                Content = stream.ToArray()
            };
        }

        private static void Box(IXLRange range)
        {
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = Border;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorderColor = Border;
        }

        private static void SetNumberOrText(IXLCell cell, string? value)
        {
            var text = (value ?? "").Trim();
            if (text.Length > 0 && text.Length < 15 && text.All(char.IsAsciiDigit) && text[0] != '0')
            {
                cell.Value = long.Parse(text, CultureInfo.InvariantCulture);
            }
            else
            {
                cell.Value = text;
            }
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        private static string CompanyData(Company? company)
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

        private static (byte[] Bytes, string Extension)? ReadLogo(string? dataUrl)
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

        private static string FileNameFor(BillingStatement statement, List<string> names, string? clientName)
        {
            var baseName = names.Count == 1 ? $"OBRA {names[0]}" : clientName ?? "";
            var text = $"RELACION {statement.Number} {baseName} {statement.Date:dd-MM-yy}";
            var ascii = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(text.Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray()));
            return Regex.Replace(ascii.ToUpperInvariant(), "[^A-Za-z0-9-]+", "_").Trim('_') + ".xlsx";
        }
    }
}
