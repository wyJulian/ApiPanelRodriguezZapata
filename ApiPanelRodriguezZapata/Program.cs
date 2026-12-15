using ApiPanelRodriguezZapata.Services;
using ApiPanelRodriguezZapata.Settings;
using Application;
using Application.IServices;
using DAL;
using DAL.Repositories;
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
using Domain.Reports;
using Application.Portfolio;
using Application.Trips;
using Domain.Trips;
using Domain.Trucks;
using Domain.Users;
using Domain.Worksites;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Threading.RateLimiting;
using Domain.BillingStatementWorksites;
using Domain.AccountPayablePayments;
using Domain.InvoicePayments;
using Domain.TruckScheduledMaintenances;
using Domain.TruckTires;
using Domain.Materials;
using Domain.Pages;
using Domain.RolePermissions;
using Domain.Roles;
using Domain.UserRoles;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 12 * 1024 * 1024);

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IWorksiteRepository, WorksiteRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<ITruckRepository, TruckRepository>();
builder.Services.AddScoped<ITruckScheduledMaintenanceRepository, TruckScheduledMaintenanceRepository>();
builder.Services.AddScoped<ITruckTireRepository, TruckTireRepository>();
builder.Services.AddScoped<IMonthlyOperationRepository, MonthlyOperationRepository>();
builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<IDocumentExpirationRepository, DocumentExpirationRepository>();
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<ITripCalculator, TripCalculator>();
builder.Services.AddScoped<IBillingStatementRepository, BillingStatementRepository>();
builder.Services.AddScoped<IBillingStatementWorksiteRepository, BillingStatementWorksiteRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IInvoicePaymentRepository, InvoicePaymentRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IAccountPayableRepository, AccountPayableRepository>();
builder.Services.AddScoped<IAccountPayablePaymentRepository, AccountPayablePaymentRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<ClientStatementBuilder>();

builder.Services.AddValidatorsFromAssembly(typeof(AssemblyReference).Assembly);

try
{
    ValidatorOptions.Global.LanguageManager.Culture = new System.Globalization.CultureInfo("es");
}
catch (System.Globalization.CultureNotFoundException)
{
}

var fieldLabels = new Dictionary<string, string>
{
    ["Name"] = "Nombre", ["TaxId"] = "NIT", ["Phone"] = "Teléfono", ["Email"] = "Correo", ["Date"] = "Fecha",
    ["TruckId"] = "Volqueta", ["ClientId"] = "Cliente", ["WorksiteId"] = "Obra", ["Material"] = "Material",
    ["Type"] = "Tipo", ["Quantity"] = "Cantidad", ["Km"] = "Km", ["PricePerM3"] = "Valor por m³",
    ["Amount"] = "Valor", ["Number"] = "Número", ["IssueDate"] = "Fecha de emisión", ["LicensePlate"] = "Placa",
    ["Password"] = "Contraseña", ["NewPassword"] = "Nueva contraseña", ["CurrentPassword"] = "Contraseña actual",
    ["Description"] = "Descripción", ["Category"] = "Categoría", ["Supplier"] = "Proveedor", ["Status"] = "Estado",
    ["Month"] = "Mes", ["Year"] = "Año", ["Axles"] = "Ejes", ["Brand"] = "Marca", ["Model"] = "Modelo",
    ["Notes"] = "Notas", ["Note"] = "Nota", ["Address"] = "Dirección", ["City"] = "Ciudad", ["Phones"] = "Teléfonos",
    ["Route"] = "Ruta", ["TermDays"] = "Plazo en días", ["BedCapacityM3"] = "Capacidad en m³",
    ["DensityTonsPerM3"] = "Densidad", ["KmTariff"] = "Tarifa por km", ["Location"] = "Ubicación",
    ["Contact"] = "Contacto", ["ReceiptNumber"] = "N.º de recibo", ["DispatchNote"] = "N.º de remisión",
    ["ChargeType"] = "Formato de cobro", ["DefaultKm"] = "Km del trayecto", ["TripPrice"] = "Valor del viaje", ["TripValue"] = "Valor del viaje", ["PaymentMethod"] = "Forma de pago", ["Subtotal"] = "Subtotal", ["Tax"] = "IVA", ["Withholding"] = "Retención", ["CreditNote"] = "Nota crédito", ["Unit"] = "Unidad", ["Id"] = "Código"
};
ValidatorOptions.Global.DisplayNameResolver = (_, member, _) => member != null && fieldLabels.TryGetValue(member.Name, out var label) ? label : member?.Name;
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AssemblyReference).Assembly));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPageRepository, PageRepository>();
builder.Services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<ITokenService, TokenService>();
if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(builder.Configuration["Pdfs:RootPath"]))
{
    builder.Configuration["Pdfs:RootPath"] = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "pdfs");
}

builder.Services.Configure<PdfSetting>(builder.Configuration.GetSection("Pdfs"));

var pdfRoot = builder.Configuration.GetSection("Pdfs").Get<PdfSetting>()?.RootPath;
if (string.IsNullOrWhiteSpace(pdfRoot))
{
    throw new InvalidOperationException("Pdfs:RootPath is missing. Set it in appsettings.Development.json, user-secrets (an empty value there overrides the other files) or an environment variable.");
}

try
{
    Directory.CreateDirectory(pdfRoot);
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
{
    throw new InvalidOperationException($"Pdfs:RootPath '{pdfRoot}' cannot be created or used: {ex.Message}", ex);
}

builder.Services.AddScoped<IPdfStorage, PdfStorage>();
builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<EmailSetting>(builder.Configuration.GetSection("Email"));

var email = builder.Configuration.GetSection("Email").Get<EmailSetting>() ?? new EmailSetting();
if (string.IsNullOrWhiteSpace(email.Password))
{
    if (!builder.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("Email:Password is missing. Set it with user-secrets or an environment variable.");
    }

    builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();
}
else
{
    if (string.IsNullOrWhiteSpace(email.User))
    {
        throw new InvalidOperationException("Email:User is missing. It is the account that sends the emails; set it with user-secrets or an environment variable.");
    }

    builder.Services.AddScoped<IEmailSender, GmailEmailSender>();
}

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.Configure<FrontendSetting>(builder.Configuration.GetSection("Frontend"));

var frontend = builder.Configuration.GetSection("Frontend").Get<FrontendSetting>() ?? new FrontendSetting();
if (!Uri.TryCreate(frontend.BaseUrl, UriKind.Absolute, out var frontendUrl) || (frontendUrl.Scheme != Uri.UriSchemeHttps && !frontendUrl.IsLoopback && !builder.Environment.IsDevelopment()))
{
    throw new InvalidOperationException("Frontend:BaseUrl must be an absolute URL (https outside development, except localhost). Set it in appsettings or an environment variable.");
}

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
if (!builder.Environment.IsDevelopment() && !frontendUrl.IsLoopback && !corsOrigins.Any(x => x.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
{
    throw new InvalidOperationException("Cors:Origins needs at least one https origin (the address of the front). Set Cors__Origins__0 in an environment variable.");
}

builder.Services.AddScoped<IAccountEmails, AccountEmails>();

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSetting>() ?? new JwtSetting();
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
{
    throw new InvalidOperationException("Jwt:Key is missing or shorter than 32 characters. Set it with user-secrets or an environment variable.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            NameClaimType = "name",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (string.IsNullOrEmpty(context.Request.Headers.Authorization) && context.Request.Cookies.TryGetValue(SessionCookie.Name, out var cookie))
                {
                    context.Token = cookie;
                }

                return Task.CompletedTask;
            },
            OnTokenValidated = async context =>
            {
                var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                var id = int.Parse(context.Principal!.FindFirst("sub")!.Value);
                var version = int.Parse(context.Principal.FindFirst("tv")?.Value ?? "-1");
                var user = await users.GetUserByIdAsync(id);
                if (user == null || !user.IsActive || user.TokenVersion != version)
                {
                    context.Fail("The session is no longer valid.");
                }
            },
            OnChallenge = async context =>
            {
                context.HandleResponse();
                var header = context.Request.Headers.Authorization.ToString();
                var code = "token_missing";
                var message = "Debes iniciar sesión.";
                if (header.StartsWith("Bearer Bearer", StringComparison.OrdinalIgnoreCase))
                {
                    code = "token_duplicated_bearer";
                    message = "El encabezado Authorization repite la palabra «Bearer».";
                }
                else if (context.AuthenticateFailure is SecurityTokenExpiredException)
                {
                    code = "token_expired";
                    message = "Tu sesión venció. Entra de nuevo.";
                }
                else if (context.AuthenticateFailure != null)
                {
                    var revoked = context.AuthenticateFailure.Message == "The session is no longer valid.";
                    code = revoked ? "session_invalid" : "token_invalid";
                    message = revoked ? "La sesión ya no es válida. Entra de nuevo." : "La sesión no es válida.";
                }

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = context.AuthenticateFailure == null ? "Bearer" : "Bearer error=\"invalid_token\"";
                await context.Response.WriteAsJsonAsync(new { error = message, code });
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { error = "No tienes permiso para hacer esto." });
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()
    .WithExposedHeaders("Content-Disposition")));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 300, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("upload", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = [] });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (args.Length > 0 && args[0] == "--create-user")
{
    await UserBootstrap.RunAsync(app.Services, args);
    return;
}

if (args.Length > 0 && args[0] == "--send-test-email")
{
    await EmailBootstrap.RunAsync(app.Services, args);
    return;
}

if (args.Length > 0 && args[0] == "--import-panel")
{
    await PanelImporter.RunAsync(app.Services, args);
    return;
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors();

app.Use(async (context, next) =>
{
    var request = context.Request;
    var changesData = !HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method) && !HttpMethods.IsOptions(request.Method) && !HttpMethods.IsTrace(request.Method);
    if (changesData && request.Cookies.ContainsKey(SessionCookie.Name) && string.IsNullOrEmpty(request.Headers.Authorization) && request.Headers[SessionCookie.RequestedWithHeader] != SessionCookie.RequestedWithValue)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsJsonAsync(new { error = "A la solicitud le falta el encabezado requerido." });
        return;
    }

    await next();
});

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        app.Logger.LogError(ex, "Unhandled error in {Method} {Path}", context.Request.Method, context.Request.Path);
        if (!context.Response.HasStarted)
        {
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "Ocurrió un error inesperado. Inténtalo de nuevo.", traceId = context.TraceIdentifier });
        }
    }
});

app.UseAuthentication();

app.UseAuthorization();

app.UseRateLimiter();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
    {
        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new[] { new { propertyName = "Unique", errorMessage = "Ya existe un registro con ese mismo valor." } });
    }
});

app.MapGet("/health", async (ApplicationDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct)
        ? Results.Ok(new { status = "ok" })
        : Results.Json(new { status = "database_unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable))
    .AllowAnonymous();

app.MapControllers();
app.Map("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();
