CREATE DATABASE Farmer_DB;
GO
USE Farmer_DB;
GO

CREATE TABLE Farmer (
    Farmer_ID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    NIC VARCHAR(20),
    Phone VARCHAR(15),
    Address NVARCHAR(200),
    Village NVARCHAR(100),
    District NVARCHAR(100)
);
GO

INSERT INTO Farmer (Name, NIC, Phone, Address, Village, District)
VALUES ('Kamala', '123456789V', '0771234567', 'Digana', 'Digana', 'Kandy');
GO
