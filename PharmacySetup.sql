-- Pharmacy Management System | SQL Server
-- Run the complete script in SSMS. Existing accounts and orders are preserved.
IF DB_ID(N'PharmacyManagement') IS NULL
BEGIN
    CREATE DATABASE PharmacyManagement;
END
GO

USE PharmacyManagement;
GO

IF DB_NAME() <> N'PharmacyManagement'
    THROW 50001, 'Select PharmacyManagement before running setup.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        staffId NVARCHAR(32) NOT NULL PRIMARY KEY,
        staffName NVARCHAR(100) NOT NULL,
        passwordHash NVARCHAR(200) NOT NULL,
        mobile NVARCHAR(32) NOT NULL CONSTRAINT DF_Users_mobile DEFAULT (N''),
        type NVARCHAR(32) NOT NULL,
        gender NVARCHAR(16) NOT NULL CONSTRAINT DF_Users_gender DEFAULT (N'')
    );
END

IF OBJECT_ID(N'dbo.Medicines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Medicines
    (
        medicineId NVARCHAR(32) NOT NULL PRIMARY KEY,
        medicineName NVARCHAR(100) NOT NULL,
        pricePerPiece DECIMAL(18, 2) NOT NULL
    );
END

-- Each order belongs to one user. staffName retains the name at sale time.
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        orderId NVARCHAR(32) NOT NULL PRIMARY KEY,
        staffId NVARCHAR(32) NOT NULL,
        staffName NVARCHAR(100) NOT NULL,
        sales DECIMAL(18, 2) NOT NULL,
        CONSTRAINT FK_Orders_Users FOREIGN KEY (staffId) REFERENCES dbo.Users(staffId)
    );
END

-- Order contains Medicine (many-to-many). Each pair has one quantity.
IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderDetails
    (
        orderId NVARCHAR(32) NOT NULL,
        medicineId NVARCHAR(32) NOT NULL,
        quantity INT NOT NULL,
        CONSTRAINT PK_OrderDetails PRIMARY KEY (orderId, medicineId),
        CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (orderId)
            REFERENCES dbo.Orders(orderId),
        CONSTRAINT FK_OrderDetails_Medicines FOREIGN KEY (medicineId)
            REFERENCES dbo.Medicines(medicineId),
        CONSTRAINT CK_OrderDetails_Quantity CHECK (quantity > 0)
    );
END

-- Original starter accounts
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE staffId = N'super')
BEGIN
    INSERT INTO dbo.Users (staffId, staffName, passwordHash, mobile, type, gender)
    VALUES (N'super', N'Super Admin', N'5eA5/ddNUIXd1ODqnNFtiw==:Z7dXqL+GwBYbpCc3AnExz+M0gp/ECctJE5bfEP1TXfg=', N'', N'Super Admin', N'');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE staffId = N'admin')
BEGIN
    INSERT INTO dbo.Users (staffId, staffName, passwordHash, mobile, type, gender)
    VALUES (N'admin', N'Admin', N'0S6onxr8z/zF5iL73mzr2Q==:ecHVZ4oU3YU7mKMLC+q3pT9lNyQCgsRHzlq66zmHm1o=', N'', N'Admin', N'');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE staffId = N'customer')
BEGIN
    INSERT INTO dbo.Users (staffId, staffName, passwordHash, mobile, type, gender)
    VALUES (N'customer', N'Customer', N'709jE7+3efOwDAlDv74fqw==:A+AuJBMJaCj4c/clusnCEV8xPdfKKes1DxeCf9MUu7Y=', N'', N'Customer', N'');
END

COMMIT TRANSACTION;
GO

