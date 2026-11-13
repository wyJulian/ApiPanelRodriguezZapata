USE PanelRodriguezZapata;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
DROP TABLE IF EXISTS [Accounts].[User];
GO
DROP TABLE IF EXISTS [Security].[User];
GO
IF SCHEMA_ID('Security') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.objects WHERE schema_id = SCHEMA_ID('Security'))
    DROP SCHEMA [Security];
GO
IF SCHEMA_ID('Accounts') IS NULL EXEC('CREATE SCHEMA Accounts');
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

