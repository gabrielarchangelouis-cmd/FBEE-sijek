IF OBJECT_ID('dbo.Investors', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Investors](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Code] NVARCHAR(64) NOT NULL,
        [FullName] NVARCHAR(180) NOT NULL,
        [InitialCapital] DECIMAL(18,2) NOT NULL CONSTRAINT [DF_Investors_InitialCapital] DEFAULT(0),
        [InitialInvestmentDate] DATETIME2 NULL,
        [ShareCount] INT NOT NULL CONSTRAINT [DF_Investors_ShareCount] DEFAULT(1),
        [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Investors_CreatedAt] DEFAULT(SYSUTCDATETIME())
    );
    CREATE UNIQUE INDEX [IX_Investors_Code] ON [dbo].[Investors]([Code]);
END
GO

IF OBJECT_ID('dbo.InvestorMovements', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InvestorMovements](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [InvestorId] INT NOT NULL,
        [MovementType] NVARCHAR(32) NOT NULL,
        [Amount] DECIMAL(18,2) NOT NULL,
        [MovementDate] DATETIME2 NOT NULL,
        [Notes] NVARCHAR(256) NULL,
        [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_InvestorMovements_CreatedAt] DEFAULT(SYSUTCDATETIME()),
        CONSTRAINT [FK_InvestorMovements_Investors_InvestorId]
            FOREIGN KEY([InvestorId]) REFERENCES [dbo].[Investors]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_InvestorMovements_InvestorId] ON [dbo].[InvestorMovements]([InvestorId]);
END
GO

