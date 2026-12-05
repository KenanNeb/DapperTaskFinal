-- Creates the Catalog database and the Products table used by DapperTask.
IF DB_ID(N'Catalog') IS NULL
    CREATE DATABASE Catalog;
GO
USE Catalog;
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products
(
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100)  NOT NULL,
    OrignCountry NVARCHAR(100)  NOT NULL,
    Cost         DECIMAL(18, 2) NOT NULL CHECK (Cost >= 0)
);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
INSERT INTO dbo.Products (Name, OrignCountry, Cost) VALUES
    (N'Apple',  N'Azerbaijan', 1.50),
    (N'Tea',    N'Sri Lanka',  4.20),
    (N'Cheese', N'France',     9.90);
GO
