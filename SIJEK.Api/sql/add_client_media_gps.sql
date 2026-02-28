-- Add media + GPS fields for client registration
-- Run this once on the SIJEK database.

IF COL_LENGTH('Clients', 'ProfilePhotoDataUrl') IS NULL
BEGIN
    ALTER TABLE [Clients]
    ADD [ProfilePhotoDataUrl] nvarchar(max) NULL;
END
GO

IF COL_LENGTH('Clients', 'IdPhotoDataUrl') IS NULL
BEGIN
    ALTER TABLE [Clients]
    ADD [IdPhotoDataUrl] nvarchar(max) NULL;
END
GO

IF COL_LENGTH('Clients', 'GpsLatitude') IS NULL
BEGIN
    ALTER TABLE [Clients]
    ADD [GpsLatitude] decimal(10,7) NULL;
END
GO

IF COL_LENGTH('Clients', 'GpsLongitude') IS NULL
BEGIN
    ALTER TABLE [Clients]
    ADD [GpsLongitude] decimal(10,7) NULL;
END
GO
