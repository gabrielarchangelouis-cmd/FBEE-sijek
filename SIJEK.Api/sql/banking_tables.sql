-- ============================================
-- Banking System Tables for SIJEK
-- ============================================

-- Branches Table
IF OBJECT_ID('dbo.Branches', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Branches](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Code] NVARCHAR(32) NOT NULL,
        [Name] NVARCHAR(180) NOT NULL,
        [Address] NVARCHAR(256) NULL,
        [City] NVARCHAR(64) NULL,
        [Region] NVARCHAR(64) NULL,
        [Country] NVARCHAR(64) NULL DEFAULT N'Ayiti',
        [Phone] NVARCHAR(32) NULL,
        [Email] NVARCHAR(128) NULL,
        [SWIFTCode] NVARCHAR(16) NULL,
        [ParentBranchId] INT NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [HasATM] BIT NOT NULL DEFAULT 0,
        [OpeningHours] NVARCHAR(128) NULL,
        [Latitude] DECIMAL(10,7) NULL,
        [Longitude] DECIMAL(10,7) NULL,
        [ManagerName] NVARCHAR(180) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        CONSTRAINT [FK_Branches_ParentBranch] FOREIGN KEY([ParentBranchId]) REFERENCES [dbo].[Branches]([Id])
    );
    CREATE UNIQUE INDEX [IX_Branches_Code] ON [dbo].[Branches]([Code]);
END
GO

-- Bank Accounts Table
IF OBJECT_ID('dbo.BankAccounts', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BankAccounts](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [AccountNumber] NVARCHAR(64) NOT NULL,
        [AccountType] INT NOT NULL DEFAULT 0,
        [Status] INT NOT NULL DEFAULT 0,
        [HolderName] NVARCHAR(180) NOT NULL,
        [ClientId] INT NULL,
        [UserId] NVARCHAR(128) NULL,
        [Balance] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [AvailableBalance] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [ReservedBalance] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [OverdraftLimit] DECIMAL(18,2) NULL,
        [BranchId] INT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        [LastActivityDate] DATETIME2 NULL,
        [ClosedAt] DATETIME2 NULL,
        [IBAN] NVARCHAR(48) NULL,
        [SWIFTBIC] NVARCHAR(16) NULL,
        [Notes] NVARCHAR(512) NULL,
        CONSTRAINT [FK_BankAccounts_Clients] FOREIGN KEY([ClientId]) REFERENCES [dbo].[Clients]([Id]),
        CONSTRAINT [FK_BankAccounts_Branches] FOREIGN KEY([BranchId]) REFERENCES [dbo].[Branches]([Id])
    );
    CREATE UNIQUE INDEX [IX_BankAccounts_AccountNumber] ON [dbo].[BankAccounts]([AccountNumber]);
END
GO

-- Transactions Table
IF OBJECT_ID('dbo.Transactions', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Transactions](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Reference] NVARCHAR(64) NOT NULL,
        [BankAccountId] INT NOT NULL,
        [TransactionType] INT NOT NULL,
        [Status] INT NOT NULL DEFAULT 0,
        [Amount] DECIMAL(18,2) NOT NULL,
        [BalanceBefore] DECIMAL(18,2) NOT NULL,
        [BalanceAfter] DECIMAL(18,2) NOT NULL,
        [Description] NVARCHAR(256) NULL,
        [Category] NVARCHAR(64) NULL,
        [RelatedAccountId] INT NULL,
        [BeneficiaryName] NVARCHAR(180) NULL,
        [RemitterName] NVARCHAR(180) NULL,
        [CheckReference] NVARCHAR(64) NULL,
        [Channel] NVARCHAR(32) NULL,
        [TransferId] INT NULL,
        [InitiatedByUserId] NVARCHAR(128) NULL,
        [ClientIP] NVARCHAR(32) NULL,
        [TransactionDate] DATETIME2 NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        [CompletedAt] DATETIME2 NULL,
        [FailureReason] NVARCHAR(512) NULL,
        CONSTRAINT [FK_Transactions_BankAccounts] FOREIGN KEY([BankAccountId]) REFERENCES [dbo].[BankAccounts]([Id]),
        CONSTRAINT [FK_Transactions_RelatedAccount] FOREIGN KEY([RelatedAccountId]) REFERENCES [dbo].[BankAccounts]([Id])
    );
    CREATE UNIQUE INDEX [IX_Transactions_Reference] ON [dbo].[Transactions]([Reference]);
    CREATE INDEX [IX_Transactions_BankAccountId] ON [dbo].[Transactions]([BankAccountId]);
END
GO

-- Bank Cards Table
IF OBJECT_ID('dbo.BankCards', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BankCards](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [CardNumber] NVARCHAR(64) NOT NULL,
        [MaskedCardNumber] NVARCHAR(64) NOT NULL,
        [CardType] INT NOT NULL DEFAULT 0,
        [Status] INT NOT NULL DEFAULT 0,
        [HolderName] NVARCHAR(180) NOT NULL,
        [ExpiryMonth] INT NOT NULL,
        [ExpiryYear] INT NOT NULL,
        [CVV] NVARCHAR(8) NOT NULL,
        [BankAccountId] INT NOT NULL,
        [SpendingLimit] DECIMAL(18,2) NULL,
        [WithdrawalLimit] DECIMAL(18,2) NULL,
        [DailyLimit] DECIMAL(18,2) NULL,
        [EncryptedPIN] NVARCHAR(128) NULL,
        [ATMEnabled] BIT NOT NULL DEFAULT 1,
        [POSEnabled] BIT NOT NULL DEFAULT 1,
        [OnlineEnabled] BIT NOT NULL DEFAULT 1,
        [InternationalEnabled] BIT NOT NULL DEFAULT 0,
        [ActivatedAt] DATETIME2 NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        [BlockedAt] DATETIME2 NULL,
        [BlockReason] NVARCHAR(256) NULL,
        [FailureReason] NVARCHAR(512) NULL,
        CONSTRAINT [FK_BankCards_BankAccounts] FOREIGN KEY([BankAccountId]) REFERENCES [dbo].[BankAccounts]([Id])
    );
    CREATE UNIQUE INDEX [IX_BankCards_CardNumber] ON [dbo].[BankCards]([CardNumber]);
    CREATE INDEX [IX_BankCards_BankAccountId] ON [dbo].[BankCards]([BankAccountId]);
END
GO

-- Transfers Table
IF OBJECT_ID('dbo.Transfers', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Transfers](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Reference] NVARCHAR(64) NOT NULL,
        [TransferType] INT NOT NULL DEFAULT 0,
        [Status] INT NOT NULL DEFAULT 0,
        [FromAccountId] INT NOT NULL,
        [ToAccountId] INT NOT NULL,
        [Amount] DECIMAL(18,2) NOT NULL,
        [Fee] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [TotalAmount] DECIMAL(18,2) NOT NULL,
        [FromIBAN] NVARCHAR(48) NULL,
        [ToIBAN] NVARCHAR(48) NULL,
        [BeneficiaryName] NVARCHAR(180) NOT NULL,
        [RemitterName] NVARCHAR(180) NOT NULL,
        [BeneficiaryBank] NVARCHAR(180) NULL,
        [BeneficiaryBankSWIFT] NVARCHAR(16) NULL,
        [BeneficiaryAddress] NVARCHAR(256) NULL,
        [Reason] NVARCHAR(256) NULL,
        [CheckReference] NVARCHAR(64) NULL,
        [ExternalReference] NVARCHAR(64) NULL,
        [TransferDate] DATETIME2 NOT NULL,
        [ExpectedDeliveryDate] DATETIME2 NULL,
        [CompletedAt] DATETIME2 NULL,
        [InitiatedByUserId] NVARCHAR(128) NULL,
        [BranchId] INT NULL,
        [ClientIP] NVARCHAR(32) NULL,
        [FailureReason] NVARCHAR(512) NULL,
        [ReturnReason] NVARCHAR(512) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        CONSTRAINT [FK_Transfers_FromAccount] FOREIGN KEY([FromAccountId]) REFERENCES [dbo].[BankAccounts]([Id]),
        CONSTRAINT [FK_Transfers_ToAccount] FOREIGN KEY([ToAccountId]) REFERENCES [dbo].[BankAccounts]([Id]),
        CONSTRAINT [FK_Transfers_Branches] FOREIGN KEY([BranchId]) REFERENCES [dbo].[Branches]([Id])
    );
    CREATE UNIQUE INDEX [IX_Transfers_Reference] ON [dbo].[Transfers]([Reference]);
    CREATE INDEX [IX_Transfers_FromAccountId] ON [dbo].[Transfers]([FromAccountId]);
    CREATE INDEX [IX_Transfers_ToAccountId] ON [dbo].[Transfers]([ToAccountId]);
END
GO

-- KYC Records Table
IF OBJECT_ID('dbo.KYCRecords', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[KYCRecords](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ClientId] INT NOT NULL,
        [VerificationLevel] NVARCHAR(32) NOT NULL DEFAULT N'Bas',
        [IdentityVerified] BIT NOT NULL DEFAULT 0,
        [AddressVerified] BIT NOT NULL DEFAULT 0,
        [PhoneVerified] BIT NOT NULL DEFAULT 0,
        [EmailVerified] BIT NOT NULL DEFAULT 0,
        [IdentityType] NVARCHAR(32) NULL,
        [IdentityNumber] NVARCHAR(64) NULL,
        [IdentityExpiryDate] DATETIME2 NULL,
        [IdentityPhotoUrl] NVARCHAR(512) NULL,
        [AddressProofUrl] NVARCHAR(512) NULL,
        [RiskScore] INT NULL,
        [RiskRating] NVARCHAR(32) NULL,
        [DailyTransactionLimit] DECIMAL(18,2) NULL,
        [MonthlyTransactionLimit] DECIMAL(18,2) NULL,
        [LastVerificationDate] DATETIME2 NULL,
        [NextReviewDate] DATETIME2 NULL,
        [Notes] NVARCHAR(1024) NULL,
        [VerifiedByUserId] NVARCHAR(128) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        CONSTRAINT [FK_KYCRecords_Clients] FOREIGN KEY([ClientId]) REFERENCES [dbo].[Clients]([Id])
    );
    CREATE INDEX [IX_KYCRecords_ClientId] ON [dbo].[KYCRecords]([ClientId]);
END
GO

-- AML Records Table
IF OBJECT_ID('dbo.AMLRecords', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AMLRecords](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ClientId] INT NOT NULL,
        [AlertType] NVARCHAR(64) NOT NULL,
        [RiskCategory] NVARCHAR(64) NOT NULL,
        [RiskLevel] NVARCHAR(32) NOT NULL DEFAULT N'Mwayen',
        [Description] NVARCHAR(1024) NOT NULL,
        [SuspectAmount] DECIMAL(18,2) NULL,
        [Currency] NVARCHAR(8) NULL,
        [IncidentDate] DATETIME2 NULL,
        [Status] NVARCHAR(32) NOT NULL DEFAULT N'Nouvo',
        [Resolution] NVARCHAR(512) NULL,
        [ReportedToFIU] BIT NOT NULL DEFAULT 0,
        [FIUReportDate] DATETIME2 NULL,
        [FIUReference] NVARCHAR(64) NULL,
        [CaseClosed] BIT NOT NULL DEFAULT 0,
        [ClosedAt] DATETIME2 NULL,
        [AssignedToUserId] NVARCHAR(128) NULL,
        [Notes] NVARCHAR(1024) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
        CONSTRAINT [FK_AMLRecords_Clients] FOREIGN KEY([ClientId]) REFERENCES [dbo].[Clients]([Id])
    );
    CREATE INDEX [IX_AMLRecords_ClientId] ON [dbo].[AMLRecords]([ClientId]);
END
GO

PRINT 'Banking tables created successfully!';
