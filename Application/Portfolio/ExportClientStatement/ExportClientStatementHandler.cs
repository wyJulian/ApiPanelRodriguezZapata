using ClosedXML.Excel;
using Domain.Companies;
using Domain.Reports;
using FluentValidation;
using MediatR;
using static Application.Shared.ExcelLayout;

namespace Application.Portfolio.ExportClientStatement
{
    public class ExportClientStatementHandler : IRequestHandler<ExportClientStatementQuery, ClientStatementExcelDTO?>
    {
        private const int LastColumn = 7;

        private readonly ClientStatementBuilder _builder;
        private readonly ICompanyRepository _companyRepository;
        private readonly IValidator<ExportClientStatementQuery> _validator;

        public ExportClientStatementHandler(ClientStatementBuilder builder, ICompanyRepository companyRepository, IValidator<ExportClientStatementQuery> validator)
        {
            _builder = builder;
            _companyRepository = companyRepository;
            _validator = validator;
        }

        public async Task<ClientStatementExcelDTO?> Handle(ExportClientStatementQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var detail = (await _builder.BuildAsync(request.Id)).FirstOrDefault();
            if (detail == null)
            {
                return null;
            }

            var company = (await _companyRepository.GetAllCompaniesAsync()).FirstOrDefault();
            var today = ClientStatementBuilder.Today();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Estado de cuenta");
            sheet.ShowGridLines = false;
            sheet.Style.Font.FontName = "Calibri";
            sheet.Style.Font.FontSize = 11;
            foreach (var (column, width) in new[] { (1, 14), (2, 14), (3, 14), (4, 22), (5, 18), (6, 18), (7, 18) })
            {
                sheet.Column(column).Width = width;
            }

            var row = WriteCompanyHeader(sheet, company, LastColumn);

            var title = sheet.Range(row, 1, row, LastColumn).Merge();
            title.FirstCell().Value = $"ESTADO DE CUENTA · {detail.ClientName.ToUpperInvariant()}";
            title.Style.Font.Bold = true;
            title.Style.Font.FontSize = 13;
            row++;

            sheet.Cell(row, 1).Value = "NIT:";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Range(row, 2, row, 4).Merge().FirstCell().Value = string.IsNullOrWhiteSpace(detail.TaxId) ? "—" : detail.TaxId;
            row++;

            sheet.Cell(row, 1).Value = "Fecha de corte:";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            var dateCell = sheet.Range(row, 2, row, 4).Merge().FirstCell();
            dateCell.Value = today.ToDateTime(TimeOnly.MinValue);
            dateCell.Style.DateFormat.Format = "dd/mm/yyyy";
            dateCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            row += 2;

            row = Banner(sheet, row, "RESUMEN");
            var unbilledRow = row;
            SummaryLine(sheet, row++, "Sin facturar (relaciones)", detail.Unbilled, false);
            var billedRow = row;
            SummaryLine(sheet, row++, "Facturado", detail.Billed, false);
            var totalRow = row;
            SummaryLine(sheet, row++, "TOTAL", 0, true, $"E{unbilledRow}+E{billedRow}");
            var paidRow = row;
            SummaryLine(sheet, row++, "Abonado a las facturas", detail.Paid, false);
            SummaryLine(sheet, row++, "SALDO POR COBRAR", 0, true, $"E{totalRow}-E{paidRow}");
            SummaryLine(sheet, row++, "Viajes sin relación (no incluidos arriba)", detail.WithoutStatement, false);
            row++;

            row = Banner(sheet, row, "POR OBRA");
            row = Headers(sheet, row, (1, 3, "OBRA"), (4, 4, "SIN FACTURAR"), (5, 5, "SIN RELACIÓN"), (6, 6, "FACTURADO"), (7, 7, "SIN FACTURAR + FACTURADO"));
            if (detail.Worksites.Count == 0)
            {
                Text(sheet, row++, 1, 7, "No hay viajes registrados.");
            }
            else
            {
                var first = row;
                foreach (var worksite in detail.Worksites)
                {
                    Text(sheet, row, 1, 3, worksite.Name);
                    Money(sheet, row, 4, worksite.Unbilled);
                    Money(sheet, row, 5, worksite.WithoutStatement);
                    Money(sheet, row, 6, worksite.Billed);
                    sheet.Cell(row, 7).FormulaA1 = $"D{row}+F{row}";
                    sheet.Cell(row, 7).Style.NumberFormat.Format = MoneyFormat;
                    row++;
                }
                TotalsRow(sheet, row++, first, "TOTAL", 4, 5, 6, 7);
            }
            row++;

            row = Banner(sheet, row, "RELACIONES SIN FACTURAR");
            row = Headers(sheet, row, (1, 1, "N.º"), (2, 2, "FECHA"), (3, 5, "OBRAS"), (6, 6, "VIAJES"), (7, 7, "TOTAL"));
            if (detail.Statements.Count == 0)
            {
                Text(sheet, row++, 1, 7, "No hay relaciones sin facturar.");
            }
            else
            {
                var first = row;
                foreach (var statement in detail.Statements)
                {
                    sheet.Cell(row, 1).Value = statement.Number;
                    sheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Cell(row, 2).Value = statement.Date.ToDateTime(TimeOnly.MinValue);
                    sheet.Cell(row, 2).Style.DateFormat.Format = "dd/mm/yyyy";
                    sheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Range(row, 3, row, 5).Merge().FirstCell().Value = statement.Worksites;
                    sheet.Cell(row, 6).Value = statement.TripCount;
                    sheet.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    Money(sheet, row, 7, statement.Total);
                    Box(sheet.Range(row, 1, row, LastColumn));
                    row++;
                }
                TotalsRow(sheet, row++, first, "TOTAL SIN FACTURAR", 7);
            }
            row++;

            row = Banner(sheet, row, "FACTURAS Y ABONOS");
            row = Headers(sheet, row, (1, 1, "FACTURA"), (2, 2, "EMISIÓN"), (3, 3, "VENCE"), (4, 4, "ESTADO"), (5, 5, "VALOR"), (6, 6, "ABONADO"), (7, 7, "SALDO"));
            if (detail.Invoices.Count == 0)
            {
                Text(sheet, row++, 1, 7, "No hay facturas.");
            }
            else
            {
                var invoiceRows = new List<int>();
                foreach (var invoice in detail.Invoices)
                {
                    sheet.Cell(row, 1).Value = invoice.Number;
                    sheet.Cell(row, 1).Style.Font.Bold = true;
                    sheet.Cell(row, 2).Value = invoice.IssueDate.ToDateTime(TimeOnly.MinValue);
                    sheet.Cell(row, 2).Style.DateFormat.Format = "dd/mm/yyyy";
                    sheet.Cell(row, 3).Value = invoice.DueDate.ToDateTime(TimeOnly.MinValue);
                    sheet.Cell(row, 3).Style.DateFormat.Format = "dd/mm/yyyy";
                    sheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Cell(row, 4).Value = invoice.State == "paid" ? "Pagada" : invoice.State == "overdue" ? "Vencida" : "Pendiente";
                    sheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    Money(sheet, row, 5, invoice.Amount);
                    Money(sheet, row, 6, invoice.PaidAmount);
                    sheet.Cell(row, 7).FormulaA1 = $"E{row}-F{row}";
                    sheet.Cell(row, 7).Style.NumberFormat.Format = MoneyFormat;
                    Box(sheet.Range(row, 1, row, LastColumn));
                    invoiceRows.Add(row);
                    row++;

                    foreach (var payment in invoice.Payments)
                    {
                        sheet.Cell(row, 2).Value = payment.Date.ToDateTime(TimeOnly.MinValue);
                        sheet.Cell(row, 2).Style.DateFormat.Format = "dd/mm/yyyy";
                        sheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        sheet.Range(row, 3, row, 5).Merge().FirstCell().Value = string.IsNullOrWhiteSpace(payment.Note) ? "Abono" : $"Abono · {payment.Note}";
                        Money(sheet, row, 6, payment.Amount);
                        var line = sheet.Range(row, 1, row, LastColumn);
                        line.Style.Font.FontColor = XLColor.FromHtml("#595959");
                        line.Style.Font.FontSize = 10;
                        Box(line);
                        row++;
                    }
                }

                sheet.Cell(row, 4).Value = "TOTAL FACTURAS";
                sheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                foreach (var column in new[] { 5, 6, 7 })
                {
                    var letter = ((char)('A' + column - 1)).ToString();
                    sheet.Cell(row, column).FormulaA1 = string.Join("+", invoiceRows.Select(r => $"{letter}{r}"));
                    sheet.Cell(row, column).Style.NumberFormat.Format = MoneyFormat;
                }
                var total = sheet.Range(row, 4, row, LastColumn);
                total.Style.Font.Bold = true;
                total.Style.Fill.BackgroundColor = Yellow;
                Box(total);
                row++;
            }

            sheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
            sheet.PageSetup.FitToPages(1, 0);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return new ClientStatementExcelDTO
            {
                FileName = FileName($"ESTADO DE CUENTA {detail.ClientName} {today:dd-MM-yy}"),
                Content = stream.ToArray()
            };
        }

        private static int Banner(IXLWorksheet sheet, int row, string text)
        {
            var banner = sheet.Range(row, 1, row, LastColumn).Merge();
            banner.FirstCell().Value = text;
            banner.Style.Font.Bold = true;
            banner.Style.Fill.BackgroundColor = Yellow;
            Box(banner);
            return row + 1;
        }

        private static int Headers(IXLWorksheet sheet, int row, params (int From, int To, string Text)[] headers)
        {
            foreach (var (from, to, text) in headers)
            {
                var cell = from == to ? sheet.Cell(row, from) : sheet.Range(row, from, row, to).Merge().FirstCell();
                cell.Value = text;
            }

            var range = sheet.Range(row, 1, row, LastColumn);
            range.Style.Font.Bold = true;
            range.Style.Fill.BackgroundColor = Grey;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Alignment.WrapText = true;
            Box(range);
            return row + 1;
        }

        private static void Text(IXLWorksheet sheet, int row, int from, int to, string text)
        {
            var cell = from == to ? sheet.Cell(row, from) : sheet.Range(row, from, row, to).Merge().FirstCell();
            cell.Value = text;
            Box(sheet.Range(row, 1, row, LastColumn));
        }

        private static void Money(IXLWorksheet sheet, int row, int column, decimal value)
        {
            sheet.Cell(row, column).Value = value;
            sheet.Cell(row, column).Style.NumberFormat.Format = MoneyFormat;
        }

        private static void SummaryLine(IXLWorksheet sheet, int row, string label, decimal value, bool bold, string? formula = null)
        {
            sheet.Range(row, 1, row, 4).Merge().FirstCell().Value = label;
            var cell = sheet.Range(row, 5, row, 7).Merge().FirstCell();
            if (formula != null)
            {
                cell.FormulaA1 = formula;
            }
            else
            {
                cell.Value = value;
            }
            cell.Style.NumberFormat.Format = MoneyFormat;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            var range = sheet.Range(row, 1, row, LastColumn);
            range.Style.Font.Bold = bold;
            Box(range);
        }

        private static void TotalsRow(IXLWorksheet sheet, int row, int first, string label, params int[] columns)
        {
            sheet.Cell(row, 1).Value = label;
            var last = row - 1;
            foreach (var column in columns)
            {
                var letter = ((char)('A' + column - 1)).ToString();
                sheet.Cell(row, column).FormulaA1 = $"SUM({letter}{first}:{letter}{last})";
                sheet.Cell(row, column).Style.NumberFormat.Format = MoneyFormat;
            }
            var range = sheet.Range(row, 1, row, LastColumn);
            range.Style.Font.Bold = true;
            range.Style.Fill.BackgroundColor = Yellow;
            Box(range);
        }
    }
}
