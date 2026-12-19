IF DB_ID(N'PurchaseManagementDB') IS NULL
    CREATE DATABASE PurchaseManagementDB;
GO
USE PurchaseManagementDB;
GO

IF OBJECT_ID('dbo.tblCategory','U') IS NULL
CREATE TABLE dbo.tblCategory (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);
GO
IF OBJECT_ID('dbo.tblSupplier','U') IS NULL
CREATE TABLE dbo.tblSupplier (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(150) NOT NULL,
    ContactPerson NVARCHAR(100) NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL,
    Address NVARCHAR(250) NULL
);
GO
IF OBJECT_ID('dbo.tblProduct','U') IS NULL
CREATE TABLE dbo.tblProduct (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL,
    CategoryID INT NULL,
    SupplierID INT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    StockQuantity INT NOT NULL DEFAULT 0,
    ReorderLevel INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryID) REFERENCES dbo.tblCategory(CategoryID),
    CONSTRAINT FK_Product_Supplier FOREIGN KEY (SupplierID) REFERENCES dbo.tblSupplier(SupplierID)
);
GO
IF OBJECT_ID('dbo.tblUser','U') IS NULL
CREATE TABLE dbo.tblUser (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Username NVARCHAR(60) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    UserRole NVARCHAR(40) NOT NULL DEFAULT 'Staff'
);
GO
IF OBJECT_ID('dbo.tblPurchase','U') IS NULL
CREATE TABLE dbo.tblPurchase (
    PurchaseID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierID INT NULL,
    PurchaseDate DATE NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(40) NOT NULL DEFAULT 'Pending',
    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    Remarks NVARCHAR(250) NULL,
    CONSTRAINT FK_Purchase_Supplier FOREIGN KEY (SupplierID) REFERENCES dbo.tblSupplier(SupplierID)
);
GO
IF OBJECT_ID('dbo.tblPurchaseDetail','U') IS NULL
CREATE TABLE dbo.tblPurchaseDetail (
    PurchaseDetailID INT IDENTITY(1,1) PRIMARY KEY,
    PurchaseID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    Subtotal AS (Quantity * UnitPrice) PERSISTED,
    CONSTRAINT FK_PurchaseDetail_Purchase FOREIGN KEY (PurchaseID) REFERENCES dbo.tblPurchase(PurchaseID),
    CONSTRAINT FK_PurchaseDetail_Product FOREIGN KEY (ProductID) REFERENCES dbo.tblProduct(ProductID)
);
GO
IF OBJECT_ID('dbo.tblDelivery','U') IS NULL
CREATE TABLE dbo.tblDelivery (
    DeliveryID INT IDENTITY(1,1) PRIMARY KEY,
    PurchaseID INT NULL,
    DeliveryDate DATE NOT NULL DEFAULT GETDATE(),
    DeliveryStatus NVARCHAR(40) NOT NULL DEFAULT 'Pending',
    ReceivedBy NVARCHAR(120) NULL,
    Remarks NVARCHAR(250) NULL,
    CONSTRAINT FK_Delivery_Purchase FOREIGN KEY (PurchaseID) REFERENCES dbo.tblPurchase(PurchaseID)
);
GO
IF OBJECT_ID('dbo.tblDeliveryDetail','U') IS NULL
CREATE TABLE dbo.tblDeliveryDetail (
    DeliveryDetailID INT IDENTITY(1,1) PRIMARY KEY,
    DeliveryID INT NOT NULL,
    ProductID INT NOT NULL,
    QuantityReceived INT NOT NULL DEFAULT 1,
    Remarks NVARCHAR(250) NULL,
    CONSTRAINT FK_DeliveryDetail_Delivery FOREIGN KEY (DeliveryID) REFERENCES dbo.tblDelivery(DeliveryID),
    CONSTRAINT FK_DeliveryDetail_Product FOREIGN KEY (ProductID) REFERENCES dbo.tblProduct(ProductID)
);
GO

PRINT 'PurchaseManagementDB setup script completed. Review existing table structures before using the application.';
