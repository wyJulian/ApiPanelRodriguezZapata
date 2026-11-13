IF DB_ID('PanelRodriguezZapata') IS NULL CREATE DATABASE PanelRodriguezZapata;
GO
USE PanelRodriguezZapata;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF SCHEMA_ID('Catalog') IS NULL EXEC('CREATE SCHEMA Catalog');
GO

IF SCHEMA_ID('Fleet') IS NULL EXEC('CREATE SCHEMA Fleet');
GO

IF SCHEMA_ID('Operations') IS NULL EXEC('CREATE SCHEMA Operations');
GO

IF SCHEMA_ID('Finance') IS NULL EXEC('CREATE SCHEMA Finance');
GO

IF SCHEMA_ID('Accounts') IS NULL EXEC('CREATE SCHEMA Accounts');
GO

IF OBJECT_ID('Catalog.Company', 'U') IS NULL
CREATE TABLE [Catalog].[Company] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Company] PRIMARY KEY,
    [Name] nvarchar(200) NOT NULL,
    [TaxId] nvarchar(30) NULL,
    [Address] nvarchar(200) NULL,
    [City] nvarchar(100) NULL,
    [Phones] nvarchar(100) NULL,
    [Email] nvarchar(150) NULL,
    [Logo] nvarchar(max) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Company_LegacyId] ON [Catalog].[Company] ([LegacyId]);
GO

IF OBJECT_ID('Catalog.Client', 'U') IS NULL
CREATE TABLE [Catalog].[Client] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Client] PRIMARY KEY,
    [Name] nvarchar(150) NOT NULL,
    [TaxId] nvarchar(30) NULL,
    [Phone] nvarchar(30) NULL,
    [Email] nvarchar(150) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE UNIQUE INDEX [UX_Client_Name] ON [Catalog].[Client] ([Name]);
CREATE INDEX [IX_Client_LegacyId] ON [Catalog].[Client] ([LegacyId]);
GO

IF OBJECT_ID('Catalog.Worksite', 'U') IS NULL
CREATE TABLE [Catalog].[Worksite] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Worksite] PRIMARY KEY,
    [ClientId] int NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [Location] nvarchar(200) NULL,
    [Contact] nvarchar(150) NULL,
    [Phone] nvarchar(30) NULL,
    [Email] nvarchar(150) NULL,
    [Status] nvarchar(20) NOT NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Worksite_ClientId] ON [Catalog].[Worksite] ([ClientId]);
CREATE INDEX [IX_Worksite_LegacyId] ON [Catalog].[Worksite] ([LegacyId]);
GO

IF OBJECT_ID('Catalog.WorksitePrice', 'U') IS NULL
CREATE TABLE [Catalog].[WorksitePrice] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_WorksitePrice] PRIMARY KEY,
    [WorksiteId] int NOT NULL,
    [Material] nvarchar(100) NOT NULL,
    [PricePerM3] decimal(18,2) NOT NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_WorksitePrice_WorksiteId] ON [Catalog].[WorksitePrice] ([WorksiteId]);
CREATE UNIQUE INDEX [UX_WorksitePrice_WorksiteId_Material] ON [Catalog].[WorksitePrice] ([WorksiteId], [Material]);
CREATE INDEX [IX_WorksitePrice_LegacyId] ON [Catalog].[WorksitePrice] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.Truck', 'U') IS NULL
CREATE TABLE [Fleet].[Truck] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Truck] PRIMARY KEY,
    [LicensePlate] nvarchar(10) NOT NULL,
    [BedCapacityM3] decimal(9,2) NOT NULL,
    [IsActive] bit NOT NULL,
    [Brand] nvarchar(50) NULL,
    [Line] nvarchar(50) NULL,
    [Model] nvarchar(50) NULL,
    [Color] nvarchar(50) NULL,
    [ServiceType] nvarchar(50) NULL,
    [FuelType] nvarchar(30) NULL,
    [Axles] nvarchar(10) NULL,
    [PayloadTons] decimal(9,2) NULL,
    [Engine] nvarchar(50) NULL,
    [Chassis] nvarchar(50) NULL,
    [SerialNumber] nvarchar(50) NULL,
    [EngineDisplacement] nvarchar(30) NULL,
    [TransitLicense] nvarchar(50) NULL,
    [Gps] nvarchar(50) NULL,
    [Owner] nvarchar(150) NULL,
    [OwnerIdNumber] nvarchar(30) NULL,
    [AffiliatedCompany] nvarchar(150) NULL,
    [OwnerPhone] nvarchar(30) NULL,
    [CurrentKm] int NULL,
    [TiresCheckedDate] date NULL,
    [DriverName] nvarchar(150) NULL,
    [DriverIdNumber] nvarchar(30) NULL,
    [DriverLicense] nvarchar(30) NULL,
    [DriverLicenseCategory] nvarchar(10) NULL,
    [DriverPhone] nvarchar(30) NULL,
    [DriverEmergencyContact] nvarchar(30) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE UNIQUE INDEX [UX_Truck_LicensePlate] ON [Fleet].[Truck] ([LicensePlate]);
CREATE INDEX [IX_Truck_LegacyId] ON [Fleet].[Truck] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.TruckScheduledMaintenance', 'U') IS NULL
CREATE TABLE [Fleet].[TruckScheduledMaintenance] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_TruckScheduledMaintenance] PRIMARY KEY,
    [TruckId] int NOT NULL,
    [Activity] nvarchar(150) NOT NULL,
    [IntervalKm] int NULL,
    [LastKm] int NULL,
    [NextKm] int NULL,
    [Date] date NULL,
    [Notes] nvarchar(500) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_TruckScheduledMaintenance_TruckId] ON [Fleet].[TruckScheduledMaintenance] ([TruckId]);
CREATE INDEX [IX_TruckScheduledMaintenance_LegacyId] ON [Fleet].[TruckScheduledMaintenance] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.TruckTire', 'U') IS NULL
CREATE TABLE [Fleet].[TruckTire] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_TruckTire] PRIMARY KEY,
    [TruckId] int NOT NULL,
    [Position] nvarchar(20) NOT NULL,
    [Brand] nvarchar(100) NULL,
    [TreadDepthMm] decimal(6,1) NULL,
    [PressurePsi] int NULL,
    [Condition] nvarchar(1) NULL,
    [Notes] nvarchar(300) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_TruckTire_TruckId] ON [Fleet].[TruckTire] ([TruckId]);
CREATE INDEX [IX_TruckTire_LegacyId] ON [Fleet].[TruckTire] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.MonthlyOperation', 'U') IS NULL
CREATE TABLE [Fleet].[MonthlyOperation] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_MonthlyOperation] PRIMARY KEY,
    [TruckId] int NOT NULL,
    [Month] date NOT NULL,
    [StartKm] int NULL,
    [EndKm] int NULL,
    [Gallons] decimal(9,2) NULL,
    [Days] int NULL,
    [Hours] decimal(9,2) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_MonthlyOperation_TruckId] ON [Fleet].[MonthlyOperation] ([TruckId]);
CREATE UNIQUE INDEX [UX_MonthlyOperation_TruckId_Month] ON [Fleet].[MonthlyOperation] ([TruckId], [Month]);
CREATE INDEX [IX_MonthlyOperation_LegacyId] ON [Fleet].[MonthlyOperation] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.Maintenance', 'U') IS NULL
CREATE TABLE [Fleet].[Maintenance] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Maintenance] PRIMARY KEY,
    [TruckId] int NOT NULL,
    [Date] date NOT NULL,
    [Km] int NULL,
    [Type] nvarchar(1) NOT NULL,
    [System] nvarchar(100) NULL,
    [Description] nvarchar(500) NOT NULL,
    [Parts] nvarchar(500) NULL,
    [Workshop] nvarchar(150) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [ScheduledActivity] nvarchar(150) NULL,
    [ExpenseId] int NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Maintenance_TruckId] ON [Fleet].[Maintenance] ([TruckId]);
CREATE INDEX [IX_Maintenance_ExpenseId] ON [Fleet].[Maintenance] ([ExpenseId]);
CREATE INDEX [IX_Maintenance_LegacyId] ON [Fleet].[Maintenance] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.Incident', 'U') IS NULL
CREATE TABLE [Fleet].[Incident] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Incident] PRIMARY KEY,
    [TruckId] int NOT NULL,
    [Date] date NOT NULL,
    [Text] nvarchar(1000) NOT NULL,
    [ReportedBy] nvarchar(100) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Incident_TruckId] ON [Fleet].[Incident] ([TruckId]);
CREATE INDEX [IX_Incident_LegacyId] ON [Fleet].[Incident] ([LegacyId]);
GO

IF OBJECT_ID('Fleet.DocumentExpiration', 'U') IS NULL
CREATE TABLE [Fleet].[DocumentExpiration] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_DocumentExpiration] PRIMARY KEY,
    [TruckId] int NOT NULL,
    [Document] nvarchar(100) NOT NULL,
    [ExpirationDate] date NOT NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_DocumentExpiration_TruckId] ON [Fleet].[DocumentExpiration] ([TruckId]);
CREATE INDEX [IX_DocumentExpiration_LegacyId] ON [Fleet].[DocumentExpiration] ([LegacyId]);
GO

IF OBJECT_ID('Operations.Trip', 'U') IS NULL
CREATE TABLE [Operations].[Trip] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Trip] PRIMARY KEY,
    [Date] date NOT NULL,
    [TruckId] int NOT NULL,
    [ClientId] int NOT NULL,
    [WorksiteId] int NULL,
    [BillingStatementId] int NULL,
    [InvoiceId] int NULL,
    [Type] nvarchar(20) NOT NULL,
    [ReceiptNumber] nvarchar(50) NULL,
    [DispatchNote] nvarchar(50) NULL,
    [Material] nvarchar(100) NOT NULL,
    [VolumeM3] decimal(9,2) NOT NULL,
    [PricePerM3] decimal(18,2) NOT NULL,
    [IsManualPrice] bit NOT NULL,
    [Total] AS (CAST(ROUND([VolumeM3] * [PricePerM3], 0) AS decimal(18,2))) PERSISTED,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Trip_TruckId] ON [Operations].[Trip] ([TruckId]);
CREATE INDEX [IX_Trip_ClientId] ON [Operations].[Trip] ([ClientId]);
CREATE INDEX [IX_Trip_WorksiteId] ON [Operations].[Trip] ([WorksiteId]);
CREATE INDEX [IX_Trip_BillingStatementId] ON [Operations].[Trip] ([BillingStatementId]);
CREATE INDEX [IX_Trip_InvoiceId] ON [Operations].[Trip] ([InvoiceId]);
CREATE INDEX [IX_Trip_LegacyId] ON [Operations].[Trip] ([LegacyId]);
GO

IF OBJECT_ID('Operations.BillingStatement', 'U') IS NULL
CREATE TABLE [Operations].[BillingStatement] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_BillingStatement] PRIMARY KEY,
    [Number] int NOT NULL,
    [ClientId] int NOT NULL,
    [Date] date NOT NULL,
    [InvoiceId] int NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_BillingStatement_ClientId] ON [Operations].[BillingStatement] ([ClientId]);
CREATE INDEX [IX_BillingStatement_InvoiceId] ON [Operations].[BillingStatement] ([InvoiceId]);
CREATE UNIQUE INDEX [UX_BillingStatement_ClientId_Number] ON [Operations].[BillingStatement] ([ClientId], [Number]);
CREATE INDEX [IX_BillingStatement_LegacyId] ON [Operations].[BillingStatement] ([LegacyId]);
GO

IF OBJECT_ID('Operations.BillingStatementWorksite', 'U') IS NULL
CREATE TABLE [Operations].[BillingStatementWorksite] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_BillingStatementWorksite] PRIMARY KEY,
    [BillingStatementId] int NOT NULL,
    [WorksiteId] int NOT NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_BillingStatementWorksite_BillingStatementId] ON [Operations].[BillingStatementWorksite] ([BillingStatementId]);
CREATE INDEX [IX_BillingStatementWorksite_WorksiteId] ON [Operations].[BillingStatementWorksite] ([WorksiteId]);
CREATE INDEX [IX_BillingStatementWorksite_LegacyId] ON [Operations].[BillingStatementWorksite] ([LegacyId]);
GO

IF OBJECT_ID('Finance.Invoice', 'U') IS NULL
CREATE TABLE [Finance].[Invoice] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Invoice] PRIMARY KEY,
    [Number] nvarchar(30) NOT NULL,
    [ClientId] int NOT NULL,
    [IssueDate] date NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [PaidDate] date NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Invoice_ClientId] ON [Finance].[Invoice] ([ClientId]);
CREATE UNIQUE INDEX [UX_Invoice_Number] ON [Finance].[Invoice] ([Number]);
CREATE INDEX [IX_Invoice_LegacyId] ON [Finance].[Invoice] ([LegacyId]);
GO

IF OBJECT_ID('Finance.InvoicePayment', 'U') IS NULL
CREATE TABLE [Finance].[InvoicePayment] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_InvoicePayment] PRIMARY KEY,
    [InvoiceId] int NOT NULL,
    [Date] date NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Note] nvarchar(300) NULL,
    [RecordedBy] nvarchar(100) NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_InvoicePayment_InvoiceId] ON [Finance].[InvoicePayment] ([InvoiceId]);
CREATE INDEX [IX_InvoicePayment_LegacyId] ON [Finance].[InvoicePayment] ([LegacyId]);
GO

IF OBJECT_ID('Finance.Expense', 'U') IS NULL
CREATE TABLE [Finance].[Expense] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Expense] PRIMARY KEY,
    [Date] date NOT NULL,
    [TruckId] int NULL,
    [Category] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [Supplier] nvarchar(150) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [WorksiteId] int NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_Expense_TruckId] ON [Finance].[Expense] ([TruckId]);
CREATE INDEX [IX_Expense_WorksiteId] ON [Finance].[Expense] ([WorksiteId]);
CREATE INDEX [IX_Expense_LegacyId] ON [Finance].[Expense] ([LegacyId]);
GO

IF OBJECT_ID('Finance.AccountPayable', 'U') IS NULL
CREATE TABLE [Finance].[AccountPayable] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_AccountPayable] PRIMARY KEY,
    [Date] date NOT NULL,
    [TruckId] int NULL,
    [Category] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [Supplier] nvarchar(150) NOT NULL,
    [SupplierInvoice] nvarchar(50) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [TermDays] int NULL,
    [Status] nvarchar(20) NOT NULL,
    [PaidDate] date NULL,
    [ExpenseId] int NULL,
    [WorksiteId] int NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_AccountPayable_TruckId] ON [Finance].[AccountPayable] ([TruckId]);
CREATE INDEX [IX_AccountPayable_ExpenseId] ON [Finance].[AccountPayable] ([ExpenseId]);
CREATE INDEX [IX_AccountPayable_WorksiteId] ON [Finance].[AccountPayable] ([WorksiteId]);
CREATE INDEX [IX_AccountPayable_LegacyId] ON [Finance].[AccountPayable] ([LegacyId]);
GO

IF OBJECT_ID('Finance.AccountPayablePayment', 'U') IS NULL
CREATE TABLE [Finance].[AccountPayablePayment] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_AccountPayablePayment] PRIMARY KEY,
    [AccountPayableId] int NOT NULL,
    [ExpenseId] int NOT NULL,
    [Date] date NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE INDEX [IX_AccountPayablePayment_AccountPayableId] ON [Finance].[AccountPayablePayment] ([AccountPayableId]);
CREATE INDEX [IX_AccountPayablePayment_ExpenseId] ON [Finance].[AccountPayablePayment] ([ExpenseId]);
GO

IF OBJECT_ID('Accounts.User', 'U') IS NULL
CREATE TABLE [Accounts].[User] (
    [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_User] PRIMARY KEY,
    [Email] nvarchar(150) NOT NULL,
    [EmailConfirmed] bit NOT NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [MiddleName] nvarchar(100) NULL,
    [LastName] nvarchar(100) NOT NULL,
    [SecondLastName] nvarchar(100) NULL,
    [PhoneNumber] nvarchar(30) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [Role] nvarchar(20) NOT NULL,
    [PasswordHash] nvarchar(500) NOT NULL,
    [IsActive] bit NOT NULL,
    [FailedLoginAttempts] int NOT NULL,
    [LockoutEnd] datetime2 NULL,
    [TokenVersion] int NOT NULL,
    [RecoveryCodeHash] nvarchar(500) NULL,
    [LastLoginDate] datetime2 NULL,
    [LegacyId] nvarchar(20) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL
);
GO

CREATE UNIQUE INDEX [UX_User_Email] ON [Accounts].[User] ([Email]);
CREATE INDEX [IX_User_LegacyId] ON [Accounts].[User] ([LegacyId]);
GO
