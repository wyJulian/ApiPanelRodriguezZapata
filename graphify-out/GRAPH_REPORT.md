# Graph Report - ApiPanelRodriguezZapata  (2026-11-13)

## Corpus Check
- 572 files · ~66,621 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1 file(s) not represented in the graph (top: .user 1)

## Summary
- 3830 nodes · 9182 edges · 221 communities (171 shown, 50 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 705 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- EntityTypeBuilder
- AttachInvoicePdfCommand
- Domain.BillingStatements
- DocumentExpiration
- Domain.Roles
- GetResultsHandler.Handle
- WorksitePriceDTO
- BillingStatementWorksite
- domain_trucks
- ChangePasswordCommand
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
- IInvoiceRepository.GetInvoiceByIdAsync
- UpdateWorksiteCommand
- IBillingStatementRepository
- User
- ExpenseDTO
- CreateTruckCommand
- ApiPanelRodriguezZapata.csproj
- Domain.Pages
- Domain.WorksitePrices
- MarkInvoicePaidCommand
- ITruckRepository.GetTruckByIdAsync
- Program.cs
- IClientRepository
- ApplicationDbContext
- PortfolioInvoiceDTO
- ProducesResponseType
- TripDTO
- UserDTO
- Trip
- Domain.Trucks
- BillingStatement
- IClientRepository.GetClientByIdAsync
- GetAllWorksiteHandler
- Expense
- Domain.Companies
- AccountPayable
- IAccountPayableRepository
- MonthlyOperation
- domain_billingstatements
- DateOnly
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
- IRoleRepository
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
- fluentvalidation
- CreateMaintenanceCommand
- CreateUserCommand
- Company
- DAL.Configuration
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
- Incident
- UpdateAccountPayableCommand
- RoleDTO
- InvoiceBalance
- CreateUserHandler
- SearchQuery
- domain_invoices
- CalendarDTO
- Domain.Invoices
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
- PortfolioDTO
- GetCompanyByIdHandler
- WorksitePrice
- TokenService.cs
- UpdateDocumentExpirationCommand
- DeleteMaintenanceCommand
- GetResultsQuery
- CreateInvoiceCommand
- PayAccountPayableCommand
- InvoicePayment
- DeleteCompanyCommand
- CreateTruckScheduledMaintenanceCommand
- TruckController
- CreateTruckTireCommand
- 02_TablaUser.sql
- 03_ActualizarTablaUser.sql
- CreateWorksiteCommand
- TruckTire
- UpdateInvoiceCommand
- TripController
- ITruckScheduledMaintenanceRepository
- IRequest
- MaintenanceAlertDTO
- InvoicePaymentDTO
- HttpGet
- RemoveBillingStatementPdfCommand
- SearchQuery
- ITripRepository
- CreateWorksitePriceCommand
- GetTruckByIdHandler
- GetPermissionsHandler
- DeleteInvoicePaymentCommand
- GetPortfolioHandler.Handle
- PayableAlertDTO
- AssemblyReference.cs
- UpdateInvoicePaymentCommand
- IMaintenanceRepository
- PanelImporter.RunAsync
- RecomposeBillingStatementTrip
- AttachInvoicePdfCommand
- UpdateMaintenanceCommand
- Domain.Users
- DocumentExpirationController
- InvoicePaymentController
- GetDashboardQuery
- DeleteTruckScheduledMaintenanceCommand
- DeleteExpenseCommand
- UpdateWorksitePriceCommand
- DeleteDocumentExpirationCommand
- IRoleRepository.ExistsByNameAsync
- WorksiteController
- WorksitePriceController
- HttpPut
- DeleteAccountPayableValidator
- DocumentExpirationRepository
- RemoveInvoicePdfHandler
- TruckTireRepository
- WorksiteRepository
- CreateInvoicePaymentCommand
- ExportBillingStatementQuery
- UpdateBillingStatementCommand
- PageAccessAttribute
- IBillingStatementRepository.GetBillingStatementByIdAsync
- AttachBillingStatementPdfCommand
- CreateBillingStatementCommand
- IReportRepository.GetExpenseTotalsByCategoryAsync
- DeleteInvoiceValidator.cs
- GetAllTruckHandler
- DeleteIncidentCommand
- GetMaintenanceByIdHandler
- DeleteWorksitePriceCommand
- DeleteTruckTireCommand
- GetTruckTireByIdHandler
- LogoutAllCommand
- ClientConfiguration.cs
- DocumentExpirationConfiguration.cs
- GetBillingStatementByIdHandler
- CreateTruckHandler
- InvoiceConfiguration.cs
- MonthlyOperationConfiguration.cs
- UserConfiguration.cs
- UserRoleConfiguration.cs
- WorksiteConfiguration.cs
- UserRoleRepository
- GetAllAccountPayableQuery
- CreateDocumentExpirationCommand

## God Nodes (most connected - your core abstractions)
1. `ApplicationDbContext` - 75 edges
2. `Truck` - 46 edges
3. `TruckDTO` - 45 edges
4. `User` - 44 edges
5. `Domain.Reports` - 41 edges
6. `BillingStatementDTO` - 40 edges
7. `UpdateTruckCommand` - 37 edges
8. `InvoiceDTO` - 34 edges
9. `CreateTruckCommand` - 34 edges
10. `Domain.BillingStatements` - 34 edges

## Surprising Connections (you probably didn't know these)
- `Reparto por capas (front solo muestra, back calcula)` --semantically_similar_to--> `Capas Domain, DAL, Application, API`  [INFERRED] [semantically similar]
  docs/ANALISIS_FUNCIONALIDADES.md → .ai-style-rules.md
- `Reglas de trabajo (verificar con base temporal, sin comentarios)` --semantically_similar_to--> `Cero comentarios en el código`  [INFERRED] [semantically similar]
  docs/PENDIENTES.md → .ai-style-rules.md
- `AccountPayableConfiguration` --references--> `AccountPayable`  [EXTRACTED]
  DAL/Configuration/AccountPayableConfiguration.cs → Domain/AccountsPayable/AccountPayable.cs
- `BillingStatementWorksiteConfiguration` --references--> `BillingStatementWorksite`  [EXTRACTED]
  DAL/Configuration/BillingStatementWorksiteConfiguration.cs → Domain/BillingStatementWorksites/BillingStatementWorksite.cs
- `CompanyConfiguration` --references--> `Company`  [EXTRACTED]
  DAL/Configuration/CompanyConfiguration.cs → Domain/Companies/Company.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Reglas de patrón cinemaback** — ai_style_rules_layers, ai_style_rules_no_foreign_keys, ai_style_rules_dto_in_handler, ai_style_rules_validator_rules, ai_style_rules_no_comments [EXTRACTED 1.00]
- **Bloques de la hoja de ruta** — docs_pendientes_block_a, docs_pendientes_block_b, docs_pendientes_block_c, docs_pendientes_block_d, docs_pendientes_block_e, docs_pendientes_block_f, docs_pendientes_block_g [EXTRACTED 1.00]

## Communities (221 total, 50 thin omitted)

### Community 0 - "EntityTypeBuilder"
Cohesion: 0.12
Nodes (6): BillingStatementConfiguration, BillingStatementWorksiteConfiguration, CompanyConfiguration, PageConfiguration, RoleConfiguration, TripConfiguration

### Community 1 - "AttachInvoicePdfCommand"
Cohesion: 0.10
Nodes (16): PdfStorage, PdfSetting, RootPath, GetBillingStatementPdfHandler, GetBillingStatementPdfQuery, Id, GetInvoicePdfHandler, GetInvoicePdfQuery (+8 more)

### Community 2 - "Domain.BillingStatements"
Cohesion: 0.09
Nodes (10): Application.BillingStatements.GetById, Application.BillingStatements.Create, Domain.BillingStatements, Application.BillingStatements.Update, Application.IServices, Application.BillingStatements.Export, Application.BillingStatements.AttachPdf, Application.BillingStatements.GetAll (+2 more)

### Community 3 - "DocumentExpiration"
Cohesion: 0.20
Nodes (8): DocumentExpiration, CreatedDate, Document, ExpirationDate, Id, LegacyId, ModifiedDate, TruckId

### Community 4 - "Domain.Roles"
Cohesion: 0.11
Nodes (12): SetRolePagesCommand, Id, PageIds, SetRolePagesValidator, Application.Roles.GetAll, Application.Roles.GetById, Application.Roles.Update, Application.Roles.SetPages (+4 more)

### Community 5 - "GetResultsHandler.Handle"
Cohesion: 0.08
Nodes (19): GetDashboardHandler, GetResultsHandler, AmountByClient, Amount, ClientId, AmountByMonth, Amount, Count (+11 more)

### Community 6 - "WorksitePriceDTO"
Cohesion: 0.16
Nodes (11): GetWorksitePriceByIdHandler, GetWorksitePriceByIdQuery, Id, GetWorksitePriceByIdValidator, WorksitePriceDTO, CreatedDate, Id, Material (+3 more)

### Community 7 - "BillingStatementWorksite"
Cohesion: 0.05
Nodes (31): CreateBillingStatementWorksiteCommand, BillingStatementId, WorksiteId, CreateBillingStatementWorksiteHandler, DeleteBillingStatementWorksiteCommand, Id, DeleteBillingStatementWorksiteHandler, DeleteBillingStatementWorksiteValidator (+23 more)

### Community 8 - "domain_trucks"
Cohesion: 0.09
Nodes (12): Application.TruckTires.Update, Application.TruckScheduledMaintenances.GetAll, Domain.TruckTires, Domain.TruckScheduledMaintenances, Application.TruckTires.GetById, Application.TruckScheduledMaintenances.Delete, Application.TruckTires.Create, Application.TruckScheduledMaintenances.Update (+4 more)

### Community 9 - "ChangePasswordCommand"
Cohesion: 0.29
Nodes (5): ChangePasswordCommand, CurrentPassword, CurrentUserId, NewPassword, ChangePasswordValidator

### Community 10 - "UserRole"
Cohesion: 0.18
Nodes (7): UpdateUserHandler, UserRole, CreatedDate, Id, ModifiedDate, RoleId, UserId

### Community 11 - "ResultsDTO"
Cohesion: 0.10
Nodes (19): ResultMonthDTO, Collected, Expense, Income, Month, PreviousProfit, Profit, TripCount (+11 more)

### Community 12 - "Análisis: del panel en Python a Angular + .NET"
Cohesion: 0.07
Nodes (36): Reglas de estilo del back (heredadas de cinemaback), Authorize en todo controller, AllowAnonymous solo login y register, cinemaback (proyecto de referencia), Base creada con scripts SQL manuales sin migraciones, Convención de nombres de repositorios, Análisis: del panel en Python a Angular + .NET, Cuentas y seguridad (A1-A12), Contexto del negocio Rodríguez Zapata (+28 more)

### Community 15 - "AlertsDTO"
Cohesion: 0.07
Nodes (23): GetAlertsQuery, Application.Alerts.Get, AlertsDTO, Documents, Invoices, Maintenance, Payables, Total (+15 more)

### Community 16 - "Truck"
Cohesion: 0.05
Nodes (35): TruckRepository, Truck, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color (+27 more)

### Community 17 - "InvoiceDTO"
Cohesion: 0.11
Nodes (14): GetAllInvoiceHandler, UpdateInvoiceHandler, InvoiceDTO, Amount, ClientId, CreatedDate, HasPdf, Id (+6 more)

### Community 18 - "TruckTireDTO"
Cohesion: 0.17
Nodes (11): TruckTireDTO, Brand, Condition, CreatedDate, Id, ModifiedDate, Notes, Position (+3 more)

### Community 19 - "ITruckTireRepository"
Cohesion: 0.11
Nodes (9): UpdateAccountPayableHandler, GetAlertsHandler, CreateMaintenanceHandler, CreateMaintenanceValidator, DeleteMaintenanceHandler, UpdateMaintenanceHandler, DeleteTruckValidator, DeleteWorksiteHandler (+1 more)

### Community 20 - "BillingStatementDTO"
Cohesion: 0.09
Nodes (19): GetAllBillingStatementHandler, GetAllBillingStatementQuery, ClientId, InvoiceId, GetBillingStatementByIdQuery, Id, UpdateBillingStatementHandler, BillingStatementDTO (+11 more)

### Community 21 - "AbstractValidator"
Cohesion: 0.08
Nodes (23): CreateAccountPayableValidator, UpdateAccountPayableValidator, GetBillingStatementPdfValidator, CreateDocumentExpirationValidator, UpdateDocumentExpirationValidator, CreateExpenseValidator, UpdateExpenseValidator, CreateIncidentValidator (+15 more)

### Community 23 - "DashboardDTO"
Cohesion: 0.07
Nodes (28): ClientTotalDTO, ClientId, Name, Total, DashboardDTO, Expense, Income, LastMonths (+20 more)

### Community 24 - "UpdateTruckCommand"
Cohesion: 0.06
Nodes (32): UpdateTruckCommand, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CurrentKm (+24 more)

### Community 25 - "TruckDTO"
Cohesion: 0.06
Nodes (33): TruckDTO, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CreatedDate (+25 more)

### Community 26 - "IInvoiceRepository.GetInvoiceByIdAsync"
Cohesion: 0.13
Nodes (3): CreateInvoicePaymentValidator, InvoicePaymentRepository, IInvoicePaymentRepository

### Community 27 - "UpdateWorksiteCommand"
Cohesion: 0.18
Nodes (10): UpdateWorksiteCommand, ClientId, Contact, Email, Id, Location, Name, Phone (+2 more)

### Community 28 - "IBillingStatementRepository"
Cohesion: 0.08
Nodes (14): ComposeBillingStatementHandler, ComposeBillingStatementValidator, DeleteBillingStatementHandler, ExportBillingStatementHandler, RecomposeBillingStatementHandler, RecomposeBillingStatementValidator, CreateBillingStatementWorksiteValidator, UpdateBillingStatementWorksiteValidator (+6 more)

### Community 29 - "User"
Cohesion: 0.07
Nodes (23): UserRepository, IUserRepository, User, CreatedDate, Email, EmailConfirmed, FailedLoginAttempts, FirstName (+15 more)

### Community 30 - "ExpenseDTO"
Cohesion: 0.08
Nodes (25): GetExpenseByIdHandler, GetExpenseByIdQuery, Id, GetExpenseByIdValidator, UpdateExpenseCommand, Amount, Category, Date (+17 more)

### Community 31 - "CreateTruckCommand"
Cohesion: 0.07
Nodes (30): CreateTruckCommand, AffiliatedCompany, Axles, BedCapacityM3, Brand, Chassis, Color, CurrentKm (+22 more)

### Community 32 - "ApiPanelRodriguezZapata.csproj"
Cohesion: 0.08
Nodes (24): net10.0, Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.SqlServer (10.0.12), net10.0, Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.SqlServer (10.0.12), Microsoft.NET.Sdk, net10.0 (+16 more)

### Community 33 - "Domain.Pages"
Cohesion: 0.12
Nodes (7): GetPageByIdValidator, UpdatePageValidator, Application.Pages.GetById, Application.Pages.GetAll, Application.Pages.Create, Domain.Pages, Application.Pages.Update

### Community 34 - "Domain.WorksitePrices"
Cohesion: 0.15
Nodes (7): Application.WorksitePrices.Delete, Application.WorksitePrices.GetAll, Application.WorksitePrices.Create, Domain.WorksitePrices, Application.WorksitePrices.Update, Application.Worksites.Delete, Application.WorksitePrices.GetById

### Community 35 - "MarkInvoicePaidCommand"
Cohesion: 0.25
Nodes (6): MarkInvoicePaidCommand, Date, Id, RecordedBy, MarkInvoicePaidValidator, Application.Invoices.MarkPaid

### Community 36 - "ITruckRepository.GetTruckByIdAsync"
Cohesion: 0.11
Nodes (4): CreateTruckScheduledMaintenanceValidator, UpdateTruckScheduledMaintenanceValidator, CreateTruckTireValidator, UpdateTruckTireValidator

### Community 37 - "Program.cs"
Cohesion: 0.06
Nodes (6): DAL, Application.BillingStatements.Compose, ApiPanelRodriguezZapata.Services, Application.Maintenances.Create, ApiPanelRodriguezZapata.Settings, Application.Invoices.Issue

### Community 38 - "IClientRepository"
Cohesion: 0.04
Nodes (43): CreateClientCommand, Email, Name, Phone, TaxId, CreateClientHandler, CreateClientValidator, DeleteClientCommand (+35 more)

### Community 39 - "ApplicationDbContext"
Cohesion: 0.04
Nodes (24): ApplicationDbContext, AccountPayable, BillingStatement, BillingStatementWorksite, Client, Company, DocumentExpiration, Expense (+16 more)

### Community 40 - "PortfolioInvoiceDTO"
Cohesion: 0.12
Nodes (16): PortfolioInvoiceDTO, Amount, Balance, ClientId, ClientName, DaysToDue, DueDate, HasPdf (+8 more)

### Community 41 - "ProducesResponseType"
Cohesion: 0.07
Nodes (11): AccountPayableController, AuthController, CurrentUserId, BillingStatementController, InvoiceController, PageController, RoleController, UsersController (+3 more)

### Community 42 - "TripDTO"
Cohesion: 0.09
Nodes (22): GetTripByIdHandler, GetTripByIdQuery, Id, GetTripByIdValidator, TripDTO, BillingStatementId, ClientId, CreatedDate (+14 more)

### Community 43 - "UserDTO"
Cohesion: 0.10
Nodes (17): GetAllUserQuery, GetUserByIdHandler, UserDTO, CreatedDate, Email, FirstName, FullName, Id (+9 more)

### Community 44 - "Trip"
Cohesion: 0.09
Nodes (19): Trip, BillingStatementId, ClientId, CreatedDate, Date, DispatchNote, Id, InvoiceId (+11 more)

### Community 45 - "Domain.Trucks"
Cohesion: 0.05
Nodes (21): Application.Maintenances.GetById, Domain.Trucks, Application.Invoices.GetAll, Application.AccountsPayable.Pay, Application.Trucks.GetById, Application.Expenses.GetAll, Application.Expenses.Update, Application.Trucks.GetAll (+13 more)

### Community 46 - "BillingStatement"
Cohesion: 0.12
Nodes (14): CreateBillingStatementHandler, BillingStatement, ClientId, CreatedDate, Date, FromDate, Id, InvoiceId (+6 more)

### Community 47 - "IClientRepository.GetClientByIdAsync"
Cohesion: 0.12
Nodes (5): CreateBillingStatementValidator, CreateInvoiceValidator, UpdateInvoiceValidator, InvoiceRepository, IInvoiceRepository

### Community 48 - "GetAllWorksiteHandler"
Cohesion: 0.32
Nodes (4): GetAllWorksiteHandler, GetAllWorksiteQuery, ClientId, Application.Worksites.GetAll

### Community 49 - "Expense"
Cohesion: 0.09
Nodes (15): CreateExpenseHandler, ExpenseRepository, Expense, Amount, Category, CreatedDate, Date, Description (+7 more)

### Community 50 - "Domain.Companies"
Cohesion: 0.20
Nodes (4): CreateCompanyValidator, Application.Companies.GetAll, Application.Companies.Create, Domain.Companies

### Community 51 - "AccountPayable"
Cohesion: 0.11
Nodes (17): AccountPayable, Amount, Category, CreatedDate, Date, Description, ExpenseId, Id (+9 more)

### Community 54 - "MonthlyOperation"
Cohesion: 0.07
Nodes (19): DeleteMonthlyOperationCommand, Id, DeleteMonthlyOperationHandler, DeleteMonthlyOperationValidator, Application.MonthlyOperations.Delete, MonthlyOperationRepository, IMonthlyOperationRepository, MonthlyOperation (+11 more)

### Community 55 - "domain_billingstatements"
Cohesion: 0.14
Nodes (7): Application.BillingStatements.Recompose, Application.BillingStatementWorksites.Update, Domain.BillingStatementWorksites, Application.BillingStatementWorksites.Create, Application.BillingStatementWorksites.Delete, Application.BillingStatementWorksites.GetById, Application.BillingStatementWorksites.GetAll

### Community 57 - "TruckScheduledMaintenance"
Cohesion: 0.13
Nodes (13): TruckScheduledMaintenanceConfiguration, TruckScheduledMaintenance, Activity, CreatedDate, Date, Id, IntervalKm, LastKm (+5 more)

### Community 58 - "Task"
Cohesion: 0.05
Nodes (16): GetAllBillingStatementWorksiteHandler, GetAllDocumentExpirationHandler, GetAllDocumentExpirationQuery, TruckId, GetAllExpenseHandler, GetAllInvoicePaymentHandler, GetAllMaintenanceHandler, GetAllPageHandler (+8 more)

### Community 59 - "01_CrearBaseDeDatos.sql"
Cohesion: 0.10
Nodes (19): Accounts.User, Catalog.Client, Catalog.Company, Catalog.Worksite, Catalog.WorksitePrice, Finance.AccountPayable, Finance.Expense, Finance.Invoice (+11 more)

### Community 60 - "DocumentExpirationDTO"
Cohesion: 0.16
Nodes (11): GetDocumentExpirationByIdHandler, GetDocumentExpirationByIdQuery, Id, GetDocumentExpirationByIdValidator, DocumentExpirationDTO, CreatedDate, Document, ExpirationDate (+3 more)

### Community 61 - "Invoice"
Cohesion: 0.11
Nodes (14): CreateInvoiceHandler, Invoice, Amount, ClientId, CreatedDate, Id, IssueDate, LegacyId (+6 more)

### Community 62 - "Domain.MonthlyOperations"
Cohesion: 0.16
Nodes (5): Application.MonthlyOperations.Update, Application.MonthlyOperations.GetAll, Application.MonthlyOperations.GetById, Domain.MonthlyOperations, Application.MonthlyOperations.Create

### Community 63 - "Maintenance"
Cohesion: 0.11
Nodes (16): Maintenance, Amount, CreatedDate, Date, Description, ExpenseId, Id, Km (+8 more)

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
Cohesion: 0.12
Nodes (16): UpdateTripCommand, BillingStatementId, ClientId, Date, DispatchNote, Id, InvoiceId, IsManualPrice (+8 more)

### Community 68 - "ResultTruckDTO"
Cohesion: 0.18
Nodes (10): ResultTruckDTO, Expense, Income, IsActive, Km, LicensePlate, Profit, TripCount (+2 more)

### Community 69 - "IRoleRepository"
Cohesion: 0.17
Nodes (9): DeletePageValidator, DeleteRoleHandler, GetAllRoleHandler, GetRoleByIdHandler, SetRolePagesHandler, UpdateRoleHandler, IRolePermissionRepository, IRoleRepository (+1 more)

### Community 71 - "LoginHandler.Handle"
Cohesion: 0.10
Nodes (12): AccountLock, ChangePasswordHandler, LoginHandler, LoginResultDTO, Error, ExpiresAt, IsLocked, SessionEndsAt (+4 more)

### Community 72 - "Domain.Incidents"
Cohesion: 0.16
Nodes (5): Domain.Incidents, Application.Incidents.Update, Application.Incidents.GetById, Application.Incidents.GetAll, Application.Incidents.Create

### Community 73 - "CreateTripCommand"
Cohesion: 0.12
Nodes (15): CreateTripCommand, BillingStatementId, ClientId, Date, DispatchNote, InvoiceId, IsManualPrice, Material (+7 more)

### Community 74 - "WorksiteDTO"
Cohesion: 0.14
Nodes (14): GetWorksiteByIdHandler, GetWorksiteByIdQuery, Id, WorksiteDTO, ClientId, Contact, CreatedDate, Email (+6 more)

### Community 75 - "ChangePasswordHandler.cs"
Cohesion: 0.13
Nodes (8): LoginCommand, Email, Password, LoginValidator, Application.Users.Login, Application.Users.ChangePassword, Application.Users.ResetPassword, Application.Users.Refresh

### Community 76 - "Worksite"
Cohesion: 0.14
Nodes (12): Worksite, ClientId, Contact, CreatedDate, Email, Id, LegacyId, Location (+4 more)

### Community 77 - "AccountPayableDTO"
Cohesion: 0.09
Nodes (20): GetAccountPayableByIdHandler, GetAccountPayableByIdQuery, Id, GetAccountPayableByIdValidator, AccountPayableDTO, Amount, Category, CreatedDate (+12 more)

### Community 78 - "CompanyDTO"
Cohesion: 0.16
Nodes (13): GetAllCompanyHandler, GetAllCompanyQuery, CompanyDTO, Address, City, CreatedDate, Email, Id (+5 more)

### Community 79 - "MaintenanceDTO"
Cohesion: 0.12
Nodes (15): MaintenanceDTO, Amount, CreatedDate, Date, Description, ExpenseId, Id, Km (+7 more)

### Community 81 - "fluentvalidation"
Cohesion: 0.06
Nodes (11): Application.Clients.Update, Application.Clients.GetById, Domain.Clients, Application.Clients.GetAll, Application.Worksites.GetById, Application.Trips.Delete, Application.Clients.Delete, Application.Pages.Delete (+3 more)

### Community 82 - "CreateMaintenanceCommand"
Cohesion: 0.15
Nodes (13): CreateMaintenanceCommand, Amount, Date, Description, ExpenseId, Km, Parts, RegisterExpense (+5 more)

### Community 83 - "CreateUserCommand"
Cohesion: 0.18
Nodes (10): CreateUserCommand, Email, FirstName, LastName, MiddleName, Password, PhoneNumber, RoleIds (+2 more)

### Community 84 - "Company"
Cohesion: 0.12
Nodes (14): CompanyRepository, Company, Address, City, CreatedDate, Email, Id, LegacyId (+6 more)

### Community 86 - "DAL.Configuration"
Cohesion: 0.14
Nodes (7): DAL.Configuration, AccountPayableConfiguration, ExpenseConfiguration, IncidentConfiguration, MaintenanceConfiguration, RolePermissionConfiguration, TruckConfiguration

### Community 87 - "ResultCategoryDTO"
Cohesion: 0.22
Nodes (7): CategoryAmountDTO, Amount, TruckId, ResultCategoryDTO, Amounts, Category, Total

### Community 88 - "Domain.DocumentExpirations"
Cohesion: 0.16
Nodes (5): Application.DocumentExpirations.GetById, Application.DocumentExpirations.Create, Application.DocumentExpirations.GetAll, Domain.DocumentExpirations, Application.DocumentExpirations.Update

### Community 89 - "Role"
Cohesion: 0.15
Nodes (7): RoleRepository, Role, CreatedDate, Id, IsSystem, ModifiedDate, Name

### Community 91 - "UpdateTruckTireCommand"
Cohesion: 0.22
Nodes (9): UpdateTruckTireCommand, Brand, Condition, Id, Notes, Position, PressurePsi, TreadDepthMm (+1 more)

### Community 92 - "Domain.Trips"
Cohesion: 0.17
Nodes (5): Application.Trips.GetAll, Application.Trips.GetById, Application.Trips.Update, Domain.Trips, Application.Trips.Create

### Community 93 - "CreateCompanyCommand"
Cohesion: 0.20
Nodes (9): CreateCompanyCommand, Address, City, Email, Logo, Name, Phones, TaxId (+1 more)

### Community 94 - "UpdateCompanyCommand"
Cohesion: 0.15
Nodes (11): UpdateCompanyCommand, Address, City, Email, Id, Logo, Name, Phones (+3 more)

### Community 95 - "MonthlyOperationDTO"
Cohesion: 0.11
Nodes (18): GetAllMonthlyOperationHandler, GetAllMonthlyOperationQuery, TruckId, GetMonthlyOperationByIdHandler, GetMonthlyOperationByIdQuery, Id, GetMonthlyOperationByIdValidator, MonthlyOperationDTO (+10 more)

### Community 96 - "RolePermission"
Cohesion: 0.16
Nodes (7): RolePermissionRepository, RolePermission, CreatedDate, Id, ModifiedDate, PageId, RoleId

### Community 97 - "UpdateUserCommand"
Cohesion: 0.11
Nodes (16): UpdateUserCommand, CurrentUserId, FirstName, Id, IsActive, LastName, MiddleName, PhoneNumber (+8 more)

### Community 98 - "TruckScheduledMaintenanceDTO"
Cohesion: 0.12
Nodes (14): GetTruckScheduledMaintenanceByIdQuery, Id, GetTruckScheduledMaintenanceByIdValidator, TruckScheduledMaintenanceDTO, Activity, CreatedDate, Date, Id (+6 more)

### Community 99 - "IRequestHandler"
Cohesion: 0.05
Nodes (26): PayAccountPayableHandler, AttachBillingStatementPdfHandler, RemoveBillingStatementPdfHandler, GetBillingStatementWorksiteByIdHandler, GetCalendarHandler, UpdateCompanyHandler, CreateDocumentExpirationHandler, DeleteDocumentExpirationHandler (+18 more)

### Community 101 - "CreateMonthlyOperationCommand"
Cohesion: 0.20
Nodes (9): CreateMonthlyOperationCommand, Days, EndKm, Gallons, Hours, Month, StartKm, TruckId (+1 more)

### Community 102 - "Incident"
Cohesion: 0.05
Nodes (39): CreateIncidentCommand, Date, ReportedBy, Text, TruckId, CreateIncidentHandler, DeleteIncidentHandler, GetAllIncidentHandler (+31 more)

### Community 103 - "UpdateAccountPayableCommand"
Cohesion: 0.14
Nodes (14): UpdateAccountPayableCommand, Amount, Category, Date, Description, ExpenseId, Id, PaidDate (+6 more)

### Community 104 - "RoleDTO"
Cohesion: 0.11
Nodes (14): CreateRoleCommand, Name, CreateRoleHandler, GetRoleByIdQuery, Id, GetRoleByIdValidator, RoleDTO, CreatedDate (+6 more)

### Community 105 - "InvoiceBalance"
Cohesion: 0.15
Nodes (12): InvoiceBalance, Amount, ClientId, HasPdf, Id, IssueDate, Number, PaidAmount (+4 more)

### Community 106 - "CreateUserHandler"
Cohesion: 0.15
Nodes (7): UserBootstrap, CreateUserHandler, ResetPasswordCommand, CurrentUserId, Id, NewPassword, ResetPasswordHandler

### Community 107 - "SearchQuery"
Cohesion: 0.11
Nodes (15): Domain.Reports, MonthSummaryDTO, Expense, Income, Month, SearchDTO, Groups, SearchGroupDTO (+7 more)

### Community 108 - "domain_invoices"
Cohesion: 0.25
Nodes (5): UpdateInvoicePaymentValidator, Application.InvoicePayments.Update, Application.InvoicePayments.GetAll, Application.InvoicePayments.Create, Domain.InvoicePayments

### Community 109 - "CalendarDTO"
Cohesion: 0.08
Nodes (20): GetCalendarQuery, Month, GetCalendarValidator, Application.Calendar.Get, CalendarDTO, Events, Month, Upcoming (+12 more)

### Community 110 - "Domain.Invoices"
Cohesion: 0.16
Nodes (5): Application.Invoices.GetPdf, Application.Invoices.Update, Application.Invoices.AttachPdf, Application.Invoices.Create, Domain.Invoices

### Community 111 - "GetAllTripQuery"
Cohesion: 0.25
Nodes (7): GetAllTripHandler, GetAllTripQuery, BillingStatementId, ClientId, InvoiceId, TruckId, WorksiteId

### Community 112 - "MaintenanceController"
Cohesion: 0.21
Nodes (4): MaintenanceController, GetAllMaintenanceQuery, ExpenseId, TruckId

### Community 113 - "TruckScheduledMaintenanceController"
Cohesion: 0.17
Nodes (4): TruckScheduledMaintenanceController, GetAllTruckScheduledMaintenanceHandler, GetAllTruckScheduledMaintenanceQuery, TruckId

### Community 114 - "CreateAccountPayableCommand"
Cohesion: 0.13
Nodes (14): CreateAccountPayableCommand, Amount, Category, Date, Description, ExpenseId, PaidDate, Status (+6 more)

### Community 115 - "SessionUserDTO"
Cohesion: 0.14
Nodes (10): GetAllUserHandler, GetMeHandler, GetMeQuery, Id, SessionUserDTO, Email, FullName, Id (+2 more)

### Community 116 - "UpdateMonthlyOperationCommand"
Cohesion: 0.18
Nodes (10): UpdateMonthlyOperationCommand, Days, EndKm, Gallons, Hours, Id, Month, StartKm (+2 more)

### Community 117 - "UpdateTruckScheduledMaintenanceCommand"
Cohesion: 0.18
Nodes (10): UpdateTruckScheduledMaintenanceCommand, Activity, Date, Id, IntervalKm, LastKm, NextKm, Notes (+2 more)

### Community 118 - "PageDTO"
Cohesion: 0.06
Nodes (33): CreatePageCommand, Description, Name, Route, CreatePageHandler, CreatePageValidator, DeletePageCommand, Id (+25 more)

### Community 119 - "HttpGet"
Cohesion: 0.19
Nodes (4): BillingStatementWorksiteController, GetAllBillingStatementWorksiteQuery, BillingStatementId, WorksiteId

### Community 120 - "CreateExpenseCommand"
Cohesion: 0.25
Nodes (8): CreateExpenseCommand, Amount, Category, Date, Description, Supplier, TruckId, WorksiteId

### Community 121 - "PortfolioDTO"
Cohesion: 0.15
Nodes (11): GetPortfolioQuery, Application.Portfolio.Get, PortfolioDTO, CollectedThisMonth, Invoices, Overdue, PendingInvoiceCount, Receivable (+3 more)

### Community 122 - "GetCompanyByIdHandler"
Cohesion: 0.24
Nodes (5): GetCompanyByIdHandler, GetCompanyByIdQuery, Id, GetCompanyByIdValidator, Application.Companies.GetById

### Community 123 - "WorksitePrice"
Cohesion: 0.18
Nodes (9): WorksitePriceConfiguration, WorksitePrice, CreatedDate, Id, LegacyId, Material, ModifiedDate, PricePerM3 (+1 more)

### Community 124 - "TokenService.cs"
Cohesion: 0.12
Nodes (13): TokenService, MaxSession, JwtSetting, AccessTokenMinutes, Audience, Issuer, Key, MaxSessionHours (+5 more)

### Community 125 - "UpdateDocumentExpirationCommand"
Cohesion: 0.25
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

### Community 129 - "PayAccountPayableCommand"
Cohesion: 0.22
Nodes (4): PayAccountPayableCommand, Id, PaidDate, PayAccountPayableValidator

### Community 130 - "InvoicePayment"
Cohesion: 0.17
Nodes (11): InvoicePaymentConfiguration, InvoicePayment, Amount, CreatedDate, Date, Id, InvoiceId, LegacyId (+3 more)

### Community 131 - "DeleteCompanyCommand"
Cohesion: 0.24
Nodes (5): DeleteCompanyCommand, Id, DeleteCompanyHandler, DeleteCompanyValidator, Application.Companies.Delete

### Community 132 - "CreateTruckScheduledMaintenanceCommand"
Cohesion: 0.20
Nodes (9): CreateTruckScheduledMaintenanceCommand, Activity, Date, IntervalKm, LastKm, NextKm, Notes, TruckId (+1 more)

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
Cohesion: 0.17
Nodes (10): CreateWorksiteCommand, ClientId, Contact, Email, Location, Name, Phone, Status (+2 more)

### Community 138 - "TruckTire"
Cohesion: 0.13
Nodes (13): TruckTireConfiguration, TruckTire, Brand, Condition, CreatedDate, Id, LegacyId, ModifiedDate (+5 more)

### Community 139 - "UpdateInvoiceCommand"
Cohesion: 0.22
Nodes (8): UpdateInvoiceCommand, Amount, ClientId, Id, IssueDate, Number, PaidDate, Status

### Community 142 - "IRequest"
Cohesion: 0.11
Nodes (17): DeleteBillingStatementCommand, Id, DeleteInvoiceCommand, Id, IssueInvoiceCommand, BillingStatementIds, ClientId, IssueDate (+9 more)

### Community 143 - "MaintenanceAlertDTO"
Cohesion: 0.22
Nodes (8): MaintenanceAlertDTO, DaysRemaining, Kind, KmRemaining, LicensePlate, Overdue, Title, TruckId

### Community 144 - "InvoicePaymentDTO"
Cohesion: 0.12
Nodes (14): GetInvoicePaymentByIdHandler, GetInvoicePaymentByIdQuery, Id, GetInvoicePaymentByIdValidator, Application.InvoicePayments.GetById, InvoicePaymentDTO, Amount, CreatedDate (+6 more)

### Community 145 - "HttpGet"
Cohesion: 0.06
Nodes (8): AlertController, CalendarController, ClientController, CompanyController, DashboardController, PortfolioController, ResultController, SearchController

### Community 146 - "RemoveBillingStatementPdfCommand"
Cohesion: 0.29
Nodes (4): RemoveBillingStatementPdfCommand, Id, RemoveBillingStatementPdfValidator, Application.BillingStatements.RemovePdf

### Community 147 - "SearchQuery"
Cohesion: 0.29
Nodes (5): SearchQuery, CurrentUserId, Q, SearchValidator, Application.Search.Get

### Community 148 - "ITripRepository"
Cohesion: 0.13
Nodes (3): DeleteTripValidator, TripRepository, ITripRepository

### Community 149 - "CreateWorksitePriceCommand"
Cohesion: 0.25
Nodes (5): CreateWorksitePriceCommand, Material, PricePerM3, WorksiteId, CreateWorksitePriceValidator

### Community 150 - "GetTruckByIdHandler"
Cohesion: 0.50
Nodes (3): GetTruckByIdHandler, GetTruckByIdQuery, Id

### Community 151 - "GetPermissionsHandler"
Cohesion: 0.15
Nodes (9): GetPermissionsHandler, GetPermissionsQuery, UserId, Application.Users.GetPermissions, PermissionsDTO, Pages, UserAccess, IsAdmin (+1 more)

### Community 152 - "DeleteInvoicePaymentCommand"
Cohesion: 0.33
Nodes (4): DeleteInvoicePaymentCommand, Id, DeleteInvoicePaymentValidator, Application.InvoicePayments.Delete

### Community 153 - "GetPortfolioHandler.Handle"
Cohesion: 0.20
Nodes (5): GetPortfolioHandler, UnbilledTrips, Amount, Count, WithoutStatementCount

### Community 154 - "PayableAlertDTO"
Cohesion: 0.25
Nodes (7): PayableAlertDTO, AccountPayableId, Amount, DaysToDue, DueDate, Supplier, SupplierInvoice

### Community 157 - "UpdateInvoicePaymentCommand"
Cohesion: 0.29
Nodes (7): UpdateInvoicePaymentCommand, Amount, Date, Id, InvoiceId, Note, RecordedBy

### Community 163 - "RecomposeBillingStatementTrip"
Cohesion: 0.06
Nodes (35): ComposeBillingStatementCommand, ClientId, Date, FromDate, ToDate, Trips, ComposeBillingStatementTrip, Date (+27 more)

### Community 164 - "AttachInvoicePdfCommand"
Cohesion: 0.29
Nodes (6): AttachInvoicePdfCommand, Content, FileName, Id, Length, AttachInvoicePdfValidator

### Community 166 - "UpdateMaintenanceCommand"
Cohesion: 0.15
Nodes (13): UpdateMaintenanceCommand, Amount, Date, Description, ExpenseId, Id, Km, Parts (+5 more)

### Community 167 - "Domain.Users"
Cohesion: 0.12
Nodes (10): GetUserByIdQuery, Id, GetUserByIdValidator, Application.Users.Update, Application.Users.GetById, Application.Users.GetMe, Application.Users.GetAll, Application.Users.Create (+2 more)

### Community 169 - "InvoicePaymentController"
Cohesion: 0.21
Nodes (3): InvoicePaymentController, GetAllInvoicePaymentQuery, InvoiceId

### Community 170 - "GetDashboardQuery"
Cohesion: 0.33
Nodes (4): GetDashboardQuery, Month, GetDashboardValidator, Application.Dashboard.Get

### Community 171 - "DeleteTruckScheduledMaintenanceCommand"
Cohesion: 0.33
Nodes (4): DeleteTruckScheduledMaintenanceCommand, Id, DeleteTruckScheduledMaintenanceHandler, DeleteTruckScheduledMaintenanceValidator

### Community 172 - "DeleteExpenseCommand"
Cohesion: 0.22
Nodes (5): DeleteExpenseCommand, Id, DeleteExpenseHandler, DeleteExpenseValidator, Application.Expenses.Delete

### Community 173 - "UpdateWorksitePriceCommand"
Cohesion: 0.29
Nodes (6): UpdateWorksitePriceCommand, Id, Material, PricePerM3, WorksiteId, UpdateWorksitePriceValidator

### Community 174 - "DeleteDocumentExpirationCommand"
Cohesion: 0.33
Nodes (4): DeleteDocumentExpirationCommand, Id, DeleteDocumentExpirationValidator, Application.DocumentExpirations.Delete

### Community 176 - "IRoleRepository.ExistsByNameAsync"
Cohesion: 0.22
Nodes (5): CreateRoleValidator, UpdateRoleCommand, Id, Name, UpdateRoleValidator

### Community 181 - "DeleteAccountPayableValidator"
Cohesion: 0.22
Nodes (5): DeleteAccountPayableCommand, Id, DeleteAccountPayableHandler, DeleteAccountPayableValidator, Application.AccountsPayable.Delete

### Community 185 - "RemoveInvoicePdfHandler"
Cohesion: 0.33
Nodes (4): RemoveInvoicePdfCommand, Id, RemoveInvoicePdfValidator, Application.Invoices.RemovePdf

### Community 188 - "CreateInvoicePaymentCommand"
Cohesion: 0.33
Nodes (6): CreateInvoicePaymentCommand, Amount, Date, InvoiceId, Note, RecordedBy

### Community 189 - "ExportBillingStatementQuery"
Cohesion: 0.25
Nodes (6): ExportBillingStatementQuery, Id, ExportBillingStatementValidator, BillingStatementExcelDTO, Content, FileName

### Community 190 - "UpdateBillingStatementCommand"
Cohesion: 0.25
Nodes (8): UpdateBillingStatementCommand, ClientId, Date, FromDate, Id, InvoiceId, Number, ToDate

### Community 192 - "IBillingStatementRepository.GetBillingStatementByIdAsync"
Cohesion: 0.13
Nodes (4): DeleteBillingStatementValidator, UpdateBillingStatementValidator, BillingStatementRepository, IBillingStatementRepository

### Community 194 - "AttachBillingStatementPdfCommand"
Cohesion: 0.20
Nodes (6): AttachBillingStatementPdfCommand, Content, FileName, Id, Length, AttachBillingStatementPdfValidator

### Community 195 - "CreateBillingStatementCommand"
Cohesion: 0.29
Nodes (7): CreateBillingStatementCommand, ClientId, Date, FromDate, InvoiceId, Number, ToDate

### Community 196 - "IReportRepository.GetExpenseTotalsByCategoryAsync"
Cohesion: 0.33
Nodes (4): ExpenseByCategory, Amount, Category, TruckId

### Community 199 - "DeleteIncidentCommand"
Cohesion: 0.33
Nodes (4): DeleteIncidentCommand, Id, DeleteIncidentValidator, Application.Incidents.Delete

### Community 203 - "GetMaintenanceByIdHandler"
Cohesion: 0.29
Nodes (4): GetMaintenanceByIdHandler, GetMaintenanceByIdQuery, Id, GetMaintenanceByIdValidator

### Community 204 - "DeleteWorksitePriceCommand"
Cohesion: 0.50
Nodes (3): DeleteWorksitePriceCommand, Id, DeleteWorksitePriceValidator

### Community 205 - "DeleteTruckTireCommand"
Cohesion: 0.25
Nodes (4): DeleteTruckTireCommand, Id, DeleteTruckTireValidator, Application.TruckTires.Delete

### Community 206 - "GetTruckTireByIdHandler"
Cohesion: 0.29
Nodes (4): GetTruckTireByIdHandler, GetTruckTireByIdQuery, Id, GetTruckTireByIdValidator

### Community 207 - "LogoutAllCommand"
Cohesion: 0.32
Nodes (4): LogoutAllCommand, CurrentUserId, LogoutAllHandler, Application.Users.LogoutAll

### Community 218 - "UserRoleRepository"
Cohesion: 0.18
Nodes (4): DeleteRoleCommand, Id, DeleteRoleValidator, UserRoleRepository

### Community 219 - "GetAllAccountPayableQuery"
Cohesion: 0.33
Nodes (5): GetAllAccountPayableHandler, GetAllAccountPayableQuery, ExpenseId, TruckId, WorksiteId

### Community 220 - "CreateDocumentExpirationCommand"
Cohesion: 0.50
Nodes (4): CreateDocumentExpirationCommand, Document, ExpirationDate, TruckId

## Knowledge Gaps
- **1204 isolated node(s):** `CurrentUserId`, `Q`, `RootPath`, `Id`, `Content` (+1199 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1668 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **50 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationDbContext` connect `ApplicationDbContext` to `BillingStatementWorksite`, `UserRole`, `ITruckScheduledMaintenanceRepository`, `Truck`, `ITripRepository`, `IInvoiceRepository.GetInvoiceByIdAsync`, `User`, `IMaintenanceRepository`, `PanelImporter.RunAsync`, `Program.cs`, `IClientRepository`, `IClientRepository.GetClientByIdAsync`, `Expense`, `IAccountPayableRepository`, `MonthlyOperation`, `DocumentExpirationRepository`, `TruckTireRepository`, `WorksiteRepository`, `IBillingStatementRepository.GetBillingStatementByIdAsync`, `IWorksitePriceRepository`, `Company`, `Role`, `UserRoleRepository`, `RolePermission`, `Incident`, `PageDTO`?**
  _High betweenness centrality (0.032) - this node is a cross-community bridge._
- **What connects `CurrentUserId`, `Q`, `RootPath` to the rest of the system?**
  _1204 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EntityTypeBuilder` be split into smaller, more focused modules?**
  _Cohesion score 0.11904761904761904 - nodes in this community are weakly interconnected._
- **Why does `CreateTruckCommand` connect `CreateTruckCommand` to `Domain.Trucks`, `IRequest`, `AbstractValidator`, `DateOnly`, `TruckDTO`?**
  _High betweenness centrality (0.028) - this node is a cross-community bridge._
- **Should `AttachInvoicePdfCommand` be split into smaller, more focused modules?**
  _Cohesion score 0.09659090909090909 - nodes in this community are weakly interconnected._
- **Why does `User` connect `User` to `ApplicationDbContext`, `LoginHandler.Handle`, `CreateUserHandler`, `UserConfiguration.cs`, `Task`, `TokenService.cs`?**
  _High betweenness centrality (0.027) - this node is a cross-community bridge._
- **Should `Domain.BillingStatements` be split into smaller, more focused modules?**
  _Cohesion score 0.08912655971479501 - nodes in this community are weakly interconnected._