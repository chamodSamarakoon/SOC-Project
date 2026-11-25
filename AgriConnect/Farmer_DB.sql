 CREATE DATABASE Farmer_DB;
GO
USE Farmer_DB;
GO
CREATE TABLE Farmer (
    FarmerID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    NIC NVARCHAR(20),
    Phone NVARCHAR(20),
    Address NVARCHAR(200)
);
GO
CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    FarmerID INT,
    Crop NVARCHAR(100),
    Quantity DECIMAL(10,2),
    OrderDate DATE,
    FOREIGN KEY (FarmerID) REFERENCES Farmer(FarmerID)
);
GO
CREATE TABLE Supply_req (
    ReqID INT PRIMARY KEY IDENTITY(1,1),
    FarmerID INT,
    Item NVARCHAR(100),
    Quantity DECIMAL(10,2),
    Status NVARCHAR(50),
    FOREIGN KEY (FarmerID) REFERENCES Farmer(FarmerID)
);
GO

CREATE DATABASE Supplier_DB;
GO
USE Supplier_DB;
GO
CREATE TABLE Supplier (
    SupplierID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Phone NVARCHAR(20),
    Address NVARCHAR(200)
);
GO
CREATE TABLE Quotation (
    QuotationID INT PRIMARY KEY IDENTITY(1,1),
    SupplierID INT,
    Item NVARCHAR(100),
    Price DECIMAL(10,2),
    QuotationDate DATE,
    FOREIGN KEY (SupplierID) REFERENCES Supplier(SupplierID)
);
GO

CREATE DATABASE Officer_DB;
GO
USE Officer_DB;
GO
CREATE TABLE Officer (
    OfficerID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    NIC NVARCHAR(20),
    Phone NVARCHAR(20),
    Position NVARCHAR(100)
);
GO

CREATE DATABASE Admin_DB;
GO
USE Admin_DB;
GO
CREATE TABLE Admin (
    AdminID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50),
    Password NVARCHAR(50),
    Name NVARCHAR(100)
);
GO
