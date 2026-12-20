/*
    Contacts Manager
    Creates the ContactsDB database: tables, stored procedures and the list of countries.
*/
IF DB_ID('ContactsDB') IS NULL
    CREATE DATABASE ContactsDB;
GO
USE ContactsDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Stop if the database already has its tables.
IF OBJECT_ID('dbo.Contacts', 'U') IS NOT NULL
BEGIN
    RAISERROR ('The ContactsDB database already has its tables.', 16, 1);
    SET NOEXEC ON;
END;
GO

/* =========================================================
   1) TABLES
   ========================================================= */

CREATE TABLE dbo.Countries
(
    CountryID INT IDENTITY(1, 1) NOT NULL,
    CountryName NVARCHAR(50) NULL,
    CONSTRAINT PK_Countries PRIMARY KEY (CountryID)
);
GO

CREATE TABLE dbo.Contacts
(
    ContactID INT IDENTITY(1, 1) NOT NULL,
    FirstName NVARCHAR(50) NULL,
    LastName NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(200) NULL,
    CountryID INT NULL,
    CONSTRAINT PK_Contacts PRIMARY KEY (ContactID),
    CONSTRAINT FK_Contacts_Countries FOREIGN KEY (CountryID) REFERENCES dbo.Countries (CountryID)
);
GO

/* =========================================================
   2) STARTING DATA
   ========================================================= */

INSERT INTO dbo.Countries (CountryName)
VALUES
    (N'United States'),
    (N'United Kingdom'),
    (N'Canada'),
    (N'Australia'),
    (N'Germany');
GO

/* =========================================================
   3) STORED PROCEDURES
   ========================================================= */
GO

CREATE PROCEDURE dbo.sp_Countries_GetAll
AS
BEGIN
    SELECT CountryID, CountryName
    FROM dbo.Countries
    ORDER BY CountryName;
END;
GO

CREATE PROCEDURE dbo.sp_Contacts_GetAll
AS
BEGIN
    SELECT ContactID, FirstName, LastName, Email, Phone, Address, CountryID
    FROM dbo.Contacts
    ORDER BY ContactID DESC;
END;
GO

CREATE PROCEDURE dbo.sp_Contacts_GetById
    @ContactID INT
AS
BEGIN
    SELECT ContactID, FirstName, LastName, Email, Phone, Address, CountryID
    FROM dbo.Contacts
    WHERE ContactID = @ContactID;
END;
GO

CREATE PROCEDURE dbo.sp_Contacts_Create
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(100) = NULL,
    @Phone NVARCHAR(20) = NULL,
    @Address NVARCHAR(200) = NULL,
    @CountryID INT
AS
BEGIN
    INSERT INTO dbo.Contacts
        (FirstName, LastName, Email, Phone, Address, CountryID)
    VALUES
        (@FirstName, @LastName, @Email, @Phone, @Address, @CountryID);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END;
GO

CREATE PROCEDURE dbo.sp_Contacts_Update
    @ContactID INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(100) = NULL,
    @Phone NVARCHAR(20) = NULL,
    @Address NVARCHAR(200) = NULL,
    @CountryID INT
AS
BEGIN
    UPDATE dbo.Contacts
    SET FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Phone = @Phone,
        Address = @Address,
        CountryID = @CountryID
    WHERE ContactID = @ContactID;
END;
GO

CREATE PROCEDURE dbo.sp_Contacts_Delete
    @ContactID INT
AS
BEGIN
    DELETE FROM dbo.Contacts
    WHERE ContactID = @ContactID;
END;
GO

SET NOEXEC OFF;
GO
