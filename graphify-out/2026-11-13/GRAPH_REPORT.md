# Graph Report - ApiPanelRodriguezZapata  (2026-11-13)

## Corpus Check
- 572 files · ~66,393 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1 file(s) not represented in the graph (top: .user 1)

## Summary
- 3830 nodes · 9176 edges · 222 communities (175 shown, 47 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 704 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- EntityTypeBuilder
- AttachInvoicePdfCommand
- fluentvalidation
- DocumentExpiration
- Domain.Roles
- GetResultsHandler.Handle
- WorksitePrice
- BillingStatementWorksite
- domain_trucks
- ResetPasswordCommand
- UserRole
- ResultsDTO
- Análisis: del panel en Python a Angular + .NET
- microsoft_aspnetcore_mvc
- TruckTireController
- AlertsDTO
- Truck
- InvoiceDTO
- TruckTireDTO
- ITruckTireRepository
- BillingStatementDTO
- AbstractValidator
- IncidentController
- DashboardDTO
- UpdateTruckCommand
- TruckDTO
- ClientDTO
- UpdateWorksiteCommand
- IBillingStatementRepository.GetBillingStatementByIdAsync
- User
- ExpenseDTO
- CreateTruckCommand
- ApiPanelRodriguezZapata.csproj
- mediatr
- Domain.WorksitePrices
- MarkInvoicePaidCommand
- ComposeBillingStatementCommand
- Program.cs
- Client
- ApplicationDbContext
- PortfolioInvoiceDTO
- ProducesResponseType
- TripDTO
- UserDTO
- Trip
- Domain.Trucks
- BillingStatement
- IClientRepository
- GetAllWorksiteHandler
- Expense
- Domain.Companies
- AccountPayable
- AccountPayableRepository
- MonthlyOperation
- GetIncidentByIdQuery
- RecomposeBillingStatementCommand
- TruckScheduledMaintenance
- Task
- 01_CrearBaseDeDatos.sql
- DocumentExpirationDTO
- Invoice
- Domain.MonthlyOperations
- Maintenance
- GetInvoiceByIdHandler
- ExpenseController
- http
- UpdateTripCommand
- ResultTruckDTO
- IncidentRepository
- LoginHandler.Handle
- Domain.Incidents
- CreateTripCommand
- WorksiteDTO
- ChangePasswordHandler.cs
- Worksite
- AccountPayableDTO
- CompanyDTO
- MaintenanceDTO
- IWorksitePriceRepository
- Domain.Clients
- CreateMaintenanceCommand
- CreateUserCommand
- Company
- Incident
- ResultCategoryDTO
- Domain.DocumentExpirations
- Role
- microsoft_entityframeworkcore
- UpdateTruckTireCommand
- Domain.Trips
- CreateCompanyCommand
- UpdateCompanyCommand
- MonthlyOperationDTO
- RolePermission
- UpdateUserCommand
- TruckScheduledMaintenanceDTO
- IRequestHandler
- MonthlyOperationController
- CreateMonthlyOperationCommand
- IncidentDTO
- UpdateAccountPayableCommand
- RoleDTO
- InvoiceBalance
- DeleteMonthlyOperationCommand
- SearchQuery
- UpdateExpenseCommand
- CalendarDTO
- GetExpenseByIdHandler
- GetAllTripQuery
- MaintenanceController
- TruckScheduledMaintenanceController
- CreateAccountPayableCommand
- SessionUserDTO
- UpdateMonthlyOperationCommand
- UpdateTruckScheduledMaintenanceCommand
- PageDTO
- HttpGet
- CreateExpenseCommand
- Domain.Reports
- GetCompanyByIdHandler
- CancellationToken
- TokenService.cs
- UpdateDocumentExpirationCommand
- DeleteMaintenanceCommand
- GetResultsQuery
- CreateInvoiceCommand
- TruckRepository
- InvoicePayment
- DeleteCompanyCommand
- CreateTruckScheduledMaintenanceCommand
- CreateIncidentCommand
- CreateTruckTireCommand
- 02_TablaUser.sql
- 03_ActualizarTablaUser.sql
- CreateWorksiteCommand
- TruckTire
- UpdateInvoiceCommand
- TripController
- ITruckScheduledMaintenanceRepository
- IRequest
- CreateInvoiceHandler
- IInvoiceRepository.GetInvoiceByIdAsync
- HttpGet
- IMonthlyOperationRepository
- UpdateIncidentCommand
- TripRepository
- GetMonthlyOperationByIdHandler
- GetTruckByIdHandler
- GetPermissionsHandler
- DocumentAlertDTO
- GetPortfolioHandler.Handle
- PayableAlertDTO
- AssemblyReference.cs
- Domain.Maintenances
- IMaintenanceRepository
- PanelImporter.RunAsync
- RecomposeBillingStatementCommand
- UserRoleDTO
- UpdateMaintenanceCommand
- Domain.Users
- DocumentExpirationController
- InvoicePaymentController
- GetDashboardQuery
- GetTripByIdHandler
- DeleteExpenseCommand
- IRoleRepository.GetRoleByIdAsync
- DeleteDocumentExpirationCommand
- TruckSummaryDTO
- IRoleRepository.ExistsByNameAsync
- GetInvoicePdfHandler
- WorksiteController
- WorksitePriceController
- CompanyController
- DeleteAccountPayableValidator
- UpdatePageCommand
- DocumentExpirationRepository
- GetAccountPayableByIdHandler
- RemoveInvoicePdfHandler
- TruckTireRepository
- WorksiteRepository
- InvoiceAlertDTO
- ExportBillingStatementQuery
- UpdateBillingStatementCommand
- PageAccessAttribute
- BillingStatementRepository
- AttachBillingStatementPdfCommand
- CreateBillingStatementCommand
- GetClientByIdHandler
- UpdateClientCommand
- ExpenseRepository
- DeleteIncidentCommand
- GetMaintenanceByIdHandler
- DeleteRoleCommand
- DeleteTruckTireCommand
- GetTruckTireByIdHandler
- LogoutAllCommand
- GetBillingStatementByIdHandler
- CreateTruckHandler
- InvoiceRepository
- CreateClientCommand
- DeleteCompanyValidator
- GetTruckScheduledMaintenanceByIdQuery
- ClientRepository
- UserRoleRepository
- GetAllAccountPayableQuery
- CreateDocumentExpirationCommand
- CreateMaintenanceHandler

## God Nodes (most connected - your core abstractions)
1. `ApplicationDbContext` - 75 edges
2. `Truck` - 46 edges
3. `TruckDTO` - 45 edges
4. `User` - 44 edges
5. `Domain.Reports` - 43 edges
6. `BillingStatementDTO` - 40 edges
7. `UpdateTruckCommand` - 37 edges
8. `Domain.BillingStatements` - 35 edges
9. `InvoiceDTO` - 34 edges
10. `CreateTruckCommand` - 34 edges

## Surprising Connections (you probably didn't know these)
- `Reparto por capas (front solo muestra, back calcula)` --semantically_similar_to--> `Capas Domain, DAL, Application, API`  [INFERRED] [semantically similar]
  docs/ANALISIS_FUNCIONALIDADES.md → .ai-style-rules.md
- `Reglas de trabajo (verificar con base temporal, sin comentarios)` --semantically_similar_to--> `Cero comentarios en el código`  [INFERRED] [semantically similar]
  docs/PENDIENTES.md → .ai-style-rules.md
- `PdfStorage` --implements--> `IPdfStorage`  [EXTRACTED]
  ApiPanelRodriguezZapata/Services/PdfStorage.cs → Application/IServices/IPdfStorage.cs
- `AttachBillingStatementPdfCommand` --references--> `BillingStatementDTO`  [EXTRACTED]
  Application/BillingStatements/AttachPdf/AttachBillingStatementPdfCommand.cs → Domain/BillingStatements/BillingStatementDTO.cs
- `AttachBillingStatementPdfHandler` --references--> `BillingStatementDTO`  [EXTRACTED]
  Application/BillingStatements/AttachPdf/AttachBillingStatementPdfHandler.cs → Domain/BillingStatements/BillingStatementDTO.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Reglas de patrón cinemaback** — ai_style_rules_layers, ai_style_rules_no_foreign_keys, ai_style_rules_dto_in_handler, ai_style_rules_validator_rules, ai_style_rules_no_comments [EXTRACTED 1.00]
- **Bloques de la hoja de ruta** — docs_pendientes_block_a, docs_pendientes_block_b, docs_pendientes_block_c, docs_pendientes_block_d, docs_pendientes_block_e, docs_pendientes_block_f, docs_pendientes_block_g [EXTRACTED 1.00]

## Communities (222 total, 47 thin omitted)

### Community 0 - "EntityTypeBuilder"
Cohesion: 0.16
Nodes (8): AccountPayableConfiguration, BillingStatementWorksiteConfiguration, CompanyConfiguration, TripConfiguration, TruckConfiguration, TruckScheduledMaintenanceConfiguration, TruckTireConfiguration, UserConfiguration

### Community 1 - "AttachInvoicePdfCommand"
Cohesion: 0.07
Nodes (18): PdfStorage, PdfSetting, RootPath, GetBillingStatementPdfHandler, GetBillingStatementPdfQuery, Id, GetBillingStatementPdfValidator, AttachInvoicePdfCommand (+10 more)

### Community 2 - "fluentvalidation"
Cohesion: 0.05
Nodes (22): DeleteInvoiceCommand, Id, DeleteInvoiceValidator, Application.BillingStatements.GetById, Application.BillingStatements.Create, Domain.BillingStatements, Application.Invoices.GetPdf, Application.Invoices.Update (+14 more)

### Community 3 - "DocumentExpiration"
Cohesion: 0.18
Nodes (9): DocumentExpirationConfiguration, DocumentExpiration, CreatedDate, Document, ExpirationDate, Id, LegacyId, ModifiedDate (+1 more)

### Community 4 - "Domain.Roles"
Cohesion: 0.11
Nodes (12): SetRolePagesCommand, Id, PageIds, SetRolePagesValidator, Application.Roles.GetAll, Application.Roles.GetById, Application.Roles.Update, Application.Roles.SetPages (+4 more)

### Community 5 - "GetResultsHandler.Handle"
Cohesion: 0.14
Nodes (12): GetResultsHandler, AmountByMonth, Amount, Count, Month, Year, AmountByTruck, Amount (+4 more)

### Community 6 - "WorksitePrice"
Cohesion: 0.05
Nodes (33): CreateWorksitePriceCommand, Material, PricePerM3, WorksiteId, DeleteWorksitePriceCommand, Id, DeleteWorksitePriceValidator, GetWorksitePriceByIdHandler (+25 more)

### Community 7 - "BillingStatementWorksite"
Cohesion: 0.05
Nodes (31): CreateBillingStatementWorksiteCommand, BillingStatementId, WorksiteId, CreateBillingStatementWorksiteHandler, DeleteBillingStatementWorksiteCommand, Id, DeleteBillingStatementWorksiteHandler, DeleteBillingStatementWorksiteValidator (+23 more)

### Community 8 - "domain_trucks"
Cohesion: 0.09
Nodes (12): Application.TruckTires.Update, Application.TruckScheduledMaintenances.GetAll, Domain.TruckTires, Domain.TruckScheduledMaintenances, Application.TruckTires.GetById, Application.TruckScheduledMaintenances.Delete, Application.TruckTires.Create, Application.TruckScheduledMaintenances.Update (+4 more)

### Community 9 - "ResetPasswordCommand"
Cohesion: 0.12
Nodes (12): ChangePasswordCommand, CurrentPassword, CurrentUserId, NewPassword, ChangePasswordValidator, ResetPasswordCommand, CurrentUserId, Id (+4 more)

### Community 10 - "UserRole"
Cohesion: 0.16
Nodes (8): UserBootstrap, UserRoleConfiguration, UserRole, CreatedDate, Id, ModifiedDate, RoleId, UserId

### Community 11 - "ResultsDTO"
Cohesion: 0.10
Nodes (19): ResultMonthDTO, Collected, Expense, Income, Month, PreviousProfit, Profit, TripCount (+11 more)

### Community 12 - "Análisis: del panel en Python a Angular + .NET"
Cohesion: 0.07
Nodes (36): Reglas de estilo del back (heredadas de cinemaback), Authorize en todo controller, AllowAnonymous solo login y register, cinemaback (proyecto de referencia), Base creada con scripts SQL manuales sin migraciones, Convención de nombres de repositorios, Análisis: del panel en Python a Angular + .NET, Cuentas y seguridad (A1-A12), Contexto del negocio Rodríguez Zapata (+28 more)

### Community 14 - "TruckTireController"
Cohesion: 0.17
Nodes (4): TruckTireController, GetAllTruckTireHandler, GetAllTruckTireQuery, TruckId

### Community 15 - "AlertsDTO"
Cohesion: 0.11
Nodes (16): GetAlertsQuery, Application.Alerts.Get, AlertsDTO, Documents, Invoices, Maintenance, Payables, Total (+8 more)

### Community 16 - "Truck"
Cohesion: 0.06
Nodes (34): Truck, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CreatedDate (+26 more)

### Community 17 - "InvoiceDTO"
Cohesion: 0.13
Nodes (13): GetAllInvoiceHandler, InvoiceDTO, Amount, ClientId, CreatedDate, HasPdf, Id, IssueDate (+5 more)

### Community 18 - "TruckTireDTO"
Cohesion: 0.17
Nodes (11): TruckTireDTO, Brand, Condition, CreatedDate, Id, ModifiedDate, Notes, Position (+3 more)

### Community 19 - "ITruckTireRepository"
Cohesion: 0.08
Nodes (9): UpdateAccountPayableHandler, GetAlertsHandler, CreateMaintenanceValidator, DeleteMaintenanceHandler, UpdateMaintenanceHandler, DeleteTruckHandler, DeleteTruckValidator, DeleteWorksiteValidator (+1 more)

### Community 20 - "BillingStatementDTO"
Cohesion: 0.11
Nodes (14): CreateBillingStatementHandler, GetAllBillingStatementHandler, BillingStatementDTO, ClientId, CreatedDate, Date, FromDate, HasPdf (+6 more)

### Community 21 - "AbstractValidator"
Cohesion: 0.07
Nodes (26): CreateAccountPayableValidator, UpdateAccountPayableValidator, ComposeBillingStatementValidator, CreateDocumentExpirationValidator, UpdateDocumentExpirationValidator, CreateExpenseValidator, GetAllExpenseHandler, UpdateExpenseValidator (+18 more)

### Community 23 - "DashboardDTO"
Cohesion: 0.07
Nodes (26): ClientTotalDTO, ClientId, Name, Total, DashboardDTO, Expense, Income, LastMonths (+18 more)

### Community 24 - "UpdateTruckCommand"
Cohesion: 0.06
Nodes (31): UpdateTruckCommand, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CurrentKm (+23 more)

### Community 25 - "TruckDTO"
Cohesion: 0.06
Nodes (35): GetAllTruckHandler, GetAllTruckQuery, TruckDTO, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis (+27 more)

### Community 26 - "ClientDTO"
Cohesion: 0.19
Nodes (10): GetAllClientHandler, GetAllClientQuery, ClientDTO, CreatedDate, Email, Id, ModifiedDate, Name (+2 more)

### Community 27 - "UpdateWorksiteCommand"
Cohesion: 0.22
Nodes (9): UpdateWorksiteCommand, ClientId, Contact, Email, Id, Location, Name, Phone (+1 more)

### Community 28 - "IBillingStatementRepository.GetBillingStatementByIdAsync"
Cohesion: 0.04
Nodes (22): AttachBillingStatementPdfHandler, ComposeBillingStatementHandler, DeleteBillingStatementHandler, DeleteBillingStatementValidator, ExportBillingStatementHandler, RecomposeBillingStatementHandler, RecomposeBillingStatementValidator, RemoveBillingStatementPdfCommand (+14 more)

### Community 29 - "User"
Cohesion: 0.07
Nodes (23): UserRepository, IUserRepository, User, CreatedDate, Email, EmailConfirmed, FailedLoginAttempts, FirstName (+15 more)

### Community 30 - "ExpenseDTO"
Cohesion: 0.17
Nodes (11): ExpenseDTO, Amount, Category, CreatedDate, Date, Description, Id, ModifiedDate (+3 more)

### Community 31 - "CreateTruckCommand"
Cohesion: 0.07
Nodes (30): CreateTruckCommand, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CurrentKm (+22 more)

### Community 32 - "ApiPanelRodriguezZapata.csproj"
Cohesion: 0.08
Nodes (24): net10.0, Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.SqlServer (10.0.12), net10.0, Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.SqlServer (10.0.12), Microsoft.NET.Sdk, net10.0 (+16 more)

### Community 33 - "mediatr"
Cohesion: 0.08
Nodes (13): Application.Invoices.GetAll, Application.Pages.GetById, Application.Pages.GetAll, Application.Pages.Create, Domain.Pages, Application.InvoicePayments.Update, Application.InvoicePayments.GetAll, Application.Invoices.MarkPaid (+5 more)

### Community 34 - "Domain.WorksitePrices"
Cohesion: 0.13
Nodes (6): Application.WorksitePrices.Delete, Application.WorksitePrices.GetAll, Application.WorksitePrices.Create, Domain.WorksitePrices, Application.WorksitePrices.Update, Application.WorksitePrices.GetById

### Community 35 - "MarkInvoicePaidCommand"
Cohesion: 0.33
Nodes (5): MarkInvoicePaidCommand, Date, Id, RecordedBy, MarkInvoicePaidValidator

### Community 36 - "ComposeBillingStatementCommand"
Cohesion: 0.18
Nodes (11): ComposeBillingStatementTrip, Date, DispatchNote, IsManualPrice, Material, PricePerM3, ReceiptNumber, TruckId (+3 more)

### Community 37 - "Program.cs"
Cohesion: 0.05
Nodes (13): DAL, Application.BillingStatements.Recompose, Application.BillingStatements.Compose, Application.BillingStatementWorksites.Update, Domain.BillingStatementWorksites, Application.Maintenances.Create, Application.BillingStatementWorksites.Create, Application.BillingStatementWorksites.Delete (+5 more)

### Community 38 - "Client"
Cohesion: 0.15
Nodes (10): ClientConfiguration, Client, CreatedDate, Email, Id, LegacyId, ModifiedDate, Name (+2 more)

### Community 39 - "ApplicationDbContext"
Cohesion: 0.04
Nodes (24): ApplicationDbContext, AccountPayable, BillingStatement, BillingStatementWorksite, Client, Company, DocumentExpiration, Expense (+16 more)

### Community 40 - "PortfolioInvoiceDTO"
Cohesion: 0.12
Nodes (16): PortfolioInvoiceDTO, Amount, Balance, ClientId, ClientName, DaysToDue, DueDate, HasPdf (+8 more)

### Community 41 - "ProducesResponseType"
Cohesion: 0.06
Nodes (12): AccountPayableController, AuthController, CurrentUserId, BillingStatementController, InvoiceController, PageController, RoleController, TruckController (+4 more)

### Community 42 - "TripDTO"
Cohesion: 0.11
Nodes (18): TripDTO, BillingStatementId, ClientId, CreatedDate, Date, DispatchNote, Id, InvoiceId (+10 more)

### Community 43 - "UserDTO"
Cohesion: 0.08
Nodes (20): CreateUserHandler, GetAllUserHandler, GetAllUserQuery, GetUserByIdHandler, UpdateUserHandler, UserDTO, CreatedDate, Email (+12 more)

### Community 44 - "Trip"
Cohesion: 0.09
Nodes (19): Trip, BillingStatementId, ClientId, CreatedDate, Date, DispatchNote, Id, InvoiceId (+11 more)

### Community 45 - "Domain.Trucks"
Cohesion: 0.05
Nodes (16): Domain.Trucks, Application.AccountsPayable.Pay, Application.Trucks.GetById, Application.Expenses.GetAll, Application.Expenses.Update, Application.Trucks.GetAll, Application.AccountsPayable.Create, Application.AccountsPayable.GetAll (+8 more)

### Community 46 - "BillingStatement"
Cohesion: 0.13
Nodes (14): BillingStatementConfiguration, BillingStatement, ClientId, CreatedDate, Date, FromDate, Id, InvoiceId (+6 more)

### Community 47 - "IClientRepository"
Cohesion: 0.07
Nodes (16): CreateBillingStatementValidator, CreateClientValidator, DeleteClientCommand, Id, DeleteClientHandler, UpdateClientValidator, CreateInvoiceValidator, UpdateInvoiceValidator (+8 more)

### Community 48 - "GetAllWorksiteHandler"
Cohesion: 0.32
Nodes (4): GetAllWorksiteHandler, GetAllWorksiteQuery, ClientId, Application.Worksites.GetAll

### Community 49 - "Expense"
Cohesion: 0.13
Nodes (13): ExpenseConfiguration, Expense, Amount, Category, CreatedDate, Date, Description, Id (+5 more)

### Community 50 - "Domain.Companies"
Cohesion: 0.15
Nodes (5): Application.Companies.GetAll, Application.Companies.Create, Application.Companies.Update, Application.Companies.GetById, Domain.Companies

### Community 51 - "AccountPayable"
Cohesion: 0.10
Nodes (17): AccountPayable, Amount, Category, CreatedDate, Date, Description, ExpenseId, Id (+9 more)

### Community 54 - "MonthlyOperation"
Cohesion: 0.13
Nodes (13): MonthlyOperationConfiguration, MonthlyOperation, CreatedDate, Days, EndKm, Gallons, Hours, Id (+5 more)

### Community 55 - "GetIncidentByIdQuery"
Cohesion: 0.40
Nodes (3): GetIncidentByIdQuery, Id, GetIncidentByIdValidator

### Community 56 - "RecomposeBillingStatementCommand"
Cohesion: 0.17
Nodes (12): RecomposeBillingStatementTrip, Date, DispatchNote, Id, IsManualPrice, Material, PricePerM3, ReceiptNumber (+4 more)

### Community 57 - "TruckScheduledMaintenance"
Cohesion: 0.13
Nodes (12): TruckScheduledMaintenance, Activity, CreatedDate, Date, Id, IntervalKm, LastKm, LegacyId (+4 more)

### Community 58 - "Task"
Cohesion: 0.04
Nodes (10): GetAllBillingStatementWorksiteHandler, GetAllDocumentExpirationHandler, GetAllInvoicePaymentHandler, GetAllPageHandler, GetAllPageQuery, GetAllRoleQuery, GetAllWorksitePriceHandler, GetAllWorksitePriceQuery (+2 more)

### Community 59 - "01_CrearBaseDeDatos.sql"
Cohesion: 0.10
Nodes (19): Accounts.User, Catalog.Client, Catalog.Company, Catalog.Worksite, Catalog.WorksitePrice, Finance.AccountPayable, Finance.Expense, Finance.Invoice (+11 more)

### Community 60 - "DocumentExpirationDTO"
Cohesion: 0.16
Nodes (11): GetDocumentExpirationByIdHandler, GetDocumentExpirationByIdQuery, Id, GetDocumentExpirationByIdValidator, DocumentExpirationDTO, CreatedDate, Document, ExpirationDate (+3 more)

### Community 61 - "Invoice"
Cohesion: 0.12
Nodes (14): InvoiceConfiguration, Invoice, Amount, ClientId, CreatedDate, Id, IssueDate, LegacyId (+6 more)

### Community 62 - "Domain.MonthlyOperations"
Cohesion: 0.15
Nodes (5): Application.MonthlyOperations.Update, Application.MonthlyOperations.GetAll, Application.MonthlyOperations.GetById, Domain.MonthlyOperations, Application.MonthlyOperations.Create

### Community 63 - "Maintenance"
Cohesion: 0.10
Nodes (17): MaintenanceConfiguration, Maintenance, Amount, CreatedDate, Date, Description, ExpenseId, Id (+9 more)

### Community 64 - "GetInvoiceByIdHandler"
Cohesion: 0.20
Nodes (5): GetInvoiceByIdHandler, GetInvoiceByIdQuery, Id, GetInvoiceByIdValidator, Application.Invoices.GetById

### Community 65 - "ExpenseController"
Cohesion: 0.19
Nodes (4): ExpenseController, GetAllExpenseQuery, TruckId, WorksiteId

### Community 66 - "http"
Cohesion: 0.12
Nodes (17): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, launchUrl, applicationUrl (+9 more)

### Community 67 - "UpdateTripCommand"
Cohesion: 0.13
Nodes (15): UpdateTripCommand, BillingStatementId, ClientId, Date, DispatchNote, Id, InvoiceId, IsManualPrice (+7 more)

### Community 68 - "ResultTruckDTO"
Cohesion: 0.18
Nodes (10): ResultTruckDTO, Expense, Income, IsActive, Km, LicensePlate, Profit, TripCount (+2 more)

### Community 71 - "LoginHandler.Handle"
Cohesion: 0.11
Nodes (11): ChangePasswordHandler, LoginHandler, LoginResultDTO, Error, ExpiresAt, IsLocked, SessionEndsAt, Token (+3 more)

### Community 72 - "Domain.Incidents"
Cohesion: 0.15
Nodes (5): Domain.Incidents, Application.Incidents.Update, Application.Incidents.GetById, Application.Incidents.GetAll, Application.Incidents.Create

### Community 73 - "CreateTripCommand"
Cohesion: 0.14
Nodes (14): CreateTripCommand, BillingStatementId, ClientId, Date, DispatchNote, InvoiceId, IsManualPrice, Material (+6 more)

### Community 74 - "WorksiteDTO"
Cohesion: 0.14
Nodes (14): GetWorksiteByIdHandler, GetWorksiteByIdQuery, Id, WorksiteDTO, ClientId, Contact, CreatedDate, Email (+6 more)

### Community 75 - "ChangePasswordHandler.cs"
Cohesion: 0.14
Nodes (9): LoginCommand, Email, Password, LoginValidator, RefreshTokenCommand, CurrentUserId, SessionStart, Application.Users.Login (+1 more)

### Community 76 - "Worksite"
Cohesion: 0.13
Nodes (13): WorksiteConfiguration, Worksite, ClientId, Contact, CreatedDate, Email, Id, LegacyId (+5 more)

### Community 77 - "AccountPayableDTO"
Cohesion: 0.10
Nodes (19): PayAccountPayableCommand, Id, PaidDate, AccountPayableDTO, Amount, Category, CreatedDate, Date (+11 more)

### Community 78 - "CompanyDTO"
Cohesion: 0.15
Nodes (13): GetAllCompanyHandler, GetAllCompanyQuery, CompanyDTO, Address, City, CreatedDate, Email, Id (+5 more)

### Community 79 - "MaintenanceDTO"
Cohesion: 0.12
Nodes (15): MaintenanceDTO, Amount, CreatedDate, Date, Description, ExpenseId, Id, Km (+7 more)

### Community 80 - "IWorksitePriceRepository"
Cohesion: 0.21
Nodes (4): CreateWorksitePriceValidator, UpdateWorksitePriceValidator, DeleteWorksiteHandler, IWorksitePriceRepository

### Community 81 - "Domain.Clients"
Cohesion: 0.14
Nodes (5): Application.Clients.Update, Application.Clients.GetById, Domain.Clients, Application.Clients.GetAll, Application.Clients.Create

### Community 82 - "CreateMaintenanceCommand"
Cohesion: 0.15
Nodes (13): CreateMaintenanceCommand, Amount, Date, Description, ExpenseId, Km, Parts, RegisterExpense (+5 more)

### Community 83 - "CreateUserCommand"
Cohesion: 0.18
Nodes (10): CreateUserCommand, Email, FirstName, LastName, MiddleName, Password, PhoneNumber, RoleIds (+2 more)

### Community 84 - "Company"
Cohesion: 0.14
Nodes (12): Company, Address, City, CreatedDate, Email, Id, LegacyId, Logo (+4 more)

### Community 86 - "Incident"
Cohesion: 0.16
Nodes (10): IncidentConfiguration, Incident, CreatedDate, Date, Id, LegacyId, ModifiedDate, ReportedBy (+2 more)

### Community 87 - "ResultCategoryDTO"
Cohesion: 0.22
Nodes (7): CategoryAmountDTO, Amount, TruckId, ResultCategoryDTO, Amounts, Category, Total

### Community 88 - "Domain.DocumentExpirations"
Cohesion: 0.15
Nodes (5): Application.DocumentExpirations.GetById, Application.DocumentExpirations.Create, Application.DocumentExpirations.GetAll, Domain.DocumentExpirations, Application.DocumentExpirations.Update

### Community 89 - "Role"
Cohesion: 0.16
Nodes (8): RoleConfiguration, RoleRepository, Role, CreatedDate, Id, IsSystem, ModifiedDate, Name

### Community 91 - "UpdateTruckTireCommand"
Cohesion: 0.22
Nodes (9): UpdateTruckTireCommand, Brand, Condition, Id, Notes, Position, PressurePsi, TreadDepthMm (+1 more)

### Community 92 - "Domain.Trips"
Cohesion: 0.16
Nodes (5): Application.Trips.GetAll, Application.Trips.GetById, Application.Trips.Update, Domain.Trips, Application.Trips.Create

### Community 93 - "CreateCompanyCommand"
Cohesion: 0.17
Nodes (10): CreateCompanyCommand, Address, City, Email, Logo, Name, Phones, TaxId (+2 more)

### Community 94 - "UpdateCompanyCommand"
Cohesion: 0.18
Nodes (10): UpdateCompanyCommand, Address, City, Email, Id, Logo, Name, Phones (+2 more)

### Community 95 - "MonthlyOperationDTO"
Cohesion: 0.14
Nodes (14): GetAllMonthlyOperationHandler, GetAllMonthlyOperationQuery, TruckId, MonthlyOperationDTO, CreatedDate, Days, EndKm, Gallons (+6 more)

### Community 96 - "RolePermission"
Cohesion: 0.14
Nodes (8): RolePermissionConfiguration, RolePermissionRepository, RolePermission, CreatedDate, Id, ModifiedDate, PageId, RoleId

### Community 97 - "UpdateUserCommand"
Cohesion: 0.17
Nodes (11): UpdateUserCommand, CurrentUserId, FirstName, Id, IsActive, LastName, MiddleName, PhoneNumber (+3 more)

### Community 98 - "TruckScheduledMaintenanceDTO"
Cohesion: 0.14
Nodes (14): GetAllTruckScheduledMaintenanceHandler, GetAllTruckScheduledMaintenanceQuery, TruckId, TruckScheduledMaintenanceDTO, Activity, CreatedDate, Date, Id (+6 more)

### Community 99 - "IRequestHandler"
Cohesion: 0.04
Nodes (45): CreateAccountPayableHandler, DeleteAccountPayableHandler, GetAllAccountPayableHandler, PayAccountPayableHandler, PayAccountPayableValidator, GetBillingStatementWorksiteByIdHandler, GetCalendarHandler, CreateClientHandler (+37 more)

### Community 101 - "CreateMonthlyOperationCommand"
Cohesion: 0.20
Nodes (9): CreateMonthlyOperationCommand, Days, EndKm, Gallons, Hours, Month, StartKm, TruckId (+1 more)

### Community 102 - "IncidentDTO"
Cohesion: 0.18
Nodes (11): GetAllIncidentHandler, GetAllIncidentQuery, TruckId, IncidentDTO, CreatedDate, Date, Id, ModifiedDate (+3 more)

### Community 103 - "UpdateAccountPayableCommand"
Cohesion: 0.14
Nodes (14): UpdateAccountPayableCommand, Amount, Category, Date, Description, ExpenseId, Id, PaidDate (+6 more)

### Community 104 - "RoleDTO"
Cohesion: 0.18
Nodes (11): CreateRoleCommand, Name, CreateRoleHandler, RoleDTO, CreatedDate, Id, IsSystem, ModifiedDate (+3 more)

### Community 105 - "InvoiceBalance"
Cohesion: 0.15
Nodes (12): InvoiceBalance, Amount, ClientId, HasPdf, Id, IssueDate, Number, PaidAmount (+4 more)

### Community 106 - "DeleteMonthlyOperationCommand"
Cohesion: 0.24
Nodes (5): DeleteMonthlyOperationCommand, Id, DeleteMonthlyOperationHandler, DeleteMonthlyOperationValidator, Application.MonthlyOperations.Delete

### Community 107 - "SearchQuery"
Cohesion: 0.11
Nodes (14): SearchQuery, Q, SearchValidator, Application.Search.Get, SearchDTO, Groups, SearchGroupDTO, Group (+6 more)

### Community 108 - "UpdateExpenseCommand"
Cohesion: 0.22
Nodes (9): UpdateExpenseCommand, Amount, Category, Date, Description, Id, Supplier, TruckId (+1 more)

### Community 109 - "CalendarDTO"
Cohesion: 0.08
Nodes (20): GetCalendarQuery, Month, GetCalendarValidator, Application.Calendar.Get, CalendarDTO, Events, Month, Upcoming (+12 more)

### Community 110 - "GetExpenseByIdHandler"
Cohesion: 0.33
Nodes (4): GetExpenseByIdHandler, GetExpenseByIdQuery, Id, GetExpenseByIdValidator

### Community 111 - "GetAllTripQuery"
Cohesion: 0.33
Nodes (6): GetAllTripQuery, BillingStatementId, ClientId, InvoiceId, TruckId, WorksiteId

### Community 112 - "MaintenanceController"
Cohesion: 0.19
Nodes (5): MaintenanceController, GetAllMaintenanceHandler, GetAllMaintenanceQuery, ExpenseId, TruckId

### Community 114 - "CreateAccountPayableCommand"
Cohesion: 0.15
Nodes (13): CreateAccountPayableCommand, Amount, Category, Date, Description, ExpenseId, PaidDate, Status (+5 more)

### Community 115 - "SessionUserDTO"
Cohesion: 0.20
Nodes (9): GetMeHandler, GetMeQuery, Id, SessionUserDTO, Email, FullName, Id, PhoneNumber (+1 more)

### Community 116 - "UpdateMonthlyOperationCommand"
Cohesion: 0.17
Nodes (10): UpdateMonthlyOperationCommand, Days, EndKm, Gallons, Hours, Id, Month, StartKm (+2 more)

### Community 117 - "UpdateTruckScheduledMaintenanceCommand"
Cohesion: 0.18
Nodes (10): UpdateTruckScheduledMaintenanceCommand, Activity, Date, Id, IntervalKm, LastKm, NextKm, Notes (+2 more)

### Community 118 - "PageDTO"
Cohesion: 0.05
Nodes (32): CreatePageCommand, Description, Name, Route, CreatePageHandler, CreatePageValidator, DeletePageCommand, Id (+24 more)

### Community 119 - "HttpGet"
Cohesion: 0.19
Nodes (4): BillingStatementWorksiteController, GetAllBillingStatementWorksiteQuery, BillingStatementId, WorksiteId

### Community 120 - "CreateExpenseCommand"
Cohesion: 0.25
Nodes (8): CreateExpenseCommand, Amount, Category, Date, Description, Supplier, TruckId, WorksiteId

### Community 121 - "Domain.Reports"
Cohesion: 0.07
Nodes (22): GetPortfolioQuery, Application.Portfolio.Get, Domain.Reports, AmountByClient, Amount, ClientId, ExpenseByCategory, Amount (+14 more)

### Community 122 - "GetCompanyByIdHandler"
Cohesion: 0.33
Nodes (4): GetCompanyByIdHandler, GetCompanyByIdQuery, Id, GetCompanyByIdValidator

### Community 124 - "TokenService.cs"
Cohesion: 0.15
Nodes (10): TokenService, MaxSession, JwtSetting, AccessTokenMinutes, Audience, Issuer, Key, MaxSessionHours (+2 more)

### Community 125 - "UpdateDocumentExpirationCommand"
Cohesion: 0.40
Nodes (5): UpdateDocumentExpirationCommand, Document, ExpirationDate, Id, TruckId

### Community 126 - "DeleteMaintenanceCommand"
Cohesion: 0.33
Nodes (4): DeleteMaintenanceCommand, Id, DeleteMaintenanceValidator, Application.Maintenances.Delete

### Community 127 - "GetResultsQuery"
Cohesion: 0.29
Nodes (5): GetResultsQuery, Month, Year, GetResultsValidator, Application.Results.Get

### Community 128 - "CreateInvoiceCommand"
Cohesion: 0.25
Nodes (7): CreateInvoiceCommand, Amount, ClientId, IssueDate, Number, PaidDate, Status

### Community 130 - "InvoicePayment"
Cohesion: 0.12
Nodes (12): InvoicePaymentConfiguration, InvoicePaymentRepository, InvoicePayment, Amount, CreatedDate, Date, Id, InvoiceId (+4 more)

### Community 131 - "DeleteCompanyCommand"
Cohesion: 0.19
Nodes (5): DeleteCompanyCommand, Id, DeleteCompanyHandler, CompanyRepository, ICompanyRepository

### Community 132 - "CreateTruckScheduledMaintenanceCommand"
Cohesion: 0.20
Nodes (9): CreateTruckScheduledMaintenanceCommand, Activity, Date, IntervalKm, LastKm, NextKm, Notes, TruckId (+1 more)

### Community 133 - "CreateIncidentCommand"
Cohesion: 0.29
Nodes (5): CreateIncidentCommand, Date, ReportedBy, Text, TruckId

### Community 134 - "CreateTruckTireCommand"
Cohesion: 0.25
Nodes (8): CreateTruckTireCommand, Brand, Condition, Notes, Position, PressurePsi, TreadDepthMm, TruckId

### Community 135 - "02_TablaUser.sql"
Cohesion: 0.60
Nodes (4): Accounts, Accounts.User, IX_User_LegacyId, UX_User_Email

### Community 136 - "03_ActualizarTablaUser.sql"
Cohesion: 0.60
Nodes (4): Accounts, Accounts.User, IX_User_LegacyId, UX_User_Email

### Community 137 - "CreateWorksiteCommand"
Cohesion: 0.25
Nodes (8): CreateWorksiteCommand, ClientId, Contact, Email, Location, Name, Phone, Status

### Community 138 - "TruckTire"
Cohesion: 0.14
Nodes (12): TruckTire, Brand, Condition, CreatedDate, Id, LegacyId, ModifiedDate, Notes (+4 more)

### Community 139 - "UpdateInvoiceCommand"
Cohesion: 0.22
Nodes (8): UpdateInvoiceCommand, Amount, ClientId, Id, IssueDate, Number, PaidDate, Status

### Community 141 - "ITruckScheduledMaintenanceRepository"
Cohesion: 0.17
Nodes (6): DeleteTruckScheduledMaintenanceCommand, Id, DeleteTruckScheduledMaintenanceHandler, DeleteTruckScheduledMaintenanceValidator, TruckScheduledMaintenanceRepository, ITruckScheduledMaintenanceRepository

### Community 142 - "IRequest"
Cohesion: 0.11
Nodes (17): DeleteBillingStatementCommand, Id, GetAllBillingStatementQuery, ClientId, InvoiceId, GetBillingStatementByIdQuery, Id, IssueInvoiceCommand (+9 more)

### Community 144 - "IInvoiceRepository.GetInvoiceByIdAsync"
Cohesion: 0.05
Nodes (39): CreateInvoicePaymentCommand, Amount, Date, InvoiceId, Note, RecordedBy, CreateInvoicePaymentHandler, CreateInvoicePaymentValidator (+31 more)

### Community 145 - "HttpGet"
Cohesion: 0.06
Nodes (9): AlertController, BillingStatementPdfController, CalendarController, ClientController, DashboardController, InvoicePdfController, PortfolioController, ResultController (+1 more)

### Community 147 - "UpdateIncidentCommand"
Cohesion: 0.33
Nodes (6): UpdateIncidentCommand, Date, Id, ReportedBy, Text, TruckId

### Community 148 - "TripRepository"
Cohesion: 0.15
Nodes (3): DeleteTripCommand, Id, TripRepository

### Community 149 - "GetMonthlyOperationByIdHandler"
Cohesion: 0.33
Nodes (4): GetMonthlyOperationByIdHandler, GetMonthlyOperationByIdQuery, Id, GetMonthlyOperationByIdValidator

### Community 150 - "GetTruckByIdHandler"
Cohesion: 0.50
Nodes (3): GetTruckByIdHandler, GetTruckByIdQuery, Id

### Community 151 - "GetPermissionsHandler"
Cohesion: 0.15
Nodes (9): GetPermissionsHandler, GetPermissionsQuery, UserId, Application.Users.GetPermissions, PermissionsDTO, Pages, UserAccess, IsAdmin (+1 more)

### Community 152 - "DocumentAlertDTO"
Cohesion: 0.25
Nodes (7): DocumentAlertDTO, DaysToExpire, Document, DocumentExpirationId, ExpirationDate, LicensePlate, TruckId

### Community 153 - "GetPortfolioHandler.Handle"
Cohesion: 0.22
Nodes (5): GetPortfolioHandler, UnbilledTrips, Amount, Count, WithoutStatementCount

### Community 154 - "PayableAlertDTO"
Cohesion: 0.25
Nodes (7): PayableAlertDTO, AccountPayableId, Amount, DaysToDue, DueDate, Supplier, SupplierInvoice

### Community 157 - "Domain.Maintenances"
Cohesion: 0.18
Nodes (4): Application.Maintenances.GetById, Domain.Maintenances, Application.Maintenances.GetAll, Application.Maintenances.Update

### Community 163 - "RecomposeBillingStatementCommand"
Cohesion: 0.15
Nodes (12): ComposeBillingStatementCommand, ClientId, Date, FromDate, ToDate, Trips, RecomposeBillingStatementCommand, Date (+4 more)

### Community 164 - "UserRoleDTO"
Cohesion: 0.33
Nodes (5): UserRoleDTO, IsSystem, RoleId, RoleName, UserId

### Community 166 - "UpdateMaintenanceCommand"
Cohesion: 0.15
Nodes (13): UpdateMaintenanceCommand, Amount, Date, Description, ExpenseId, Id, Km, Parts (+5 more)

### Community 167 - "Domain.Users"
Cohesion: 0.11
Nodes (10): GetUserByIdQuery, Id, GetUserByIdValidator, Application.Users.Update, Application.Users.GetById, Application.Users.GetMe, Application.Users.GetAll, Application.Users.Create (+2 more)

### Community 168 - "DocumentExpirationController"
Cohesion: 0.21
Nodes (3): DocumentExpirationController, GetAllDocumentExpirationQuery, TruckId

### Community 169 - "InvoicePaymentController"
Cohesion: 0.21
Nodes (3): InvoicePaymentController, GetAllInvoicePaymentQuery, InvoiceId

### Community 170 - "GetDashboardQuery"
Cohesion: 0.33
Nodes (4): GetDashboardQuery, Month, GetDashboardValidator, Application.Dashboard.Get

### Community 171 - "GetTripByIdHandler"
Cohesion: 0.33
Nodes (4): GetTripByIdHandler, GetTripByIdQuery, Id, GetTripByIdValidator

### Community 172 - "DeleteExpenseCommand"
Cohesion: 0.33
Nodes (4): DeleteExpenseCommand, Id, DeleteExpenseValidator, Application.Expenses.Delete

### Community 173 - "IRoleRepository.GetRoleByIdAsync"
Cohesion: 0.20
Nodes (4): DeleteRoleValidator, GetRoleByIdQuery, Id, GetRoleByIdValidator

### Community 174 - "DeleteDocumentExpirationCommand"
Cohesion: 0.33
Nodes (4): DeleteDocumentExpirationCommand, Id, DeleteDocumentExpirationValidator, Application.DocumentExpirations.Delete

### Community 175 - "TruckSummaryDTO"
Cohesion: 0.29
Nodes (6): TruckSummaryDTO, Expense, Income, LicensePlate, Profit, TruckId

### Community 176 - "IRoleRepository.ExistsByNameAsync"
Cohesion: 0.22
Nodes (5): CreateRoleValidator, UpdateRoleCommand, Id, Name, UpdateRoleValidator

### Community 177 - "GetInvoicePdfHandler"
Cohesion: 0.24
Nodes (7): GetInvoicePdfHandler, GetInvoicePdfQuery, Id, GetInvoicePdfValidator, InvoicePdfDTO, Content, FileName

### Community 181 - "DeleteAccountPayableValidator"
Cohesion: 0.33
Nodes (4): DeleteAccountPayableCommand, Id, DeleteAccountPayableValidator, Application.AccountsPayable.Delete

### Community 182 - "UpdatePageCommand"
Cohesion: 0.25
Nodes (6): UpdatePageCommand, Description, Id, Name, UpdatePageValidator, Application.Pages.Update

### Community 184 - "GetAccountPayableByIdHandler"
Cohesion: 0.33
Nodes (4): GetAccountPayableByIdHandler, GetAccountPayableByIdQuery, Id, GetAccountPayableByIdValidator

### Community 185 - "RemoveInvoicePdfHandler"
Cohesion: 0.24
Nodes (5): RemoveInvoicePdfCommand, Id, RemoveInvoicePdfHandler, RemoveInvoicePdfValidator, Application.Invoices.RemovePdf

### Community 188 - "InvoiceAlertDTO"
Cohesion: 0.22
Nodes (8): InvoiceAlertDTO, Balance, ClientId, ClientName, DaysOverdue, DueDate, InvoiceId, Number

### Community 189 - "ExportBillingStatementQuery"
Cohesion: 0.25
Nodes (6): ExportBillingStatementQuery, Id, ExportBillingStatementValidator, BillingStatementExcelDTO, Content, FileName

### Community 190 - "UpdateBillingStatementCommand"
Cohesion: 0.25
Nodes (8): UpdateBillingStatementCommand, ClientId, Date, FromDate, Id, InvoiceId, Number, ToDate

### Community 194 - "AttachBillingStatementPdfCommand"
Cohesion: 0.29
Nodes (6): AttachBillingStatementPdfCommand, Content, FileName, Id, Length, AttachBillingStatementPdfValidator

### Community 195 - "CreateBillingStatementCommand"
Cohesion: 0.29
Nodes (7): CreateBillingStatementCommand, ClientId, Date, FromDate, InvoiceId, Number, ToDate

### Community 196 - "GetClientByIdHandler"
Cohesion: 0.33
Nodes (4): GetClientByIdHandler, GetClientByIdQuery, Id, GetClientByIdValidator

### Community 197 - "UpdateClientCommand"
Cohesion: 0.29
Nodes (6): UpdateClientCommand, Email, Id, Name, Phone, TaxId

### Community 199 - "DeleteIncidentCommand"
Cohesion: 0.33
Nodes (4): DeleteIncidentCommand, Id, DeleteIncidentValidator, Application.Incidents.Delete

### Community 203 - "GetMaintenanceByIdHandler"
Cohesion: 0.33
Nodes (4): GetMaintenanceByIdHandler, GetMaintenanceByIdQuery, Id, GetMaintenanceByIdValidator

### Community 205 - "DeleteTruckTireCommand"
Cohesion: 0.33
Nodes (4): DeleteTruckTireCommand, Id, DeleteTruckTireValidator, Application.TruckTires.Delete

### Community 206 - "GetTruckTireByIdHandler"
Cohesion: 0.33
Nodes (4): GetTruckTireByIdHandler, GetTruckTireByIdQuery, Id, GetTruckTireByIdValidator

### Community 207 - "LogoutAllCommand"
Cohesion: 0.33
Nodes (4): LogoutAllCommand, CurrentUserId, LogoutAllHandler, Application.Users.LogoutAll

### Community 214 - "CreateClientCommand"
Cohesion: 0.40
Nodes (5): CreateClientCommand, Email, Name, Phone, TaxId

### Community 216 - "GetTruckScheduledMaintenanceByIdQuery"
Cohesion: 0.40
Nodes (3): GetTruckScheduledMaintenanceByIdQuery, Id, GetTruckScheduledMaintenanceByIdValidator

### Community 219 - "GetAllAccountPayableQuery"
Cohesion: 0.50
Nodes (4): GetAllAccountPayableQuery, ExpenseId, TruckId, WorksiteId

### Community 220 - "CreateDocumentExpirationCommand"
Cohesion: 0.50
Nodes (4): CreateDocumentExpirationCommand, Document, ExpirationDate, TruckId

## Knowledge Gaps
- **1203 isolated node(s):** `RootPath`, `net10.0`, `ClosedXML (0.105.1)`, `FluentValidation (12.1.1)`, `MediatR (14.2.0)` (+1198 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1669 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **47 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationDbContext` connect `ApplicationDbContext` to `TruckRepository`, `InvoicePayment`, `DeleteCompanyCommand`, `WorksitePrice`, `BillingStatementWorksite`, `UserRole`, `ITruckScheduledMaintenanceRepository`, `IMonthlyOperationRepository`, `TripRepository`, `User`, `IMaintenanceRepository`, `PanelImporter.RunAsync`, `Program.cs`, `AccountPayableRepository`, `DocumentExpirationRepository`, `TruckTireRepository`, `WorksiteRepository`, `BillingStatementRepository`, `IncidentRepository`, `ExpenseRepository`, `InvoiceRepository`, `ClientRepository`, `Role`, `UserRoleRepository`, `RolePermission`, `PageDTO`?**
  _High betweenness centrality (0.040) - this node is a cross-community bridge._
- **What connects `RootPath`, `net10.0`, `ClosedXML (0.105.1)` to the rest of the system?**
  _1203 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `AttachInvoicePdfCommand` be split into smaller, more focused modules?**
  _Cohesion score 0.06882591093117409 - nodes in this community are weakly interconnected._
- **Why does `TruckDTO` connect `TruckDTO` to `TruckRepository`, `IRequestHandler`, `GetResultsHandler.Handle`, `GetTruckByIdHandler`, `UpdateTruckCommand`, `TokenService.cs`, `CreateTruckCommand`?**
  _High betweenness centrality (0.030) - this node is a cross-community bridge._
- **Should `fluentvalidation` be split into smaller, more focused modules?**
  _Cohesion score 0.047082494969818915 - nodes in this community are weakly interconnected._
- **Why does `User` connect `User` to `EntityTypeBuilder`, `LoginHandler.Handle`, `ApplicationDbContext`, `UserRole`, `UserDTO`, `Task`, `CancellationToken`, `TokenService.cs`?**
  _High betweenness centrality (0.030) - this node is a cross-community bridge._
- **Should `Domain.Roles` be split into smaller, more focused modules?**
  _Cohesion score 0.11264367816091954 - nodes in this community are weakly interconnected._