-- ============================================================
-- DGOL - Schema iniziale
-- Eseguire una sola volta al primo avvio
-- ============================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'DGOL')
BEGIN
    CREATE DATABASE DGOL;
END
GO

USE DGOL;
GO

-- ── Users ─────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(100)  NOT NULL UNIQUE,
        Email        NVARCHAR(255)  NOT NULL UNIQUE,
        PasswordHash NVARCHAR(512)  NOT NULL,
        Role         NVARCHAR(50)   NOT NULL DEFAULT 'User',
        IsActive     BIT            NOT NULL DEFAULT 1,
        CreatedAt    DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt    DATETIME2      NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ── Tires ─────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tires')
BEGIN
    CREATE TABLE Tires (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        Brand         NVARCHAR(100) NOT NULL,
        Model         NVARCHAR(200) NOT NULL,
        Width         INT           NOT NULL,
        AspectRatio   INT           NOT NULL,
        RimDiameter   INT           NOT NULL,
        Season        NVARCHAR(20)  NOT NULL CHECK (Season IN ('Estate','Inverno','AllSeason')),
        SpeedIndex    NVARCHAR(5)   NOT NULL DEFAULT '',
        LoadIndex     NVARCHAR(5)   NOT NULL DEFAULT '',
        PurchasePrice DECIMAL(10,2) NOT NULL DEFAULT 0,
        SalePrice     DECIMAL(10,2) NOT NULL DEFAULT 0,
        StockQuantity INT           NOT NULL DEFAULT 0,
        IsActive      BIT           NOT NULL DEFAULT 1,
        CreatedAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_Tires_Season  ON Tires(Season);
    CREATE INDEX IX_Tires_Brand   ON Tires(Brand);
END
GO

-- ── Appointments ──────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Appointments')
BEGIN
    CREATE TABLE Appointments (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        UserId        INT           NOT NULL REFERENCES Users(Id),
        CustomerName  NVARCHAR(200) NOT NULL,
        CustomerPhone NVARCHAR(30)  NOT NULL,
        LicensePlate  NVARCHAR(20)  NOT NULL,
        VehicleModel  NVARCHAR(200) NOT NULL,
        ScheduledAt   DATETIME2     NOT NULL,
        ServiceType   NVARCHAR(50)  NOT NULL CHECK (ServiceType IN ('CambioGomme','Deposito','Ritiro')),
        Status        NVARCHAR(20)  NOT NULL DEFAULT 'Programmato'
                        CHECK (Status IN ('Programmato','Completato','Annullato')),
        Notes         NVARCHAR(MAX) NULL,
        CreatedAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_Appointments_ScheduledAt ON Appointments(ScheduledAt);
    CREATE INDEX IX_Appointments_Status      ON Appointments(Status);
    CREATE INDEX IX_Appointments_LicensePlate ON Appointments(LicensePlate);
END
GO

-- ── InventoryItems ────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InventoryItems')
BEGIN
    CREATE TABLE InventoryItems (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        TireId          INT           NULL REFERENCES Tires(Id),
        CustomerName    NVARCHAR(200) NULL,
        LicensePlate    NVARCHAR(20)  NULL,
        Quantity        INT           NOT NULL DEFAULT 4,
        StorageLocation NVARCHAR(100) NOT NULL DEFAULT '',
        Season          NVARCHAR(20)  NOT NULL,
        DepositedAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        PickedUpAt      DATETIME2     NULL,
        Status          NVARCHAR(20)  NOT NULL DEFAULT 'InDeposito'
                          CHECK (Status IN ('InDeposito','Ritirato')),
        CreatedAt       DATETIME2     NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_InventoryItems_LicensePlate ON InventoryItems(LicensePlate);
    CREATE INDEX IX_InventoryItems_Status       ON InventoryItems(Status);
END
GO

-- ── Invoices ──────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Invoices')
BEGIN
    CREATE TABLE Invoices (
        Id                  INT IDENTITY(1,1) PRIMARY KEY,
        UserId              INT             NOT NULL REFERENCES Users(Id),
        InvoiceNumber       NVARCHAR(50)    NOT NULL UNIQUE,
        CustomerName        NVARCHAR(200)   NOT NULL,
        CustomerVatNumber   NVARCHAR(20)    NULL,
        CustomerFiscalCode  NVARCHAR(20)    NULL,
        CustomerAddress     NVARCHAR(500)   NOT NULL DEFAULT '',
        SubTotal            DECIMAL(12,2)   NOT NULL,
        VatRate             DECIMAL(5,2)    NOT NULL DEFAULT 22,
        VatAmount           DECIMAL(12,2)   NOT NULL,
        Total               DECIMAL(12,2)   NOT NULL,
        Status              NVARCHAR(20)    NOT NULL DEFAULT 'Bozza'
                              CHECK (Status IN ('Bozza','Emessa','Pagata','Annullata')),
        IssuedAt            DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
        PaidAt              DATETIME2       NULL,
        CreatedAt           DATETIME2       NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_Invoices_Status   ON Invoices(Status);
    CREATE INDEX IX_Invoices_IssuedAt ON Invoices(IssuedAt);
END
GO

-- ── InvoiceLines ──────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InvoiceLines')
BEGIN
    CREATE TABLE InvoiceLines (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        InvoiceId   INT             NOT NULL REFERENCES Invoices(Id) ON DELETE CASCADE,
        Description NVARCHAR(500)   NOT NULL,
        Quantity    INT             NOT NULL DEFAULT 1,
        UnitPrice   DECIMAL(10,2)   NOT NULL,
        LineTotal   DECIMAL(10,2)   NOT NULL
    );

    CREATE INDEX IX_InvoiceLines_InvoiceId ON InvoiceLines(InvoiceId);
END
GO

-- ── Seed: utente admin iniziale ───────────────────────────────────────────
-- Password: Admin1234! (hash PBKDF2 — CAMBIARE AL PRIMO ACCESSO)
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Email, PasswordHash, Role)
    VALUES ('admin', 'admin@dgol.local',
            'PLACEHOLDER_HASH_CHANGE_ON_FIRST_LOGIN', 'Admin');
END
GO
