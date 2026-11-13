# Graph Report - ApiPanelRodriguezZapata  (2026-11-12)

## Corpus Check
- 540 files · ~61,506 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1 file(s) not represented in the graph (top: .user 1)

## Summary
- 3638 nodes · 8668 edges · 195 communities (160 shown, 35 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 659 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- EntityTypeBuilder
- BillingStatementWorksiteDTO
- Domain.Clients
- DocumentExpiration
- Domain.Users
- DateOnly
- WorksitePriceDTO
- domain_billingstatements
- domain_trucks
- UserBootstrap.RunAsync
- UserRole
- ResultsDTO
- Análisis: del panel en Python a Angular + .NET
- ApiPanelRodriguezZapata.Controllers
- TruckTireController
- GetAlertsHandler.Handle
- Truck
- InvoiceDTO
- TruckTireDTO
- GetAlertsHandler
- BillingStatement
- AbstractValidator
- IncidentController
- DashboardDTO
- UpdateTruckCommand
- TruckDTO
- Task
- IClientRepository
- InvoicePaymentDTO
- User
- ExpenseDTO
- CreateTruckCommand
- ApiPanelRodriguezZapata.csproj
- domain_invoices
- mediatr
- IRequest
- ComposeBillingStatementCommand
- Program.cs
- Client
- ApplicationDbContext
- PortfolioInvoiceDTO
- BillingStatementController
- TripDTO
- UserDTO
- Trip
- fluentvalidation
- DateTime
- ITripRepository
- SearchHandler
- Expense
- Domain.Companies
- AccountPayable
- DocumentExpirationController
- GetDocumentExpirationByIdHandler
- MonthlyOperation
- GetIncidentByIdHandler
- WorksitePrice
- TruckScheduledMaintenance
- ITruckScheduledMaintenanceRepository
- 01_CrearBaseDeDatos.sql
- DocumentExpirationDTO
- Invoice
- Domain.MonthlyOperations
- Maintenance
- ITruckTireRepository
- ExpenseController
- http
- UpdateTripCommand
- ResultTruckDTO
- IIncidentRepository
- BillingStatementWorksite
- LoginHandler.Handle
- IIncidentRepository
- CreateTripCommand
- WorksiteDTO
- CreateDocumentExpirationCommand
- Worksite
- AccountPayableDTO
- CompanyDTO
- MaintenanceDTO
- IWorksitePriceRepository
- GetAllAccountPayableQuery
- CreateMaintenanceCommand
- CreateUserCommand
- Company
- UpdateMaintenanceCommand
- Incident
- ResultCategoryDTO
- InvoicePayment
- Role
- microsoft_entityframeworkcore
- UpdateTruckTireCommand
- InvoiceAlertDTO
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
- SearchGroupDTO
- UpdateExpenseCommand
- CalendarDTO
- IDocumentExpirationRepository
- GetAllTripQuery
- CreateMaintenanceHandler.Handle
- TruckScheduledMaintenanceController
- CreateAccountPayableCommand
- SessionUserDTO
- UpdateMonthlyOperationCommand
- UpdateTruckScheduledMaintenanceCommand
- Page
- HttpGet
- CreateExpenseCommand
- Domain.Reports
- GetCompanyByIdHandler
- DeleteBillingStatementWorksiteCommand
- TokenService.cs
- UpdateDocumentExpirationCommand
- DeleteMaintenanceCommand
- GetResultsQuery
- PanelImporter.RunAsync
- GetTruckScheduledMaintenanceByIdHandler
- TruckTire
- DeleteCompanyCommand
- CreateTruckScheduledMaintenanceCommand
- CreateIncidentCommand
- CreateTruckTireCommand
- 02_TablaUser.sql
- 03_ActualizarTablaUser.sql
- UserRepository
- GetWorksitePriceByIdHandler
- ClientRepository
- TripController
- ClientDTO
- IssueInvoiceCommand
- ActionResult
- IInvoiceRepository.GetInvoiceByIdAsync
- ControllerBase
- IMonthlyOperationRepository
- UpdateIncidentCommand
- GetInvoiceByIdValidator
- GetMonthlyOperationByIdHandler
- GetTruckByIdHandler
- GetPermissionsHandler
- IMaintenanceRepository
- UnbilledTrips
- UpdateClientCommand
- AssemblyReference.cs
- UpdateWorksitePriceCommand
- Domain.Pages
- MaintenanceAlertDTO
- ClientController
- IUserRoleRepository.GetAllUserRolesAsync
- GetAllTruckHandler
- GetUserByIdQuery
- PageDTO
- TruckController
- GetAllClientHandler
- UpdateBillingStatementCommand
- DeleteExpenseCommand
- CreatePageCommand
- DeleteDocumentExpirationCommand
- AmountByTruck
- CreateClientCommand
- CompanyController
- WorksiteController
- WorksitePriceController
- ChangePasswordCommand
- Domain.Maintenances
- UpdatePageCommand
- IPageRepository
- GetAccountPayableByIdQuery
- GetPageByIdHandler
- DeleteWorksitePriceCommand
- LoginCommand
- PageAccessAttribute
- SetRolePagesCommand
- CreateWorksitePriceCommand
- GetMaintenanceByIdHandler

## God Nodes (most connected - your core abstractions)
1. `ApplicationDbContext` - 76 edges
2. `Truck` - 46 edges
3. `TruckDTO` - 45 edges
4. `User` - 44 edges
5. `Domain.Reports` - 41 edges
6. `UpdateTruckCommand` - 37 edges
7. `CreateTruckCommand` - 34 edges
8. `UserDTO` - 33 edges
9. `TripDTO` - 32 edges
10. `Trip` - 32 edges

## Surprising Connections (you probably didn't know these)
- `Reparto por capas (front solo muestra, back calcula)` --semantically_similar_to--> `Capas Domain, DAL, Application, API`  [INFERRED] [semantically similar]
  docs/ANALISIS_FUNCIONALIDADES.md → .ai-style-rules.md
- `Reglas de trabajo (verificar con base temporal, sin comentarios)` --semantically_similar_to--> `Cero comentarios en el código`  [INFERRED] [semantically similar]
  docs/PENDIENTES.md → .ai-style-rules.md
- `AccountPayableConfiguration` --references--> `AccountPayable`  [EXTRACTED]
  DAL/Configuration/AccountPayableConfiguration.cs → Domain/AccountsPayable/AccountPayable.cs
- `BillingStatementConfiguration` --references--> `BillingStatement`  [EXTRACTED]
  DAL/Configuration/BillingStatementConfiguration.cs → Domain/BillingStatements/BillingStatement.cs
- `MaintenanceConfiguration` --references--> `Maintenance`  [EXTRACTED]
  DAL/Configuration/MaintenanceConfiguration.cs → Domain/Maintenances/Maintenance.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Reglas de patrón cinemaback** — ai_style_rules_layers, ai_style_rules_no_foreign_keys, ai_style_rules_dto_in_handler, ai_style_rules_validator_rules, ai_style_rules_no_comments [EXTRACTED 1.00]
- **Bloques de la hoja de ruta** — docs_pendientes_block_a, docs_pendientes_block_b, docs_pendientes_block_c, docs_pendientes_block_d, docs_pendientes_block_e, docs_pendientes_block_f, docs_pendientes_block_g [EXTRACTED 1.00]

## Communities (195 total, 35 thin omitted)

### Community 0 - "EntityTypeBuilder"
Cohesion: 0.17
Nodes (7): AccountPayableConfiguration, BillingStatementConfiguration, MaintenanceConfiguration, TruckConfiguration, TruckScheduledMaintenanceConfiguration, UserConfiguration, WorksitePriceConfiguration

### Community 1 - "BillingStatementWorksiteDTO"
Cohesion: 0.07
Nodes (23): DeleteBillingStatementHandler, CreateBillingStatementWorksiteCommand, BillingStatementId, WorksiteId, CreateBillingStatementWorksiteHandler, DeleteBillingStatementWorksiteHandler, GetAllBillingStatementWorksiteHandler, GetBillingStatementWorksiteByIdHandler (+15 more)

### Community 2 - "Domain.Clients"
Cohesion: 0.05
Nodes (14): GetBillingStatementByIdValidator, Application.BillingStatements.GetById, Application.Trips.GetAll, Application.Clients.Update, Application.BillingStatements.Create, Application.Clients.GetById, Application.Trips.Update, Domain.BillingStatements (+6 more)

### Community 3 - "DocumentExpiration"
Cohesion: 0.18
Nodes (9): DocumentExpirationConfiguration, DocumentExpiration, CreatedDate, Document, ExpirationDate, Id, LegacyId, ModifiedDate (+1 more)

### Community 4 - "Domain.Users"
Cohesion: 0.04
Nodes (21): Application.Roles.GetAll, Application.Roles.GetById, Application.Users.Update, Application.Users.GetById, Application.Users.GetMe, Application.Roles.Update, Application.Users.GetPermissions, ApiPanelRodriguezZapata.Services (+13 more)

### Community 5 - "DateOnly"
Cohesion: 0.13
Nodes (12): GetDashboardHandler, GetDashboardQuery, Month, GetDashboardValidator, GetResultsHandler, Application.Dashboard.Get, AmountByMonth, Amount (+4 more)

### Community 6 - "WorksitePriceDTO"
Cohesion: 0.19
Nodes (10): GetAllWorksitePriceHandler, GetAllWorksitePriceQuery, WorksiteId, WorksitePriceDTO, CreatedDate, Id, Material, ModifiedDate (+2 more)

### Community 7 - "domain_billingstatements"
Cohesion: 0.13
Nodes (7): Application.BillingStatements.Compose, Application.BillingStatementWorksites.Update, Domain.BillingStatementWorksites, Application.BillingStatementWorksites.Create, Application.BillingStatementWorksites.GetById, Application.BillingStatementWorksites.GetAll, Application.BillingStatements.Delete

### Community 8 - "domain_trucks"
Cohesion: 0.09
Nodes (12): Application.TruckTires.Update, Application.TruckScheduledMaintenances.GetAll, Domain.TruckTires, Domain.TruckScheduledMaintenances, Application.TruckTires.Delete, Application.TruckTires.GetById, Application.TruckScheduledMaintenances.Delete, Application.TruckTires.Create (+4 more)

### Community 9 - "UserBootstrap.RunAsync"
Cohesion: 0.17
Nodes (7): UserBootstrap, ResetPasswordCommand, CurrentUserId, Id, NewPassword, ResetPasswordHandler, ResetPasswordValidator

### Community 10 - "UserRole"
Cohesion: 0.22
Nodes (7): UserRoleConfiguration, UserRole, CreatedDate, Id, ModifiedDate, RoleId, UserId

### Community 11 - "ResultsDTO"
Cohesion: 0.10
Nodes (19): ResultMonthDTO, Collected, Expense, Income, Month, PreviousProfit, Profit, TripCount (+11 more)

### Community 12 - "Análisis: del panel en Python a Angular + .NET"
Cohesion: 0.07
Nodes (36): Reglas de estilo del back (heredadas de cinemaback), Authorize en todo controller, AllowAnonymous solo login y register, cinemaback (proyecto de referencia), Base creada con scripts SQL manuales sin migraciones, Convención de nombres de repositorios, Análisis: del panel en Python a Angular + .NET, Cuentas y seguridad (A1-A12), Contexto del negocio Rodríguez Zapata (+28 more)

### Community 15 - "GetAlertsHandler.Handle"
Cohesion: 0.08
Nodes (22): GetAlertsQuery, Application.Alerts.Get, AlertsDTO, Documents, Invoices, Maintenance, Payables, Total (+14 more)

### Community 16 - "Truck"
Cohesion: 0.05
Nodes (35): TruckRepository, Truck, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color (+27 more)

### Community 17 - "InvoiceDTO"
Cohesion: 0.06
Nodes (32): CreateInvoiceCommand, Amount, ClientId, IssueDate, Number, PaidDate, Status, GetAllInvoiceHandler (+24 more)

### Community 18 - "TruckTireDTO"
Cohesion: 0.14
Nodes (14): GetAllTruckTireHandler, GetAllTruckTireQuery, TruckId, TruckTireDTO, Brand, Condition, CreatedDate, Id (+6 more)

### Community 19 - "GetAlertsHandler"
Cohesion: 0.12
Nodes (6): GetAlertsHandler, IssueInvoiceHandler, DeleteTripValidator, DeleteTruckValidator, DeleteWorksiteHandler, DeleteWorksiteValidator

### Community 20 - "BillingStatement"
Cohesion: 0.04
Nodes (34): ComposeBillingStatementHandler, CreateBillingStatementHandler, CreateBillingStatementValidator, GetAllBillingStatementHandler, GetAllBillingStatementQuery, ClientId, InvoiceId, GetBillingStatementByIdHandler (+26 more)

### Community 21 - "AbstractValidator"
Cohesion: 0.06
Nodes (28): CreateAccountPayableValidator, UpdateAccountPayableValidator, ComposeBillingStatementValidator, DeleteBillingStatementValidator, CreateBillingStatementWorksiteValidator, UpdateBillingStatementWorksiteValidator, DeleteClientValidator, UpdateDocumentExpirationValidator (+20 more)

### Community 23 - "DashboardDTO"
Cohesion: 0.07
Nodes (28): ClientTotalDTO, ClientId, Name, Total, DashboardDTO, Expense, Income, LastMonths (+20 more)

### Community 24 - "UpdateTruckCommand"
Cohesion: 0.06
Nodes (31): UpdateTruckCommand, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CurrentKm (+23 more)

### Community 25 - "TruckDTO"
Cohesion: 0.06
Nodes (33): TruckDTO, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CreatedDate (+25 more)

### Community 27 - "IClientRepository"
Cohesion: 0.08
Nodes (17): UpdateBillingStatementValidator, CreateClientHandler, CreateClientValidator, DeleteClientCommand, Id, DeleteClientHandler, GetClientByIdHandler, GetClientByIdQuery (+9 more)

### Community 28 - "InvoicePaymentDTO"
Cohesion: 0.08
Nodes (25): CreateInvoicePaymentCommand, Amount, Date, InvoiceId, Note, RecordedBy, GetAllInvoicePaymentHandler, GetAllInvoicePaymentQuery (+17 more)

### Community 29 - "User"
Cohesion: 0.08
Nodes (22): CreateUserHandler, User, CreatedDate, Email, EmailConfirmed, FailedLoginAttempts, FirstName, FullName (+14 more)

### Community 30 - "ExpenseDTO"
Cohesion: 0.10
Nodes (18): GetAllExpenseQuery, TruckId, WorksiteId, GetExpenseByIdHandler, GetExpenseByIdQuery, Id, GetExpenseByIdValidator, ExpenseDTO (+10 more)

### Community 31 - "CreateTruckCommand"
Cohesion: 0.07
Nodes (30): CreateTruckCommand, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CurrentKm (+22 more)

### Community 32 - "ApiPanelRodriguezZapata.csproj"
Cohesion: 0.08
Nodes (23): net10.0, Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.SqlServer (10.0.12), net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.SqlServer (10.0.12) (+15 more)

### Community 33 - "domain_invoices"
Cohesion: 0.12
Nodes (8): Application.InvoicePayments.Delete, Application.InvoicePayments.Update, Application.InvoicePayments.GetAll, Application.Invoices.MarkPaid, Application.Invoices.Delete, Application.InvoicePayments.Create, Domain.InvoicePayments, Application.InvoicePayments.GetById

### Community 34 - "mediatr"
Cohesion: 0.08
Nodes (13): GetWorksiteByIdValidator, Domain.Incidents, Application.Incidents.Update, Application.WorksitePrices.GetAll, Application.Incidents.GetById, Application.Incidents.GetAll, Application.Worksites.GetById, Application.WorksitePrices.Create (+5 more)

### Community 35 - "IRequest"
Cohesion: 0.09
Nodes (20): CreateBillingStatementCommand, ClientId, Date, FromDate, InvoiceId, Number, ToDate, DeleteBillingStatementCommand (+12 more)

### Community 36 - "ComposeBillingStatementCommand"
Cohesion: 0.12
Nodes (17): ComposeBillingStatementCommand, ClientId, Date, FromDate, ToDate, Trips, ComposeBillingStatementTrip, Date (+9 more)

### Community 37 - "Program.cs"
Cohesion: 0.07
Nodes (6): DAL, Application.Trips.Delete, Application.Clients.Delete, Application.Maintenances.Create, Application.Invoices.Issue, Application.Worksites.Delete

### Community 38 - "Client"
Cohesion: 0.16
Nodes (10): ClientConfiguration, Client, CreatedDate, Email, Id, LegacyId, ModifiedDate, Name (+2 more)

### Community 39 - "ApplicationDbContext"
Cohesion: 0.04
Nodes (24): ApplicationDbContext, AccountPayable, BillingStatement, BillingStatementWorksite, Client, Company, DocumentExpiration, Expense (+16 more)

### Community 40 - "PortfolioInvoiceDTO"
Cohesion: 0.07
Nodes (26): GetPortfolioHandler, GetPortfolioQuery, Application.Portfolio.Get, PortfolioDTO, CollectedThisMonth, Invoices, Overdue, PendingInvoiceCount (+18 more)

### Community 42 - "TripDTO"
Cohesion: 0.08
Nodes (23): GetTripByIdHandler, GetTripByIdQuery, Id, GetTripByIdValidator, Application.Trips.GetById, TripDTO, BillingStatementId, ClientId (+15 more)

### Community 43 - "UserDTO"
Cohesion: 0.09
Nodes (18): GetAllUserHandler, GetAllUserQuery, GetUserByIdHandler, UserDTO, CreatedDate, Email, FirstName, FullName (+10 more)

### Community 44 - "Trip"
Cohesion: 0.10
Nodes (20): TripConfiguration, Trip, BillingStatementId, ClientId, CreatedDate, Date, DispatchNote, Id (+12 more)

### Community 45 - "fluentvalidation"
Cohesion: 0.03
Nodes (25): Domain.Trucks, Application.Invoices.GetById, Application.AccountsPayable.Pay, Application.Trucks.GetById, Application.Expenses.GetAll, Application.Expenses.Update, Application.DocumentExpirations.Create, Application.Trucks.GetAll (+17 more)

### Community 46 - "DateTime"
Cohesion: 0.14
Nodes (11): LoginResultDTO, Error, ExpiresAt, IsLocked, SessionEndsAt, Token, User, RefreshTokenCommand (+3 more)

### Community 47 - "ITripRepository"
Cohesion: 0.07
Nodes (8): CreateTripHandler, DeleteTripCommand, Id, DeleteTripHandler, GetAllTripHandler, UpdateTripHandler, TripRepository, ITripRepository

### Community 48 - "SearchHandler"
Cohesion: 0.22
Nodes (7): SearchHandler, SearchQuery, Q, SearchValidator, Application.Search.Get, SearchDTO, Groups

### Community 49 - "Expense"
Cohesion: 0.10
Nodes (14): ExpenseConfiguration, ExpenseRepository, Expense, Amount, Category, CreatedDate, Date, Description (+6 more)

### Community 50 - "Domain.Companies"
Cohesion: 0.20
Nodes (4): CreateCompanyValidator, Application.Companies.GetAll, Application.Companies.Create, Domain.Companies

### Community 51 - "AccountPayable"
Cohesion: 0.06
Nodes (23): DeleteAccountPayableCommand, Id, DeleteAccountPayableHandler, DeleteAccountPayableValidator, Application.AccountsPayable.Delete, AccountPayableRepository, AccountPayable, Amount (+15 more)

### Community 53 - "GetDocumentExpirationByIdHandler"
Cohesion: 0.22
Nodes (5): GetDocumentExpirationByIdHandler, GetDocumentExpirationByIdQuery, Id, GetDocumentExpirationByIdValidator, Application.DocumentExpirations.GetById

### Community 54 - "MonthlyOperation"
Cohesion: 0.14
Nodes (13): MonthlyOperationConfiguration, MonthlyOperation, CreatedDate, Days, EndKm, Gallons, Hours, Id (+5 more)

### Community 55 - "GetIncidentByIdHandler"
Cohesion: 0.29
Nodes (4): GetIncidentByIdHandler, GetIncidentByIdQuery, Id, GetIncidentByIdValidator

### Community 56 - "WorksitePrice"
Cohesion: 0.18
Nodes (8): WorksitePrice, CreatedDate, Id, LegacyId, Material, ModifiedDate, PricePerM3, WorksiteId

### Community 57 - "TruckScheduledMaintenance"
Cohesion: 0.12
Nodes (13): CreateTruckHandler, TruckScheduledMaintenance, Activity, CreatedDate, Date, Id, IntervalKm, LastKm (+5 more)

### Community 58 - "ITruckScheduledMaintenanceRepository"
Cohesion: 0.15
Nodes (6): DeleteTruckScheduledMaintenanceCommand, Id, DeleteTruckScheduledMaintenanceHandler, DeleteTruckScheduledMaintenanceValidator, TruckScheduledMaintenanceRepository, ITruckScheduledMaintenanceRepository

### Community 59 - "01_CrearBaseDeDatos.sql"
Cohesion: 0.10
Nodes (19): Accounts.User, Catalog.Client, Catalog.Company, Catalog.Worksite, Catalog.WorksitePrice, Finance.AccountPayable, Finance.Expense, Finance.Invoice (+11 more)

### Community 60 - "DocumentExpirationDTO"
Cohesion: 0.16
Nodes (11): GetAllDocumentExpirationHandler, GetAllDocumentExpirationQuery, TruckId, Application.DocumentExpirations.GetAll, DocumentExpirationDTO, CreatedDate, Document, ExpirationDate (+3 more)

### Community 61 - "Invoice"
Cohesion: 0.11
Nodes (13): InvoiceConfiguration, InvoiceRepository, Invoice, Amount, ClientId, CreatedDate, Id, IssueDate (+5 more)

### Community 62 - "Domain.MonthlyOperations"
Cohesion: 0.24
Nodes (4): UpdateMonthlyOperationValidator, Application.MonthlyOperations.Update, Application.MonthlyOperations.GetAll, Domain.MonthlyOperations

### Community 63 - "Maintenance"
Cohesion: 0.12
Nodes (16): Maintenance, Amount, CreatedDate, Date, Description, ExpenseId, Id, Km (+8 more)

### Community 64 - "ITruckTireRepository"
Cohesion: 0.10
Nodes (11): DeleteTruckHandler, DeleteTruckTireCommand, Id, DeleteTruckTireHandler, DeleteTruckTireValidator, GetTruckTireByIdHandler, GetTruckTireByIdQuery, Id (+3 more)

### Community 66 - "http"
Cohesion: 0.12
Nodes (17): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, launchUrl, applicationUrl (+9 more)

### Community 67 - "UpdateTripCommand"
Cohesion: 0.13
Nodes (15): UpdateTripCommand, BillingStatementId, ClientId, Date, DispatchNote, Id, InvoiceId, IsManualPrice (+7 more)

### Community 68 - "ResultTruckDTO"
Cohesion: 0.18
Nodes (10): ResultTruckDTO, Expense, Income, IsActive, Km, LicensePlate, Profit, TripCount (+2 more)

### Community 69 - "IIncidentRepository"
Cohesion: 0.24
Nodes (5): DeleteIncidentCommand, Id, DeleteIncidentHandler, DeleteIncidentValidator, Application.Incidents.Delete

### Community 70 - "BillingStatementWorksite"
Cohesion: 0.14
Nodes (9): BillingStatementWorksiteConfiguration, BillingStatementWorksiteRepository, BillingStatementWorksite, BillingStatementId, CreatedDate, Id, LegacyId, ModifiedDate (+1 more)

### Community 71 - "LoginHandler.Handle"
Cohesion: 0.19
Nodes (4): AccountLock, ChangePasswordHandler, LoginHandler, Application.Users

### Community 73 - "CreateTripCommand"
Cohesion: 0.14
Nodes (14): CreateTripCommand, BillingStatementId, ClientId, Date, DispatchNote, InvoiceId, IsManualPrice, Material (+6 more)

### Community 74 - "WorksiteDTO"
Cohesion: 0.06
Nodes (31): CreateWorksiteCommand, ClientId, Contact, Email, Location, Name, Phone, Status (+23 more)

### Community 75 - "CreateDocumentExpirationCommand"
Cohesion: 0.25
Nodes (6): CreateDocumentExpirationCommand, Document, ExpirationDate, TruckId, CreateDocumentExpirationHandler, CreateDocumentExpirationValidator

### Community 76 - "Worksite"
Cohesion: 0.10
Nodes (14): WorksiteConfiguration, WorksiteRepository, Worksite, ClientId, Contact, CreatedDate, Email, Id (+6 more)

### Community 77 - "AccountPayableDTO"
Cohesion: 0.12
Nodes (16): AccountPayableDTO, Amount, Category, CreatedDate, Date, Description, ExpenseId, Id (+8 more)

### Community 78 - "CompanyDTO"
Cohesion: 0.16
Nodes (13): GetAllCompanyHandler, GetAllCompanyQuery, CompanyDTO, Address, City, CreatedDate, Email, Id (+5 more)

### Community 79 - "MaintenanceDTO"
Cohesion: 0.13
Nodes (15): MaintenanceDTO, Amount, CreatedDate, Date, Description, ExpenseId, Id, Km (+7 more)

### Community 80 - "IWorksitePriceRepository"
Cohesion: 0.18
Nodes (5): DeleteWorksitePriceCommand, Id, DeleteWorksitePriceHandler, WorksitePriceRepository, IWorksitePriceRepository

### Community 81 - "GetAllAccountPayableQuery"
Cohesion: 0.50
Nodes (4): GetAllAccountPayableQuery, ExpenseId, TruckId, WorksiteId

### Community 82 - "CreateMaintenanceCommand"
Cohesion: 0.15
Nodes (13): CreateMaintenanceCommand, Amount, Date, Description, ExpenseId, Km, Parts, RegisterExpense (+5 more)

### Community 83 - "CreateUserCommand"
Cohesion: 0.22
Nodes (9): CreateUserCommand, Email, FirstName, LastName, MiddleName, Password, PhoneNumber, RoleIds (+1 more)

### Community 84 - "Company"
Cohesion: 0.13
Nodes (13): CompanyConfiguration, Company, Address, City, CreatedDate, Email, Id, LegacyId (+5 more)

### Community 85 - "UpdateMaintenanceCommand"
Cohesion: 0.15
Nodes (13): UpdateMaintenanceCommand, Amount, Date, Description, ExpenseId, Id, Km, Parts (+5 more)

### Community 86 - "Incident"
Cohesion: 0.16
Nodes (10): IncidentConfiguration, Incident, CreatedDate, Date, Id, LegacyId, ModifiedDate, ReportedBy (+2 more)

### Community 87 - "ResultCategoryDTO"
Cohesion: 0.22
Nodes (7): CategoryAmountDTO, Amount, TruckId, ResultCategoryDTO, Amounts, Category, Total

### Community 88 - "InvoicePayment"
Cohesion: 0.12
Nodes (12): InvoicePaymentConfiguration, InvoicePaymentRepository, InvoicePayment, Amount, CreatedDate, Date, Id, InvoiceId (+4 more)

### Community 89 - "Role"
Cohesion: 0.16
Nodes (8): RoleConfiguration, RoleRepository, Role, CreatedDate, Id, IsSystem, ModifiedDate, Name

### Community 91 - "UpdateTruckTireCommand"
Cohesion: 0.22
Nodes (9): UpdateTruckTireCommand, Brand, Condition, Id, Notes, Position, PressurePsi, TreadDepthMm (+1 more)

### Community 92 - "InvoiceAlertDTO"
Cohesion: 0.22
Nodes (8): InvoiceAlertDTO, Balance, ClientId, ClientName, DaysOverdue, DueDate, InvoiceId, Number

### Community 93 - "CreateCompanyCommand"
Cohesion: 0.20
Nodes (9): CreateCompanyCommand, Address, City, Email, Logo, Name, Phones, TaxId (+1 more)

### Community 94 - "UpdateCompanyCommand"
Cohesion: 0.13
Nodes (12): UpdateCompanyCommand, Address, City, Email, Id, Logo, Name, Phones (+4 more)

### Community 95 - "MonthlyOperationDTO"
Cohesion: 0.15
Nodes (14): GetAllMonthlyOperationHandler, GetAllMonthlyOperationQuery, TruckId, MonthlyOperationDTO, CreatedDate, Days, EndKm, Gallons (+6 more)

### Community 96 - "RolePermission"
Cohesion: 0.12
Nodes (9): DeletePageValidator, RolePermissionConfiguration, RolePermissionRepository, RolePermission, CreatedDate, Id, ModifiedDate, PageId (+1 more)

### Community 97 - "UpdateUserCommand"
Cohesion: 0.20
Nodes (10): UpdateUserCommand, CurrentUserId, FirstName, Id, IsActive, LastName, MiddleName, PhoneNumber (+2 more)

### Community 98 - "TruckScheduledMaintenanceDTO"
Cohesion: 0.14
Nodes (14): GetAllTruckScheduledMaintenanceHandler, GetAllTruckScheduledMaintenanceQuery, TruckId, TruckScheduledMaintenanceDTO, Activity, CreatedDate, Date, Id (+6 more)

### Community 99 - "IRequestHandler"
Cohesion: 0.04
Nodes (28): CreateAccountPayableHandler, GetAllAccountPayableHandler, GetAccountPayableByIdHandler, PayAccountPayableCommand, Id, PaidDate, PayAccountPayableHandler, PayAccountPayableValidator (+20 more)

### Community 101 - "CreateMonthlyOperationCommand"
Cohesion: 0.25
Nodes (8): CreateMonthlyOperationCommand, Days, EndKm, Gallons, Hours, Month, StartKm, TruckId

### Community 102 - "IncidentDTO"
Cohesion: 0.18
Nodes (11): GetAllIncidentHandler, GetAllIncidentQuery, TruckId, IncidentDTO, CreatedDate, Date, Id, ModifiedDate (+3 more)

### Community 103 - "UpdateAccountPayableCommand"
Cohesion: 0.14
Nodes (14): UpdateAccountPayableCommand, Amount, Category, Date, Description, ExpenseId, Id, PaidDate (+6 more)

### Community 104 - "RoleDTO"
Cohesion: 0.06
Nodes (30): CreateRoleCommand, Name, CreateRoleHandler, CreateRoleValidator, DeleteRoleCommand, Id, DeleteRoleHandler, DeleteRoleValidator (+22 more)

### Community 105 - "InvoiceBalance"
Cohesion: 0.18
Nodes (10): InvoiceBalance, Amount, ClientId, Id, IssueDate, Number, PaidAmount, PaidDate (+2 more)

### Community 106 - "DeleteMonthlyOperationCommand"
Cohesion: 0.24
Nodes (5): DeleteMonthlyOperationCommand, Id, DeleteMonthlyOperationHandler, DeleteMonthlyOperationValidator, Application.MonthlyOperations.Delete

### Community 107 - "SearchGroupDTO"
Cohesion: 0.20
Nodes (8): SearchGroupDTO, Group, Items, Total, SearchItemDTO, Id, Subtitle, Title

### Community 108 - "UpdateExpenseCommand"
Cohesion: 0.22
Nodes (9): UpdateExpenseCommand, Amount, Category, Date, Description, Id, Supplier, TruckId (+1 more)

### Community 109 - "CalendarDTO"
Cohesion: 0.08
Nodes (20): GetCalendarQuery, Month, GetCalendarValidator, Application.Calendar.Get, CalendarDTO, Events, Month, Upcoming (+12 more)

### Community 111 - "GetAllTripQuery"
Cohesion: 0.33
Nodes (6): GetAllTripQuery, BillingStatementId, ClientId, InvoiceId, TruckId, WorksiteId

### Community 114 - "CreateAccountPayableCommand"
Cohesion: 0.15
Nodes (13): CreateAccountPayableCommand, Amount, Category, Date, Description, ExpenseId, PaidDate, Status (+5 more)

### Community 115 - "SessionUserDTO"
Cohesion: 0.19
Nodes (9): GetMeHandler, GetMeQuery, Id, SessionUserDTO, Email, FullName, Id, PhoneNumber (+1 more)

### Community 116 - "UpdateMonthlyOperationCommand"
Cohesion: 0.18
Nodes (10): UpdateMonthlyOperationCommand, Days, EndKm, Gallons, Hours, Id, Month, StartKm (+2 more)

### Community 117 - "UpdateTruckScheduledMaintenanceCommand"
Cohesion: 0.22
Nodes (9): UpdateTruckScheduledMaintenanceCommand, Activity, Date, Id, IntervalKm, LastKm, NextKm, Notes (+1 more)

### Community 118 - "Page"
Cohesion: 0.17
Nodes (8): PageConfiguration, Page, CreatedDate, Description, Id, ModifiedDate, Name, Route

### Community 119 - "HttpGet"
Cohesion: 0.22
Nodes (4): BillingStatementWorksiteController, GetAllBillingStatementWorksiteQuery, BillingStatementId, WorksiteId

### Community 120 - "CreateExpenseCommand"
Cohesion: 0.25
Nodes (8): CreateExpenseCommand, Amount, Category, Date, Description, Supplier, TruckId, WorksiteId

### Community 121 - "Domain.Reports"
Cohesion: 0.09
Nodes (15): Domain.Reports, AmountByClient, Amount, ClientId, ExpenseByCategory, Amount, Category, TruckId (+7 more)

### Community 122 - "GetCompanyByIdHandler"
Cohesion: 0.24
Nodes (5): GetCompanyByIdHandler, GetCompanyByIdQuery, Id, GetCompanyByIdValidator, Application.Companies.GetById

### Community 123 - "DeleteBillingStatementWorksiteCommand"
Cohesion: 0.33
Nodes (4): DeleteBillingStatementWorksiteCommand, Id, DeleteBillingStatementWorksiteValidator, Application.BillingStatementWorksites.Delete

### Community 124 - "TokenService.cs"
Cohesion: 0.10
Nodes (12): TokenService, MaxSession, JwtSetting, AccessTokenMinutes, Audience, Issuer, Key, MaxSessionHours (+4 more)

### Community 125 - "UpdateDocumentExpirationCommand"
Cohesion: 0.29
Nodes (6): UpdateDocumentExpirationCommand, Document, ExpirationDate, Id, TruckId, UpdateDocumentExpirationHandler

### Community 126 - "DeleteMaintenanceCommand"
Cohesion: 0.33
Nodes (4): DeleteMaintenanceCommand, Id, DeleteMaintenanceValidator, Application.Maintenances.Delete

### Community 127 - "GetResultsQuery"
Cohesion: 0.29
Nodes (5): GetResultsQuery, Month, Year, GetResultsValidator, Application.Results.Get

### Community 129 - "GetTruckScheduledMaintenanceByIdHandler"
Cohesion: 0.33
Nodes (4): GetTruckScheduledMaintenanceByIdHandler, GetTruckScheduledMaintenanceByIdQuery, Id, GetTruckScheduledMaintenanceByIdValidator

### Community 130 - "TruckTire"
Cohesion: 0.10
Nodes (14): TruckTireConfiguration, TruckTireRepository, TruckTire, Brand, Condition, CreatedDate, Id, LegacyId (+6 more)

### Community 131 - "DeleteCompanyCommand"
Cohesion: 0.16
Nodes (7): DeleteCompanyCommand, Id, DeleteCompanyHandler, DeleteCompanyValidator, Application.Companies.Delete, CompanyRepository, ICompanyRepository

### Community 132 - "CreateTruckScheduledMaintenanceCommand"
Cohesion: 0.20
Nodes (9): CreateTruckScheduledMaintenanceCommand, Activity, Date, IntervalKm, LastKm, NextKm, Notes, TruckId (+1 more)

### Community 133 - "CreateIncidentCommand"
Cohesion: 0.29
Nodes (6): CreateIncidentCommand, Date, ReportedBy, Text, TruckId, CreateIncidentHandler

### Community 134 - "CreateTruckTireCommand"
Cohesion: 0.20
Nodes (9): CreateTruckTireCommand, Brand, Condition, Notes, Position, PressurePsi, TreadDepthMm, TruckId (+1 more)

### Community 135 - "02_TablaUser.sql"
Cohesion: 0.60
Nodes (4): Accounts, Accounts.User, IX_User_LegacyId, UX_User_Email

### Community 136 - "03_ActualizarTablaUser.sql"
Cohesion: 0.60
Nodes (4): Accounts, Accounts.User, IX_User_LegacyId, UX_User_Email

### Community 137 - "UserRepository"
Cohesion: 0.13
Nodes (6): CreateUserValidator, LogoutAllCommand, CurrentUserId, LogoutAllHandler, UserRepository, IUserRepository

### Community 138 - "GetWorksitePriceByIdHandler"
Cohesion: 0.33
Nodes (4): GetWorksitePriceByIdHandler, GetWorksitePriceByIdQuery, Id, GetWorksitePriceByIdValidator

### Community 141 - "ClientDTO"
Cohesion: 0.22
Nodes (8): ClientDTO, CreatedDate, Email, Id, ModifiedDate, Name, Phone, TaxId

### Community 142 - "IssueInvoiceCommand"
Cohesion: 0.33
Nodes (6): IssueInvoiceCommand, BillingStatementIds, ClientId, IssueDate, Number, TripIds

### Community 143 - "ActionResult"
Cohesion: 0.06
Nodes (5): AccountPayableController, AuthController, CurrentUserId, InvoiceController, PageController

### Community 144 - "IInvoiceRepository.GetInvoiceByIdAsync"
Cohesion: 0.07
Nodes (17): CreateInvoicePaymentHandler, CreateInvoicePaymentValidator, DeleteInvoicePaymentCommand, Id, DeleteInvoicePaymentHandler, DeleteInvoicePaymentValidator, GetInvoicePaymentByIdHandler, GetInvoicePaymentByIdQuery (+9 more)

### Community 145 - "ControllerBase"
Cohesion: 0.07
Nodes (9): AlertController, CalendarController, DashboardController, InvoicePaymentController, PortfolioController, ResultController, SearchController, UsersController (+1 more)

### Community 147 - "UpdateIncidentCommand"
Cohesion: 0.22
Nodes (6): UpdateIncidentCommand, Date, Id, ReportedBy, Text, TruckId

### Community 149 - "GetMonthlyOperationByIdHandler"
Cohesion: 0.22
Nodes (5): GetMonthlyOperationByIdHandler, GetMonthlyOperationByIdQuery, Id, GetMonthlyOperationByIdValidator, Application.MonthlyOperations.GetById

### Community 150 - "GetTruckByIdHandler"
Cohesion: 0.50
Nodes (3): GetTruckByIdHandler, GetTruckByIdQuery, Id

### Community 151 - "GetPermissionsHandler"
Cohesion: 0.19
Nodes (8): GetPermissionsHandler, GetPermissionsQuery, UserId, PermissionsDTO, Pages, UserAccess, IsAdmin, Routes

### Community 153 - "UnbilledTrips"
Cohesion: 0.40
Nodes (4): UnbilledTrips, Amount, Count, WithoutStatementCount

### Community 154 - "UpdateClientCommand"
Cohesion: 0.25
Nodes (7): UpdateClientCommand, Email, Id, Name, Phone, TaxId, UpdateClientHandler

### Community 156 - "UpdateWorksitePriceCommand"
Cohesion: 0.29
Nodes (6): UpdateWorksitePriceCommand, Id, Material, PricePerM3, WorksiteId, UpdateWorksitePriceHandler

### Community 157 - "Domain.Pages"
Cohesion: 0.17
Nodes (5): Application.Pages.GetById, Application.Pages.GetAll, Application.Pages.Create, Domain.Pages, Application.Pages.Update

### Community 158 - "MaintenanceAlertDTO"
Cohesion: 0.22
Nodes (8): MaintenanceAlertDTO, DaysRemaining, Kind, KmRemaining, LicensePlate, Overdue, Title, TruckId

### Community 164 - "IUserRoleRepository.GetAllUserRolesAsync"
Cohesion: 0.12
Nodes (8): UpdateUserHandler, UpdateUserValidator, UserRoleRepository, UserRoleDTO, IsSystem, RoleId, RoleName, UserId

### Community 167 - "GetUserByIdQuery"
Cohesion: 0.50
Nodes (3): GetUserByIdQuery, Id, GetUserByIdValidator

### Community 168 - "PageDTO"
Cohesion: 0.21
Nodes (9): GetAllPageHandler, GetAllPageQuery, PageDTO, CreatedDate, Description, Id, ModifiedDate, Name (+1 more)

### Community 170 - "GetAllClientHandler"
Cohesion: 0.38
Nodes (3): GetAllClientHandler, GetAllClientQuery, Application.Clients.GetAll

### Community 171 - "UpdateBillingStatementCommand"
Cohesion: 0.25
Nodes (8): UpdateBillingStatementCommand, ClientId, Date, FromDate, Id, InvoiceId, Number, ToDate

### Community 172 - "DeleteExpenseCommand"
Cohesion: 0.33
Nodes (4): DeleteExpenseCommand, Id, DeleteExpenseValidator, Application.Expenses.Delete

### Community 173 - "CreatePageCommand"
Cohesion: 0.25
Nodes (6): CreatePageCommand, Description, Name, Route, CreatePageHandler, CreatePageValidator

### Community 174 - "DeleteDocumentExpirationCommand"
Cohesion: 0.24
Nodes (5): DeleteDocumentExpirationCommand, Id, DeleteDocumentExpirationHandler, DeleteDocumentExpirationValidator, Application.DocumentExpirations.Delete

### Community 175 - "AmountByTruck"
Cohesion: 0.33
Nodes (5): AmountByTruck, Amount, Count, TruckId, Volume

### Community 176 - "CreateClientCommand"
Cohesion: 0.40
Nodes (5): CreateClientCommand, Email, Name, Phone, TaxId

### Community 178 - "WorksiteController"
Cohesion: 0.10
Nodes (6): RoleController, WorksiteController, GetAllWorksiteHandler, GetAllWorksiteQuery, ClientId, Application.Worksites.GetAll

### Community 180 - "ChangePasswordCommand"
Cohesion: 0.33
Nodes (5): ChangePasswordCommand, CurrentPassword, CurrentUserId, NewPassword, ChangePasswordValidator

### Community 181 - "Domain.Maintenances"
Cohesion: 0.20
Nodes (6): GetAllMaintenanceHandler, GetAllMaintenanceQuery, ExpenseId, TruckId, Domain.Maintenances, Application.Maintenances.GetAll

### Community 182 - "UpdatePageCommand"
Cohesion: 0.25
Nodes (6): UpdatePageCommand, Description, Id, Name, UpdatePageHandler, UpdatePageValidator

### Community 183 - "IPageRepository"
Cohesion: 0.17
Nodes (5): DeletePageCommand, Id, DeletePageHandler, PageRepository, IPageRepository

### Community 184 - "GetAccountPayableByIdQuery"
Cohesion: 0.50
Nodes (3): GetAccountPayableByIdQuery, Id, GetAccountPayableByIdValidator

### Community 185 - "GetPageByIdHandler"
Cohesion: 0.33
Nodes (4): GetPageByIdHandler, GetPageByIdQuery, Id, GetPageByIdValidator

### Community 190 - "LoginCommand"
Cohesion: 0.40
Nodes (4): LoginCommand, Email, Password, LoginValidator

### Community 193 - "SetRolePagesCommand"
Cohesion: 0.50
Nodes (4): SetRolePagesCommand, Id, PageIds, SetRolePagesValidator

### Community 194 - "CreateWorksitePriceCommand"
Cohesion: 0.33
Nodes (5): CreateWorksitePriceCommand, Material, PricePerM3, WorksiteId, CreateWorksitePriceHandler

### Community 199 - "GetMaintenanceByIdHandler"
Cohesion: 0.22
Nodes (5): GetMaintenanceByIdHandler, GetMaintenanceByIdQuery, Id, GetMaintenanceByIdValidator, Application.Maintenances.GetById

## Knowledge Gaps
- **1154 isolated node(s):** `BillingStatementId`, `WorksiteId`, `Id`, `BillingStatementId`, `Id` (+1149 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1600 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **35 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Truck` connect `Truck` to `EntityTypeBuilder`, `DateOnly`, `DateTime`, `AbstractValidator`, `Task`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **What connects `BillingStatementId`, `WorksiteId`, `Id` to the rest of the system?**
  _1154 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `BillingStatementWorksiteDTO` be split into smaller, more focused modules?**
  _Cohesion score 0.07084785133565621 - nodes in this community are weakly interconnected._
- **Why does `TruckScheduledMaintenance` connect `TruckScheduledMaintenance` to `PanelImporter.RunAsync`, `EntityTypeBuilder`, `CreateTruckScheduledMaintenanceCommand`, `ITruckScheduledMaintenanceRepository`, `DateOnly`, `DateTime`, `Task`?**
  _High betweenness centrality (0.024) - this node is a cross-community bridge._
- **Should `Domain.Clients` be split into smaller, more focused modules?**
  _Cohesion score 0.054901960784313725 - nodes in this community are weakly interconnected._
- **Why does `Client` connect `Client` to `Task`, `IClientRepository`, `ClientRepository`, `DateTime`?**
  _High betweenness centrality (0.022) - this node is a cross-community bridge._
- **Should `Domain.Users` be split into smaller, more focused modules?**
  _Cohesion score 0.04477101845522898 - nodes in this community are weakly interconnected._