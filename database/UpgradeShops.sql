USE PharmacyManagement;
GO
IF DB_NAME() <> N'PharmacyManagement'
    THROW 50001, 'Select PharmacyManagement first.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
-- Preserve legacy records without assigning them to an arbitrary seller.
IF COL_LENGTH('dbo.Medicines','ownerId') IS NULL
    ALTER TABLE dbo.Medicines ADD ownerId NVARCHAR(32) NULL REFERENCES dbo.Users(staffId);
IF COL_LENGTH('dbo.Medicines','category') IS NULL
    ALTER TABLE dbo.Medicines ADD category NVARCHAR(50) NOT NULL DEFAULT N'General';
IF COL_LENGTH('dbo.Medicines','stock') IS NULL
    ALTER TABLE dbo.Medicines ADD stock INT NOT NULL DEFAULT 0 CHECK (stock >= 0);
IF COL_LENGTH('dbo.Medicines','minimumStock') IS NULL
    ALTER TABLE dbo.Medicines ADD minimumStock INT NOT NULL DEFAULT 5 CHECK (minimumStock >= 0);
IF COL_LENGTH('dbo.Medicines','archived') IS NULL
    ALTER TABLE dbo.Medicines ADD archived BIT NOT NULL DEFAULT 0;
IF COL_LENGTH('dbo.Medicines','revision') IS NULL
    ALTER TABLE dbo.Medicines ADD revision ROWVERSION;
IF COL_LENGTH('dbo.Orders','ownerId') IS NULL
    ALTER TABLE dbo.Orders ADD ownerId NVARCHAR(32) NULL REFERENCES dbo.Users(staffId);
IF COL_LENGTH('dbo.Orders','placedUtc') IS NULL
    ALTER TABLE dbo.Orders ADD placedUtc DATETIME2(0) NULL;
IF COL_LENGTH('dbo.OrderDetails','unitPrice') IS NULL
    ALTER TABLE dbo.OrderDetails ADD unitPrice DECIMAL(18,2) NULL;
IF COL_LENGTH('dbo.OrderDetails','medicineName') IS NULL
    ALTER TABLE dbo.OrderDetails ADD medicineName NVARCHAR(100) NULL;


COMMIT;
