-- DapperRelationships database (from the lesson), with GO/USE added so it runs in one go in SSMS.
IF DB_ID(N'DapperRelationships') IS NULL
    CREATE DATABASE DapperRelationships;
GO
USE DapperRelationships;
GO

-- One to One
CREATE TABLE Countries(
Id int PRIMARY KEY IDENTITY(1,1),
Name nvarchar(50)
)

CREATE TABLE Capitals(
Id int PRIMARY KEY IDENTITY(1,1),
Name nvarchar(50),
CountryId int REFERENCES Countries(Id),
UNIQUE(CountryId)
)

INSERT INTO Countries VALUES ('Azerbaijan'), ('Turkey'), ('Norway')
INSERT INTO Capitals VALUES ('Baku', 1), ('Ankara', 2), ('Oslo', 3)

-- One to Many
CREATE TABLE Categories(
Id int PRIMARY KEY IDENTITY(1,1),
Name nvarchar(50)
)

CREATE TABLE Products(
Id int PRIMARY KEY IDENTITY(1,1),
Name nvarchar(50),
CategoryId int REFERENCES Categories(Id)
)

INSERT INTO Categories VALUES ('Phone'), ('Notebook')
INSERT INTO Products VALUES ('Samsung A51', 1), ('Mi 8', 1), ('Iphone 13', 1), ('HP', 2), ('Asus', 2)

-- Many to Many
CREATE TABLE Authors(
Id int PRIMARY KEY IDENTITY(1,1),
[Name] nvarchar(50)
)

CREATE TABLE Books(
Id int PRIMARY KEY IDENTITY(1,1),
[Name] nvarchar(50),
Price decimal
)

CREATE TABLE AuthorBook(
AuthorId int REFERENCES Authors(Id),
BookId int REFERENCES Books(Id),
CONSTRAINT PK_AuthorBook PRIMARY KEY (AuthorId, BookId)
)

INSERT INTO Authors VALUES (N'Ebdul'), (N'Nicat'), (N'Samir')
INSERT INTO Books VALUES
(N'Balıkçı ve Oğlu', 10), (N'Hayvan Çiftliği', 12), (N'Şeker Portakalı', 15),
(N'Gurur ve Önyargı', 27), (N'Camdaki Kız', 22)
INSERT INTO AuthorBook VALUES (1,1),(1,2),(2,2),(2,3),(3,4),(3,5)
GO
