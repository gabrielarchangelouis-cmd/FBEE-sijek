-- Link client accounts to client code for auto dashboard loading.
-- Run once on the SIJEK database.

IF COL_LENGTH('AspNetUsers', 'ClientCode') IS NULL
BEGIN
    ALTER TABLE [AspNetUsers]
    ADD [ClientCode] nvarchar(64) NULL;
END
GO
