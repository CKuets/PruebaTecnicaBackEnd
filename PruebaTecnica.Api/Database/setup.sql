-- ============================================================
-- PruebaTecnicaDB - Script de creación
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PruebaTecnicaDB')
BEGIN
    CREATE DATABASE PruebaTecnicaDB;
END
GO

USE PruebaTecnicaDB;
GO

-- ------------------------------------------------------------
-- Tabla Patients
-- ------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Patients]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Patients] (
        [PatientId]      INT            NOT NULL IDENTITY(1,1),
        [DocumentType]   NVARCHAR(10)   NOT NULL,
        [DocumentNumber] NVARCHAR(20)   NOT NULL,
        [FirstName]      NVARCHAR(80)   NOT NULL,
        [LastName]       NVARCHAR(80)   NOT NULL,
        [BirthDate]      DATE           NOT NULL,
        [PhoneNumber]    NVARCHAR(20)   NULL,
        [Email]          NVARCHAR(120)  NULL,
        [CreatedAt]      DATETIME2      NOT NULL CONSTRAINT [DF_Patients_CreatedAt] DEFAULT (GETUTCDATE()),

        CONSTRAINT [PK_Patients] PRIMARY KEY CLUSTERED ([PatientId] ASC),
        CONSTRAINT [UQ_Patients_DocumentType_DocumentNumber]
            UNIQUE ([DocumentType], [DocumentNumber])
    );
END
GO

-- ------------------------------------------------------------
-- Stored Procedure: sp_GetPatientsCreatedAfter
-- Retorna todos los pacientes cuyo CreatedAt sea posterior a @Date.
-- Usado para el reporte de exportación por fecha.
-- ------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_GetPatientsCreatedAfter]
    @Date DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PatientId],
        [DocumentType],
        [DocumentNumber],
        [FirstName],
        [LastName],
        [BirthDate],
        [PhoneNumber],
        [Email],
        [CreatedAt]
    FROM [dbo].[Patients]
    WHERE [CreatedAt] > @Date
    ORDER BY [CreatedAt] DESC;
END
GO

-- ------------------------------------------------------------
-- Datos de prueba (opcional)
-- ------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM [dbo].[Patients])
BEGIN
    INSERT INTO [dbo].[Patients] (DocumentType, DocumentNumber, FirstName, LastName, BirthDate, PhoneNumber, Email)
    VALUES
        ('CC',  '1001001001', 'Carlos',  'Martínez', '1990-05-15', '3001234567', 'carlos.martinez@email.com'),
        ('CC',  '1001001002', 'María',   'López',    '1985-08-20', '3009876543', 'maria.lopez@email.com'),
        ('TI',  '2001001003', 'Juan',    'García',   '2005-03-10', NULL,         NULL),
        ('CE',  '3001001004', 'Sofía',   'Rodríguez','1978-11-30', '3112345678', 'sofia.rodriguez@email.com'),
        ('PP',  '4001001005', 'Andrés',  'Torres',   '1995-07-22', '3151234567', NULL);
END
GO
