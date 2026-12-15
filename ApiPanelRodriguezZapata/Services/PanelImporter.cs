using DAL;
using Domain.AccountsPayable;
using Domain.BillingStatements;
using Domain.Clients;
using Domain.Companies;
using Domain.DocumentExpirations;
using Domain.Expenses;
using Domain.Incidents;
using Domain.Invoices;
using Domain.Maintenances;
using Domain.MonthlyOperations;
using Domain.Trips;
using Domain.Trucks;
using Domain.Worksites;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.Json;
using Domain.BillingStatementWorksites;
using Domain.InvoicePayments;
using Domain.TruckScheduledMaintenances;
using Domain.TruckTires;
using Domain.Materials;

namespace ApiPanelRodriguezZapata.Services
{
    public static class PanelImporter
    {
        private static string? Str(JsonElement e, string name)
        {
            if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty(name, out var p))
            {
                return null;
            }

            var text = p.ValueKind switch
            {
                JsonValueKind.String => p.GetString(),
                JsonValueKind.Number => p.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => null
            };

            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private static decimal? Dec(JsonElement e, string name) =>
            decimal.TryParse(Str(e, name), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : null;

        private static int? Int(JsonElement e, string name) => Dec(e, name) is { } value ? (int)Math.Round(value) : null;

        private static DateOnly? Date(JsonElement e, string name)
        {
            var text = Str(e, name);
            if (text == null)
            {
                return null;
            }

            text = text.Length >= 10 ? text[..10] : text + "-01";
            return DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value) ? value : null;
        }

        private static bool Flag(JsonElement e, string name, bool fallback) => Str(e, name) is { } text ? text == "true" : fallback;

        private static IEnumerable<JsonElement> Items(JsonElement e, string name) =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.Array ? p.EnumerateArray() : Enumerable.Empty<JsonElement>();

        private static string? Legacy(string id) => id.Length <= 20 ? id : null;

        private static string Plate(string? value) => (value ?? "").Trim().ToUpperInvariant();

        private static string InvoiceStatus(string? value) => value == "pagada" ? "paid" : "pending";

        public static async Task RunAsync(IServiceProvider services, string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Use: dotnet run -- --import-panel <panel.db> [--apply] [--include-examples]");
                return;
            }

            var path = args[1];
            var apply = args.Contains("--apply");
            var includeExamples = args.Contains("--include-examples");
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                return;
            }

            var keep = new List<JsonDocument>();
            var docs = new Dictionary<string, List<(string Id, JsonElement Data)>>();
            using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly }.ToString()))
            {
                await connection.OpenAsync();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT col, id, data FROM docs ORDER BY col, id";
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var document = JsonDocument.Parse(reader.GetString(2));
                    keep.Add(document);
                    var col = reader.GetString(0);
                    if (!docs.ContainsKey(col))
                    {
                        docs[col] = new List<(string, JsonElement)>();
                    }

                    docs[col].Add((reader.GetString(1), document.RootElement));
                }
            }

            var examplesSkipped = 0;
            List<(string Id, JsonElement Data)> Of(string col)
            {
                var all = docs.GetValueOrDefault(col) ?? new List<(string, JsonElement)>();
                var kept = all.Where(d => includeExamples || !Flag(d.Data, "ejemplo", false)).ToList();
                examplesSkipped += all.Count - kept.Count;
                return kept;
            }

            var created = new Dictionary<string, int>();
            var existing = new Dictionary<string, int>();
            var warnings = new List<string>();
            void Created(string key, int n = 1) => created[key] = created.GetValueOrDefault(key) + n;
            void Existing(string key) => existing[key] = existing.GetValueOrDefault(key) + 1;

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var now = DateTime.UtcNow;

                foreach (var d in Of("empresa"))
                {
                    var name = Str(d.Data, "nombre");
                    if (name == null || await context.Company.AnyAsync(x => x.Name == name))
                    {
                        Existing("empresa");
                        continue;
                    }

                    context.Company.Add(new Company
                    {
                        Name = name,
                        TaxId = Str(d.Data, "nit"),
                        Address = Str(d.Data, "direccion"),
                        City = Str(d.Data, "ciudad"),
                        Phones = Str(d.Data, "telefonos"),
                        Email = Str(d.Data, "correo"),
                        Logo = Str(d.Data, "logo"),
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    });
                    Created("empresa");
                }
                await context.SaveChangesAsync();

                var clientByLegacy = new Dictionary<string, int>();
                var clientByName = (await context.Client.AsNoTracking().ToListAsync()).ToDictionary(x => x.Name.ToLowerInvariant(), x => x.Id);
                foreach (var d in Of("clientes"))
                {
                    var name = Str(d.Data, "nombre");
                    if (name == null)
                    {
                        continue;
                    }

                    if (clientByName.TryGetValue(name.ToLowerInvariant(), out var clientId))
                    {
                        clientByLegacy[d.Id] = clientId;
                        Existing("clientes");
                        continue;
                    }

                    var client = new Client { Name = name, TaxId = Str(d.Data, "nit"), Phone = Str(d.Data, "telefono"), Email = Str(d.Data, "correo"), LegacyId = Legacy(d.Id), CreatedDate = now };
                    context.Client.Add(client);
                    await context.SaveChangesAsync();
                    clientByLegacy[d.Id] = client.Id;
                    clientByName[name.ToLowerInvariant()] = client.Id;
                    Created("clientes");
                }

                var worksiteByLegacy = new Dictionary<string, int>();
                foreach (var d in Of("obras"))
                {
                    var name = Str(d.Data, "nombre");
                    if (name == null || Str(d.Data, "clienteId") is not { } legacyClient || !clientByLegacy.TryGetValue(legacyClient, out var clientId))
                    {
                        warnings.Add($"obras/{d.Id}: skipped, the client was not found.");
                        continue;
                    }

                    var found = await context.Worksite.FirstOrDefaultAsync(x => x.ClientId == clientId && x.Name == name);
                    if (found != null)
                    {
                        worksiteByLegacy[d.Id] = found.Id;
                        Existing("obras");
                        continue;
                    }

                    if (Str(d.Data, "cobro") is { } chargeType && chargeType is not ("material" or "m3" or "m3km"))
                    {
                        warnings.Add($"obras/{d.Id}: unknown charge type '{chargeType}', imported as 'material'.");
                    }

                    var byKm = Str(d.Data, "cobro") == "m3km" && Dec(d.Data, "tarifa") > 0;
                    var worksite = new Worksite
                    {
                        ClientId = clientId,
                        Name = name,
                        Location = Str(d.Data, "ubicacion"),
                        Contact = Str(d.Data, "contacto"),
                        Phone = Str(d.Data, "telefono"),
                        Email = Str(d.Data, "correo"),
                        ChargeType = byKm ? "km" : "material",
                        KmTariff = byKm ? Dec(d.Data, "tarifa") : null,
                        DefaultKm = byKm && Dec(d.Data, "km") is > 0 and var distance ? distance : null,
                        Status = Str(d.Data, "estado") == "terminada" ? "finished" : "active",
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    };
                    context.Worksite.Add(worksite);
                    await context.SaveChangesAsync();
                    worksiteByLegacy[d.Id] = worksite.Id;
                    Created("obras");

                    if (d.Data.TryGetProperty("precios", out var prices) && prices.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var price in prices.EnumerateObject())
                        {
                            if (decimal.TryParse(price.Value.GetRawText(), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) && value > 0)
                            {
                                context.Material.Add(new Material { WorksiteId = worksite.Id, Name = price.Name, PricePerM3 = value, CreatedDate = now });
                                Created("precios de obra");
                            }
                        }
                        await context.SaveChangesAsync();
                    }
                }

                var fixedByWorksite = Of("obras").Where(d => Str(d.Data, "cobro") == "m3" && worksiteByLegacy.ContainsKey(d.Id) && Dec(d.Data, "tarifa") > 0)
                    .ToDictionary(d => worksiteByLegacy[d.Id], d => Dec(d.Data, "tarifa"));
                var materials = await context.Material.ToListAsync();
                foreach (var d in Of("viajes"))
                {
                    if (Str(d.Data, "material") is not { } materialName || Str(d.Data, "obraId") is not { } legacyWorksite || !worksiteByLegacy.TryGetValue(legacyWorksite, out var worksiteId))
                    {
                        continue;
                    }

                    var material = materials.FirstOrDefault(x => x.WorksiteId == worksiteId && string.Equals(x.Name, materialName, StringComparison.OrdinalIgnoreCase));
                    if (material == null)
                    {
                        material = new Material { WorksiteId = worksiteId, Name = materialName, CreatedDate = now };
                        context.Material.Add(material);
                        materials.Add(material);
                        Created("materiales de viajes");
                    }

                    material.PricePerM3 ??= fixedByWorksite.GetValueOrDefault(worksiteId);
                    material.DensityTonsPerM3 ??= Dec(d.Data, "densidad") is > 0 and var density ? density : null;
                }
                await context.SaveChangesAsync();
                foreach (var pair in fixedByWorksite.Where(p => !materials.Any(m => m.WorksiteId == p.Key)))
                {
                    warnings.Add($"obras: worksite {pair.Key} has a fixed price of {pair.Value} per m3 and no materials to hold it.");
                }

                var truckByPlate = (await context.Truck.AsNoTracking().ToListAsync()).ToDictionary(x => Plate(x.LicensePlate), x => x.Id);
                foreach (var d in Of("volquetas"))
                {
                    var plate = Plate(Str(d.Data, "placa"));
                    if (plate == "")
                    {
                        continue;
                    }

                    if (truckByPlate.ContainsKey(plate))
                    {
                        Existing("volquetas");
                        continue;
                    }

                    var driver = d.Data.TryGetProperty("conductor", out var c) ? c : default;
                    var truck = new Truck
                    {
                        LicensePlate = plate,
                        BedCapacityM3 = Dec(d.Data, "cubo") ?? 0,
                        IsActive = Flag(d.Data, "activa", true),
                        Brand = Str(d.Data, "marca"),
                        Line = Str(d.Data, "linea"),
                        Model = Str(d.Data, "modelo"),
                        Color = Str(d.Data, "color"),
                        ServiceType = Str(d.Data, "servicio"),
                        FuelType = Str(d.Data, "combustible"),
                        Axles = Str(d.Data, "ejes"),
                        PayloadTons = Dec(d.Data, "capacidadT"),
                        Engine = Str(d.Data, "motor"),
                        Chassis = Str(d.Data, "chasis"),
                        SerialNumber = Str(d.Data, "serie"),
                        EngineDisplacement = Str(d.Data, "cilindraje"),
                        TransitLicense = Str(d.Data, "licenciaTransito"),
                        Gps = Str(d.Data, "gps"),
                        Owner = Str(d.Data, "propietario"),
                        OwnerIdNumber = Str(d.Data, "propietarioId"),
                        AffiliatedCompany = Str(d.Data, "afiliada"),
                        OwnerPhone = Str(d.Data, "propietarioTel"),
                        CurrentKm = Int(d.Data, "kmActual"),
                        TiresCheckedDate = Date(d.Data, "llantasFecha"),
                        DriverName = Str(driver, "nombre"),
                        DriverIdNumber = Str(driver, "cedula"),
                        DriverLicense = Str(driver, "licencia"),
                        DriverLicenseCategory = Str(driver, "categoria"),
                        DriverPhone = Str(driver, "telefono"),
                        DriverEmergencyContact = Str(driver, "emergencia"),
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    };
                    context.Truck.Add(truck);
                    await context.SaveChangesAsync();
                    truckByPlate[plate] = truck.Id;
                    Created("volquetas");

                    foreach (var p in Items(d.Data, "programados"))
                    {
                        if (Str(p, "actividad") is not { } activity)
                        {
                            continue;
                        }

                        context.TruckScheduledMaintenance.Add(new TruckScheduledMaintenance
                        {
                            TruckId = truck.Id,
                            Activity = activity,
                            IntervalKm = Int(p, "intervalo"),
                            LastKm = Int(p, "ultimoKm"),
                            NextKm = Int(p, "proximoKm"),
                            Date = Date(p, "fecha"),
                            Notes = Str(p, "obs"),
                            CreatedDate = now
                        });
                        Created("programados");
                    }

                    foreach (var t in Items(d.Data, "llantas"))
                    {
                        if (Str(t, "posicion") is not { } position)
                        {
                            continue;
                        }

                        context.TruckTire.Add(new TruckTire
                        {
                            TruckId = truck.Id,
                            Position = position,
                            Brand = Str(t, "marca"),
                            TreadDepthMm = Dec(t, "labrado"),
                            PressurePsi = Int(t, "presion"),
                            Condition = Str(t, "estado") switch { "B" => "G", "R" => "F", "M" => "P", _ => null },
                            Notes = Str(t, "obs"),
                            CreatedDate = now
                        });
                        Created("llantas");
                    }
                    await context.SaveChangesAsync();
                }

                foreach (var d in Of("vencimientos"))
                {
                    var document = Str(d.Data, "documento");
                    var expiration = Date(d.Data, "fechaVence");
                    if (document == null || expiration == null || !truckByPlate.TryGetValue(Plate(Str(d.Data, "placa")), out var truckId))
                    {
                        warnings.Add($"vencimientos/{d.Id}: skipped, missing data or unknown truck.");
                        continue;
                    }

                    if (await context.DocumentExpiration.AnyAsync(x => x.TruckId == truckId && x.Document == document && x.ExpirationDate == expiration))
                    {
                        Existing("vencimientos");
                        continue;
                    }

                    context.DocumentExpiration.Add(new DocumentExpiration { TruckId = truckId, Document = document, ExpirationDate = expiration.Value, LegacyId = Legacy(d.Id), CreatedDate = now });
                    Created("vencimientos");
                }
                await context.SaveChangesAsync();

                var knownTrips = (await context.Trip.AsNoTracking().Where(x => x.LegacyId != null).Select(x => x.LegacyId!).ToListAsync()).ToHashSet();
                var tripByLegacy = new Dictionary<string, Trip>();
                foreach (var d in Of("viajes"))
                {
                    var date = Date(d.Data, "fecha");
                    var clientName = Str(d.Data, "cliente");
                    if (Legacy(d.Id) is { } legacy && knownTrips.Contains(legacy))
                    {
                        Existing("viajes");
                        continue;
                    }

                    var tripPlate = Plate(Str(d.Data, "placa"));
                    if (date == null || clientName == null || tripPlate == "")
                    {
                        warnings.Add($"viajes/{d.Id}: skipped, missing date, client or plate.");
                        continue;
                    }

                    if (!truckByPlate.TryGetValue(tripPlate, out var truckId))
                    {
                        var truck = new Truck { LicensePlate = tripPlate, IsActive = false, CreatedDate = now };
                        context.Truck.Add(truck);
                        await context.SaveChangesAsync();
                        truckId = truck.Id;
                        truckByPlate[tripPlate] = truckId;
                        warnings.Add($"volquetas: '{tripPlate}' did not exist and was created as inactive from its trips.");
                        Created("volquetas");
                    }

                    if (!clientByName.TryGetValue(clientName.ToLowerInvariant(), out var clientId))
                    {
                        var client = new Client { Name = clientName, CreatedDate = now };
                        context.Client.Add(client);
                        await context.SaveChangesAsync();
                        clientId = client.Id;
                        clientByName[clientName.ToLowerInvariant()] = clientId;
                        warnings.Add($"clientes: '{clientName}' did not exist and was created from its trips.");
                        Created("clientes");
                    }

                    int? worksiteId = Str(d.Data, "obraId") is { } legacyWorksite && worksiteByLegacy.TryGetValue(legacyWorksite, out var wid) ? wid : null;
                    var trip = new Trip
                    {
                        Date = date.Value,
                        TruckId = truckId,
                        ClientId = clientId,
                        WorksiteId = worksiteId,
                        Type = Str(d.Data, "tipo") == "botadero" ? "dump" : "material",
                        ReceiptNumber = Str(d.Data, "recibo"),
                        DispatchNote = Str(d.Data, "remision"),
                        Material = Str(d.Data, "material") ?? "",
                        Unit = Str(d.Data, "unidad") == "t" ? "ton" : "m3",
                        Quantity = Dec(d.Data, "cantidad") ?? Dec(d.Data, "m3") ?? 0,
                        Km = Dec(d.Data, "km") is > 0 and var km ? km : null,
                        VolumeM3 = Dec(d.Data, "m3") ?? 0,
                        PricePerM3 = Dec(d.Data, "valorM3") ?? 0,
                        IsManualPrice = Flag(d.Data, "precioManual", false),
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    };
                    context.Trip.Add(trip);
                    tripByLegacy[d.Id] = trip;
                    Created("viajes");
                }
                await context.SaveChangesAsync();

                var statementByLegacy = new Dictionary<string, BillingStatement>();
                foreach (var d in Of("relaciones"))
                {
                    var number = Int(d.Data, "numero");
                    if (number == null || Str(d.Data, "cliente") is not { } clientName || !clientByName.TryGetValue(clientName.ToLowerInvariant(), out var clientId))
                    {
                        warnings.Add($"relaciones/{d.Id}: skipped, missing number or unknown client.");
                        continue;
                    }

                    var found = await context.BillingStatement.FirstOrDefaultAsync(x => x.ClientId == clientId && x.Number == number);
                    if (found != null)
                    {
                        statementByLegacy[d.Id] = found;
                        Existing("relaciones");
                        continue;
                    }

                    var statement = new BillingStatement
                    {
                        Number = number.Value,
                        ClientId = clientId,
                        Date = Date(d.Data, "fecha") ?? DateOnly.FromDateTime(now),
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    };
                    context.BillingStatement.Add(statement);
                    await context.SaveChangesAsync();
                    statementByLegacy[d.Id] = statement;
                    Created("relaciones");

                    foreach (var legacyWorksite in Items(d.Data, "obras").Select(x => x.GetString()))
                    {
                        if (legacyWorksite != null && worksiteByLegacy.TryGetValue(legacyWorksite, out var wid))
                        {
                            context.BillingStatementWorksite.Add(new BillingStatementWorksite { BillingStatementId = statement.Id, WorksiteId = wid, CreatedDate = now });
                        }
                    }

                    foreach (var legacyTrip in Items(d.Data, "viajes").Select(x => x.GetString()))
                    {
                        if (legacyTrip != null && tripByLegacy.TryGetValue(legacyTrip, out var linked))
                        {
                            linked.BillingStatementId = statement.Id;
                        }
                    }
                }
                foreach (var pair in tripByLegacy)
                {
                    if (Str(docs["viajes"].First(x => x.Id == pair.Key).Data, "relacion") is { } legacyStatement && statementByLegacy.TryGetValue(legacyStatement, out var statement) && pair.Value.BillingStatementId == null)
                    {
                        pair.Value.BillingStatementId = statement.Id;
                    }
                }
                await context.SaveChangesAsync();

                var invoiceByLegacy = new Dictionary<string, Invoice>();
                foreach (var d in Of("facturas"))
                {
                    var number = Str(d.Data, "numero");
                    if (number == null || Str(d.Data, "cliente") is not { } clientName || !clientByName.TryGetValue(clientName.ToLowerInvariant(), out var clientId))
                    {
                        warnings.Add($"facturas/{d.Id}: skipped, missing number or unknown client.");
                        continue;
                    }

                    var found = await context.Invoice.FirstOrDefaultAsync(x => x.Number == number);
                    if (found != null)
                    {
                        invoiceByLegacy[d.Id] = found;
                        Existing("facturas");
                        continue;
                    }

                    var invoice = new Invoice
                    {
                        Number = number,
                        ClientId = clientId,
                        IssueDate = Date(d.Data, "emision") ?? DateOnly.FromDateTime(now),
                        Amount = Dec(d.Data, "valor") ?? 0,
                        Status = InvoiceStatus(Str(d.Data, "estado")),
                        PaidDate = Date(d.Data, "fechaPago"),
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    };
                    context.Invoice.Add(invoice);
                    await context.SaveChangesAsync();
                    invoiceByLegacy[d.Id] = invoice;
                    Created("facturas");

                    foreach (var payment in Items(d.Data, "abonos"))
                    {
                        context.InvoicePayment.Add(new InvoicePayment
                        {
                            InvoiceId = invoice.Id,
                            Date = Date(payment, "fecha") ?? invoice.IssueDate,
                            Amount = Dec(payment, "valor") ?? 0,
                            Note = Str(payment, "nota"),
                            RecordedBy = Str(payment, "quien"),
                            CreatedDate = now
                        });
                        Created("abonos");
                    }

                    foreach (var legacyTrip in Items(d.Data, "viajes").Select(x => x.GetString()))
                    {
                        if (legacyTrip != null && tripByLegacy.TryGetValue(legacyTrip, out var linked))
                        {
                            linked.InvoiceId = invoice.Id;
                        }
                    }
                }
                foreach (var pair in tripByLegacy)
                {
                    var numberText = Str(docs["viajes"].First(x => x.Id == pair.Key).Data, "factura");
                    if (numberText != null && pair.Value.InvoiceId == null && invoiceByLegacy.Values.FirstOrDefault(x => x.Number == numberText) is { } byNumber)
                    {
                        pair.Value.InvoiceId = byNumber.Id;
                    }
                }
                foreach (var d in Of("relaciones"))
                {
                    if (statementByLegacy.TryGetValue(d.Id, out var statement) && statement.InvoiceId == null && Str(d.Data, "facturaId") is { } legacyInvoice && invoiceByLegacy.TryGetValue(legacyInvoice, out var invoice))
                    {
                        statement.InvoiceId = invoice.Id;
                    }
                }
                await context.SaveChangesAsync();

                var knownExpenses = (await context.Expense.AsNoTracking().Where(x => x.LegacyId != null).Select(x => x.LegacyId!).ToListAsync()).ToHashSet();
                var expenseByLegacy = new Dictionary<string, Expense>();
                foreach (var d in Of("gastos"))
                {
                    var date = Date(d.Data, "fecha");
                    if (Legacy(d.Id) is { } legacy && knownExpenses.Contains(legacy))
                    {
                        Existing("gastos");
                        continue;
                    }

                    var plate = Plate(Str(d.Data, "placa"));
                    if (date == null)
                    {
                        warnings.Add($"gastos/{d.Id}: skipped, missing date.");
                        continue;
                    }

                    var expense = new Expense
                    {
                        Date = date.Value,
                        TruckId = plate != "" && plate != "GENERAL" && truckByPlate.TryGetValue(plate, out var truckId) ? truckId : null,
                        Category = Str(d.Data, "categoria") ?? "Other",
                        Description = Str(d.Data, "descripcion"),
                        Supplier = Str(d.Data, "proveedor"),
                        Amount = Dec(d.Data, "valor") ?? 0,
                        WorksiteId = Str(d.Data, "obraId") is { } legacyWorksite && worksiteByLegacy.TryGetValue(legacyWorksite, out var wid) ? wid : null,
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    };
                    context.Expense.Add(expense);
                    expenseByLegacy[d.Id] = expense;
                    Created("gastos");
                }
                await context.SaveChangesAsync();

                foreach (var d in Of("porpagar"))
                {
                    var date = Date(d.Data, "fecha");
                    var supplier = Str(d.Data, "proveedor");
                    if (date == null || supplier == null)
                    {
                        warnings.Add($"porpagar/{d.Id}: skipped, missing date or supplier.");
                        continue;
                    }

                    if (Legacy(d.Id) is { } legacy && await context.AccountPayable.AnyAsync(x => x.LegacyId == legacy))
                    {
                        Existing("por pagar");
                        continue;
                    }

                    var plate = Plate(Str(d.Data, "placa"));
                    context.AccountPayable.Add(new AccountPayable
                    {
                        Date = date.Value,
                        TruckId = plate != "" && plate != "GENERAL" && truckByPlate.TryGetValue(plate, out var truckId) ? truckId : null,
                        Category = Str(d.Data, "categoria") ?? "Other",
                        Description = Str(d.Data, "descripcion"),
                        Supplier = supplier,
                        SupplierInvoice = Str(d.Data, "factura"),
                        Amount = Dec(d.Data, "valor") ?? 0,
                        TermDays = Int(d.Data, "plazo"),
                        Status = InvoiceStatus(Str(d.Data, "estado")),
                        PaidDate = Date(d.Data, "fechaPago"),
                        ExpenseId = Str(d.Data, "gastoId") is { } legacyExpense && expenseByLegacy.TryGetValue(legacyExpense, out var expense) ? expense.Id : null,
                        WorksiteId = Str(d.Data, "obraId") is { } legacyWorksite && worksiteByLegacy.TryGetValue(legacyWorksite, out var wid) ? wid : null,
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    });
                    Created("por pagar");
                }

                foreach (var d in Of("mantenimientos"))
                {
                    var date = Date(d.Data, "fecha");
                    if (date == null || Str(d.Data, "descripcion") is not { } description || !truckByPlate.TryGetValue(Plate(Str(d.Data, "placa")), out var truckId))
                    {
                        warnings.Add($"mantenimientos/{d.Id}: skipped, missing data or unknown truck.");
                        continue;
                    }

                    if (Legacy(d.Id) is { } legacy && await context.Maintenance.AnyAsync(x => x.LegacyId == legacy))
                    {
                        Existing("mantenimientos");
                        continue;
                    }

                    context.Maintenance.Add(new Maintenance
                    {
                        TruckId = truckId,
                        Date = date.Value,
                        Km = Int(d.Data, "km"),
                        Type = Str(d.Data, "tipo") == "C" ? "C" : "P",
                        System = Str(d.Data, "sistema"),
                        Description = description,
                        Parts = Str(d.Data, "repuestos"),
                        Workshop = Str(d.Data, "taller"),
                        Amount = Dec(d.Data, "valor") ?? 0,
                        ScheduledActivity = Str(d.Data, "actividad"),
                        ExpenseId = Str(d.Data, "gastoId") is { } legacyExpense && expenseByLegacy.TryGetValue(legacyExpense, out var expense) ? expense.Id : null,
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    });
                    Created("mantenimientos");
                }

                foreach (var d in Of("operacion"))
                {
                    var month = Date(d.Data, "mes");
                    if (month == null || !truckByPlate.TryGetValue(Plate(Str(d.Data, "placa")), out var truckId))
                    {
                        warnings.Add($"operacion/{d.Id}: skipped, missing month or unknown truck.");
                        continue;
                    }

                    if (await context.MonthlyOperation.AnyAsync(x => x.TruckId == truckId && x.Month == month))
                    {
                        Existing("operacion mensual");
                        continue;
                    }

                    context.MonthlyOperation.Add(new MonthlyOperation
                    {
                        TruckId = truckId,
                        Month = month.Value,
                        StartKm = Int(d.Data, "kmInicio"),
                        EndKm = Int(d.Data, "kmFin"),
                        Gallons = Dec(d.Data, "galones"),
                        Days = Int(d.Data, "dias"),
                        Hours = Dec(d.Data, "horas"),
                        LegacyId = Legacy(d.Id),
                        CreatedDate = now
                    });
                    Created("operacion mensual");
                }

                foreach (var d in Of("novedades"))
                {
                    var date = Date(d.Data, "fecha");
                    if (date == null || Str(d.Data, "texto") is not { } text || !truckByPlate.TryGetValue(Plate(Str(d.Data, "placa")), out var truckId))
                    {
                        warnings.Add($"novedades/{d.Id}: skipped, missing data or unknown truck.");
                        continue;
                    }

                    if (Legacy(d.Id) is { } legacy && await context.Incident.AnyAsync(x => x.LegacyId == legacy))
                    {
                        Existing("novedades");
                        continue;
                    }

                    context.Incident.Add(new Incident { TruckId = truckId, Date = date.Value, Text = text, ReportedBy = Str(d.Data, "quien"), LegacyId = Legacy(d.Id), CreatedDate = now });
                    Created("novedades");
                }
                await context.SaveChangesAsync();

                Console.WriteLine(apply ? "MODE: APPLY (changes are saved)" : "MODE: DRY RUN (everything is rolled back)");
                Console.WriteLine($"Source: {path}");
                Console.WriteLine($"Example documents skipped: {examplesSkipped}{(includeExamples ? "" : " (use --include-examples to import them)")}");
                Console.WriteLine();
                Console.WriteLine($"{"Collection",-20}{"Created",10}{"Already there",16}");
                foreach (var key in created.Keys.Union(existing.Keys).OrderBy(x => x))
                {
                    Console.WriteLine($"{key,-20}{created.GetValueOrDefault(key),10}{existing.GetValueOrDefault(key),16}");
                }

                if (warnings.Count > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Warnings ({warnings.Count}):");
                    foreach (var warning in warnings.Distinct().Take(30))
                    {
                        Console.WriteLine($"  {warning}");
                    }
                }

                var tripDocs = Of("viajes").Where(d => tripByLegacy.ContainsKey(d.Id)).ToList();
                var sourceIncome = tripDocs.GroupBy(d => (Date(d.Data, "fecha") ?? default).ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToDictionary(g => g.Key, g => g.Sum(d => Dec(d.Data, "total") ?? 0));
                var sourceExpense = Of("gastos").Where(d => expenseByLegacy.ContainsKey(d.Id)).GroupBy(d => (Date(d.Data, "fecha") ?? default).ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToDictionary(g => g.Key, g => g.Sum(d => Dec(d.Data, "valor") ?? 0));

                var importedTrips = tripByLegacy.Values.Select(x => x.Id).ToList();
                var targetIncome = (await context.Trip.AsNoTracking().Where(x => importedTrips.Contains(x.Id)).ToListAsync())
                    .GroupBy(x => x.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToDictionary(g => g.Key, g => g.Sum(x => x.Total));
                var importedExpenses = expenseByLegacy.Values.Select(x => x.Id).ToList();
                var targetExpense = (await context.Expense.AsNoTracking().Where(x => importedExpenses.Contains(x.Id)).ToListAsync())
                    .GroupBy(x => x.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

                Console.WriteLine();
                Console.WriteLine("Reconciliation (panel vs SQL):");
                Console.WriteLine($"{"Month",-10}{"Income panel",16}{"Income SQL",16}{"Expense panel",16}{"Expense SQL",16}  Result");
                var allMonths = sourceIncome.Keys.Union(sourceExpense.Keys).Union(targetIncome.Keys).Union(targetExpense.Keys).OrderBy(x => x).ToList();
                var mismatches = 0;
                foreach (var m in allMonths)
                {
                    var tripsOfMonth = tripDocs.Where(d => (Date(d.Data, "fecha") ?? default).ToString("yyyy-MM", CultureInfo.InvariantCulture) == m).ToList();
                    var incomeOk = tripsOfMonth.All(d => Math.Abs((Dec(d.Data, "total") ?? 0) - tripByLegacy[d.Id].Total) <= 1);
                    var ok = incomeOk && sourceExpense.GetValueOrDefault(m) == targetExpense.GetValueOrDefault(m);
                    mismatches += ok ? 0 : 1;
                    Console.WriteLine($"{m,-10}{sourceIncome.GetValueOrDefault(m),16:N0}{targetIncome.GetValueOrDefault(m),16:N0}{sourceExpense.GetValueOrDefault(m),16:N0}{targetExpense.GetValueOrDefault(m),16:N0}  {(ok ? "OK" : "DIFF")}");
                }

                var roundedTrips = tripDocs.Count(d => (Dec(d.Data, "total") ?? 0) != tripByLegacy[d.Id].Total);
                if (roundedTrips > 0)
                {
                    Console.WriteLine($"{roundedTrips} trip(s) differ by 1 peso or less: the panel rounded with floating point and SQL rounds exactly (volume x price per m3).");
                }

                var sourceReceivable = Of("facturas").Where(d => invoiceByLegacy.ContainsKey(d.Id) && InvoiceStatus(Str(d.Data, "estado")) != "paid")
                    .Sum(d => Math.Max(0, (Dec(d.Data, "valor") ?? 0) - Items(d.Data, "abonos").Sum(a => Dec(a, "valor") ?? 0)));
                var importedInvoices = invoiceByLegacy.Values.Select(x => x.Id).ToList();
                var targetInvoices = await context.Invoice.AsNoTracking().Where(x => importedInvoices.Contains(x.Id) && x.Status != "paid").ToListAsync();
                var targetPayments = await context.InvoicePayment.AsNoTracking().Where(x => importedInvoices.Contains(x.InvoiceId)).ToListAsync();
                var targetReceivable = targetInvoices.Sum(i => Math.Max(0, i.Amount - targetPayments.Where(p => p.InvoiceId == i.Id).Sum(p => p.Amount)));
                var receivableOk = sourceReceivable == targetReceivable;
                mismatches += receivableOk ? 0 : 1;
                Console.WriteLine($"Receivable: panel {sourceReceivable:N0} / SQL {targetReceivable:N0}  {(receivableOk ? "OK" : "DIFF")}");

                var sourcePayable = Of("porpagar").Where(d => InvoiceStatus(Str(d.Data, "estado")) != "paid").Sum(d => Dec(d.Data, "valor") ?? 0);
                var targetPayable = await context.AccountPayable.AsNoTracking().Where(x => x.LegacyId != null && x.Status != "paid").SumAsync(x => x.Amount);
                var payableOk = sourcePayable == targetPayable;
                mismatches += payableOk ? 0 : 1;
                Console.WriteLine($"Payable:    panel {sourcePayable:N0} / SQL {targetPayable:N0}  {(payableOk ? "OK" : "DIFF")}");
                Console.WriteLine();
                Console.WriteLine(mismatches == 0 ? "Everything matches." : $"{mismatches} difference(s) found. Review them before applying.");

                if (apply)
                {
                    await transaction.CommitAsync();
                    Console.WriteLine("Changes saved.");
                }
                else
                {
                    await transaction.RollbackAsync();
                    Console.WriteLine("Nothing was saved. Run again with --apply to save.");
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine("The import failed and everything was rolled back.");
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
