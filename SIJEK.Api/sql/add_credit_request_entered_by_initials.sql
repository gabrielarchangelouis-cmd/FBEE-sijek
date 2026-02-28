-- Keep agent initials on each credit record for reports (Admin/Sekrete).
-- Run once on the SIJEK database.

IF COL_LENGTH('CreditRequests', 'EnteredByInitials') IS NULL
BEGIN
    ALTER TABLE [CreditRequests]
    ADD [EnteredByInitials] nvarchar(16) NULL;
END
GO
