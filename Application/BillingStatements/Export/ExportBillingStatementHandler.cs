using ClosedXML.Excel;
using Domain.BillingStatements;
using Domain.Clients;
using Domain.Companies;
using Domain.Trips;
using Domain.Trucks;
using Domain.Worksites;
using static Application.Shared.ExcelLayout;
using FluentValidation;
using MediatR;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.BillingStatements.Export
{
    public class ExportBillingStatementHandler : IRequestHandler<ExportBillingStatementQuery, BillingStatementExcelDTO?>
    {
        private const string NoWorksite = "Sin obra";
        private const int LastColumn = 11;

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
            foreach (var (column, width) in new[] { (1, 12), (2, 11), (3, 13), (4, 10), (5, 20), (6, 9), (7, 10), (8, 8), (9, 9), (10, 16), (11, 16) })
            {
                sheet.Column(column).Width = width;
            }

            var row = WriteCompanyHeader(sheet, company, LastColumn);

            var title = sheet.Range(row, 1, row, LastColumn).Merge();
            title.FirstCell().Value = $"RELACIÓN N.º {statement.Number} · " + (names.Count == 1 ? $"OBRA {names[0].ToUpperInvariant()}" : "OBRAS " + string.Join(", ", names.Select(x => x.ToUpperInvariant())));
            title.Style.Font.Bold = true;
            title.Style.Font.FontSize = 13;
            row++;

            sheet.Cell(row, 1).Value = "Cliente:";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Range(row, 2, row, 5).Merge().FirstCell().Value = client?.Name ?? "";
            sheet.Cell(row, 6).Value = "NIT:";
            sheet.Cell(row, 6).Style.Font.Bold = true;
            sheet.Range(row, 7, row, LastColumn).Merge().FirstCell().Value = string.IsNullOrWhiteSpace(client?.TaxId) ? "—" : client.TaxId;
            row++;

            sheet.Cell(row, 1).Value = "Fecha:";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            var dateCell = sheet.Range(row, 2, row, 5).Merge().FirstCell();
            dateCell.Value = statement.Date.ToDateTime(TimeOnly.MinValue);
            dateCell.Style.DateFormat.Format = "dd/mm/yyyy";
            dateCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            row += 2;

            var byMaterial = client?.ReportByMaterial == true;
            var subtotalRows = new List<int>();
            foreach (var name in names)
            {
                var banner = sheet.Range(row, 1, row, LastColumn).Merge();
                banner.FirstCell().Value = $"OBRA {name.ToUpperInvariant()}";
                banner.Style.Font.Bold = true;
                banner.Style.Fill.BackgroundColor = Yellow;
                Box(banner);
                row++;

                var inWorksite = trips.Where(t => WorksiteName(t) == name).ToList();
                var groups = new List<(string NumberHeader, string SubtotalLabel, List<Trip> Items)>();
                foreach (var (type, numberHeader, label) in new[] { ("material", "# REMISIÓN", "MATERIAL"), ("dump", "# BOTADERO", "BOTADERO") })
                {
                    var ofType = inWorksite.Where(t => t.Type == type).ToList();
                    if (ofType.Count == 0)
                    {
                        continue;
                    }

                    if (byMaterial)
                    {
                        foreach (var byName in ofType.GroupBy(t => t.Material.Trim().ToUpperInvariant()).OrderBy(g => g.Key, StringComparer.CurrentCulture))
                        {
                            groups.Add((numberHeader, type == "dump" ? $"SUBTOTAL {byName.Key} (BOTADERO)" : $"SUBTOTAL {byName.Key}", byName.ToList()));
                        }
                    }
                    else
                    {
                        groups.Add((numberHeader, $"SUBTOTAL {label}", ofType));
                    }
                }

                foreach (var (numberHeader, subtotalLabel, items) in groups)
                {
                    var group = items
                        .OrderBy(t => t.Date)
                        .ThenBy(t => t.ReceiptNumber, StringComparer.Ordinal)
                        .ToList();

                    var headers = new[] { "FECHA", "# RECIBO", numberHeader, "PLACA", "MATERIAL", "UNIDAD", "PESO (T)", "KM", "CUBO", "VALOR UNITARIO", "VALOR TOTAL" };
                    for (var i = 0; i < headers.Length; i++)
                    {
                        sheet.Cell(row, i + 1).Value = headers[i];
                    }
                    var headerRange = sheet.Range(row, 1, row, LastColumn);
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
                        sheet.Cell(row, 6).Value = trip.Unit == "ton" ? "T" : "M³";
                        sheet.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        if (trip.Unit == "ton")
                        {
                            sheet.Cell(row, 7).Value = trip.Quantity;
                            sheet.Cell(row, 7).Style.NumberFormat.Format = "0.00";
                        }
                        if (trip.Km.HasValue)
                        {
                            sheet.Cell(row, 8).Value = trip.Km.Value;
                            sheet.Cell(row, 8).Style.NumberFormat.Format = "0.##";
                        }
                        sheet.Cell(row, 9).Value = trip.VolumeM3;
                        sheet.Cell(row, 9).Style.NumberFormat.Format = "0.00";
                        sheet.Cell(row, 10).Value = trip.TripValue ?? trip.PricePerM3;
                        sheet.Cell(row, 10).Style.NumberFormat.Format = MoneyFormat;
                        sheet.Cell(row, 11).FormulaA1 = trip.TripValue.HasValue ? $"J{row}" : $"I{row}*J{row}";
                        sheet.Cell(row, 11).Style.NumberFormat.Format = MoneyFormat;
                        Box(sheet.Range(row, 1, row, LastColumn));
                        row++;
                    }

                    var last = row - 1;
                    sheet.Cell(row, 5).Value = subtotalLabel;
                    sheet.Cell(row, 7).FormulaA1 = $"SUM(G{first}:G{last})";
                    sheet.Cell(row, 7).Style.NumberFormat.Format = "0.00";
                    sheet.Cell(row, 9).FormulaA1 = $"SUM(I{first}:I{last})";
                    sheet.Cell(row, 9).Style.NumberFormat.Format = "0.00";
                    sheet.Cell(row, 11).FormulaA1 = $"SUM(K{first}:K{last})";
                    sheet.Cell(row, 11).Style.NumberFormat.Format = MoneyFormat;
                    var subtotal = sheet.Range(row, 1, row, LastColumn);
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
                sheet.Cell(row, 7).FormulaA1 = string.Join("+", subtotalRows.Select(r => $"G{r}"));
                sheet.Cell(row, 7).Style.NumberFormat.Format = "0.00";
                sheet.Cell(row, 9).FormulaA1 = string.Join("+", subtotalRows.Select(r => $"I{r}"));
                sheet.Cell(row, 9).Style.NumberFormat.Format = "0.00";
                sheet.Cell(row, 11).FormulaA1 = string.Join("+", subtotalRows.Select(r => $"K{r}"));
                sheet.Cell(row, 11).Style.NumberFormat.Format = MoneyFormat;
                var total = sheet.Range(row, 5, row, LastColumn);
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

        private static string FileNameFor(BillingStatement statement, List<string> names, string? clientName)
        {
            var baseName = names.Count == 1 ? $"OBRA {names[0]}" : clientName ?? "";
            return FileName($"RELACION {statement.Number} {baseName} {statement.Date:dd-MM-yy}");
        }
    }
}
