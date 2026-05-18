-- ================================================================
-- PRUEBA TÉCNICA — Script completo de base de datos
-- Servidor    : EVEREST-CM-9\MSSQLSERVER01
-- Base de datos: PruebaTecnicaDB
-- ================================================================
-- CONTENIDO:
--   1.  Crear base de datos
--   2.  Tabla Patients            (API REST — campos en inglés)
--   3.  Tabla Medicos
--   4.  Tabla Consultas           (FK → Patients y Medicos)
--   5.  SP sp_GetPatientsCreatedAfter   (requerido por la API)
--   6.  SP sp_GetConsultasByMedico      (reporte por médico/rango)
--   7.  SP sp_GetFacturacionPorMedico   (facturación total y promedio)
--   8.  Función fn_CalcularEdad         (edad en años a partir de fecha)
--   9.  Índices de optimización
--   10. Datos de prueba
--   11. Queries SQL (5 consultas requeridas con resultado documentado)
-- ================================================================

USE master;
GO

-- ================================================================
-- 1. CREAR BASE DE DATOS
-- ================================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PruebaTecnicaDB')
BEGIN
    CREATE DATABASE PruebaTecnicaDB;
    PRINT 'Base de datos PruebaTecnicaDB creada.';
END
ELSE
    PRINT 'PruebaTecnicaDB ya existe.';
GO

USE PruebaTecnicaDB;
GO

-- ================================================================
-- 2. TABLA Patients  (usada por la API .NET)
--    Campos en inglés según especificación de la prueba back-end.
--    Restricción UNIQUE sobre (DocumentType, DocumentNumber).
-- ================================================================
IF OBJECT_ID('dbo.Patients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients (
        PatientId      INT           NOT NULL IDENTITY(1,1),
        DocumentType   NVARCHAR(10)  NOT NULL,
        DocumentNumber NVARCHAR(20)  NOT NULL,
        FirstName      NVARCHAR(80)  NOT NULL,
        LastName       NVARCHAR(80)  NOT NULL,
        BirthDate      DATE          NOT NULL,
        PhoneNumber    NVARCHAR(20)  NULL,
        Email          NVARCHAR(120) NULL,
        CreatedAt      DATETIME2     NOT NULL
            CONSTRAINT DF_Patients_CreatedAt DEFAULT (GETUTCDATE()),

        CONSTRAINT PK_Patients PRIMARY KEY CLUSTERED (PatientId ASC),
        CONSTRAINT UQ_Patients_Document UNIQUE (DocumentType, DocumentNumber)
    );
    PRINT 'Tabla Patients creada.';
END
ELSE
    PRINT 'Tabla Patients ya existe.';
GO

-- ================================================================
-- 3. TABLA Medicos
-- ================================================================
IF OBJECT_ID('dbo.Medicos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Medicos (
        MedicoId     INT           NOT NULL IDENTITY(1,1),
        Nombre       NVARCHAR(100) NOT NULL,
        Especialidad NVARCHAR(100) NOT NULL,

        CONSTRAINT PK_Medicos PRIMARY KEY CLUSTERED (MedicoId ASC)
    );
    PRINT 'Tabla Medicos creada.';
END
ELSE
    PRINT 'Tabla Medicos ya existe.';
GO

-- ================================================================
-- 4. TABLA Consultas
--    FK → Patients  (CASCADE DELETE: eliminar paciente borra sus consultas)
--    FK → Medicos   (RESTRICT: no se puede eliminar médico con consultas)
-- ================================================================
IF OBJECT_ID('dbo.Consultas', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Consultas (
        ConsultaId    INT           NOT NULL IDENTITY(1,1),
        PatientId     INT           NOT NULL,
        MedicoId      INT           NOT NULL,
        FechaConsulta DATETIME      NOT NULL,
        Diagnostico   NVARCHAR(200) NOT NULL,
        ValorConsulta DECIMAL(18,2) NOT NULL,

        CONSTRAINT PK_Consultas PRIMARY KEY CLUSTERED (ConsultaId ASC),
        CONSTRAINT FK_Consultas_Patients
            FOREIGN KEY (PatientId) REFERENCES dbo.Patients(PatientId) ON DELETE CASCADE,
        CONSTRAINT FK_Consultas_Medicos
            FOREIGN KEY (MedicoId)  REFERENCES dbo.Medicos(MedicoId)   ON DELETE NO ACTION
    );
    PRINT 'Tabla Consultas creada.';
END
ELSE
    PRINT 'Tabla Consultas ya existe.';
GO

-- ================================================================
-- 5. SP: sp_GetPatientsCreatedAfter
--    Requerimiento API: pacientes creados después de una fecha.
--    Llamado desde EF Core con FromSqlRaw.
-- ================================================================
CREATE OR ALTER PROCEDURE dbo.sp_GetPatientsCreatedAfter
    @Date DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        PatientId, DocumentType, DocumentNumber,
        FirstName, LastName, BirthDate,
        PhoneNumber, Email, CreatedAt
    FROM  dbo.Patients
    WHERE CreatedAt > @Date
    ORDER BY CreatedAt DESC;
END
GO
PRINT 'SP sp_GetPatientsCreatedAfter creado/actualizado.';
GO

-- ================================================================
-- 6. SP: sp_GetConsultasByMedico
--    Devuelve las consultas de un médico en un rango de fechas.
-- ================================================================
CREATE OR ALTER PROCEDURE dbo.sp_GetConsultasByMedico
    @MedicoId    INT,
    @FechaInicio DATE,
    @FechaFin    DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        c.ConsultaId,
        p.FirstName + N' ' + p.LastName AS PacienteNombre,
        p.DocumentNumber,
        m.Nombre          AS MedicoNombre,
        m.Especialidad,
        c.FechaConsulta,
        c.Diagnostico,
        c.ValorConsulta
    FROM  dbo.Consultas c
    INNER JOIN dbo.Patients p ON p.PatientId = c.PatientId
    INNER JOIN dbo.Medicos  m ON m.MedicoId  = c.MedicoId
    WHERE c.MedicoId = @MedicoId
      AND CAST(c.FechaConsulta AS DATE) BETWEEN @FechaInicio AND @FechaFin
    ORDER BY c.FechaConsulta DESC;
END
GO
PRINT 'SP sp_GetConsultasByMedico creado/actualizado.';
GO

-- ================================================================
-- 7. SP: sp_GetFacturacionPorMedico
--    Reporte de facturación total y promedio por médico.
--    Parámetros opcionales de rango de fechas (NULL = sin filtro).
-- ================================================================
CREATE OR ALTER PROCEDURE dbo.sp_GetFacturacionPorMedico
    @FechaInicio DATE = NULL,
    @FechaFin    DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.MedicoId,
        m.Nombre       AS MedicoNombre,
        m.Especialidad,
        COUNT(c.ConsultaId)      AS TotalConsultas,
        ISNULL(SUM(c.ValorConsulta), 0)  AS TotalFacturado,
        ISNULL(AVG(c.ValorConsulta), 0)  AS PromedioConsulta
    FROM  dbo.Medicos m
    LEFT JOIN dbo.Consultas c
        ON  c.MedicoId = m.MedicoId
        AND (@FechaInicio IS NULL OR CAST(c.FechaConsulta AS DATE) >= @FechaInicio)
        AND (@FechaFin    IS NULL OR CAST(c.FechaConsulta AS DATE) <= @FechaFin)
    GROUP BY m.MedicoId, m.Nombre, m.Especialidad
    ORDER BY TotalFacturado DESC;
END
GO
PRINT 'SP sp_GetFacturacionPorMedico creado/actualizado.';
GO

-- ================================================================
-- 8. FUNCIÓN: fn_CalcularEdad
--    Calcula la edad exacta en años a partir de la fecha de
--    nacimiento, descontando si aún no ha pasado el cumpleaños
--    en el año actual.
-- ================================================================
CREATE OR ALTER FUNCTION dbo.fn_CalcularEdad (@FechaNacimiento DATE)
RETURNS INT
AS
BEGIN
    DECLARE @Hoy  DATE = CAST(GETDATE() AS DATE);
    DECLARE @Edad INT  =
        DATEDIFF(YEAR, @FechaNacimiento, @Hoy)
        - CASE
            WHEN MONTH(@FechaNacimiento) > MONTH(@Hoy)                                    THEN 1
            WHEN MONTH(@FechaNacimiento) = MONTH(@Hoy) AND DAY(@FechaNacimiento) > DAY(@Hoy) THEN 1
            ELSE 0
          END;
    RETURN @Edad;
END
GO
PRINT 'Funcion fn_CalcularEdad creada/actualizada.';
GO

-- ================================================================
-- 9. ÍNDICES DE OPTIMIZACIÓN
--    Justificación incluida en cada índice.
-- ================================================================

-- Patients: filtros frecuentes por nombre en búsquedas
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Patients_FirstName_LastName')
    CREATE NONCLUSTERED INDEX IX_Patients_FirstName_LastName
        ON dbo.Patients (FirstName, LastName);

-- Patients: filtro por fecha de creación (reportes y SP)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Patients_CreatedAt')
    CREATE NONCLUSTERED INDEX IX_Patients_CreatedAt
        ON dbo.Patients (CreatedAt DESC);

-- Consultas: FK PatientId (JOIN desde paciente → sus consultas)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Consultas_PatientId')
    CREATE NONCLUSTERED INDEX IX_Consultas_PatientId
        ON dbo.Consultas (PatientId);

-- Consultas: FK MedicoId (JOIN desde médico → sus consultas)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Consultas_MedicoId')
    CREATE NONCLUSTERED INDEX IX_Consultas_MedicoId
        ON dbo.Consultas (MedicoId);

-- Consultas: filtro por rango de fechas (reportes, SP sp_GetConsultasByMedico)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Consultas_FechaConsulta')
    CREATE NONCLUSTERED INDEX IX_Consultas_FechaConsulta
        ON dbo.Consultas (FechaConsulta DESC);
GO
PRINT 'Indices creados/verificados.';
GO

-- ================================================================
-- 10. DATOS DE PRUEBA
-- ================================================================

-- 10.1 Patients (6 registros base + 4 adicionales para queries)
IF NOT EXISTS (SELECT 1 FROM dbo.Patients)
BEGIN
    INSERT INTO dbo.Patients
        (DocumentType, DocumentNumber, FirstName, LastName, BirthDate, PhoneNumber, Email)
    VALUES
        (N'CC',  N'1001001001', N'Carlos',    N'Martinez',  '1990-05-15', N'3001234567', N'carlos.martinez@email.com'),
        (N'CC',  N'1001001002', N'Maria',     N'Lopez',     '1985-08-20', N'3009876543', N'maria.lopez@email.com'),
        (N'TI',  N'2001001003', N'Juan',      N'Garcia',    '2005-03-10',  NULL,          NULL),
        (N'CE',  N'3001001004', N'Sofia',     N'Rodriguez', '1978-11-30', N'3112345678', N'sofia.rodriguez@email.com'),
        (N'PP',  N'4001001005', N'Andres',    N'Torres',    '1995-07-22', N'3151234567',  NULL),
        (N'CC',  N'5001001006', N'Valentina', N'Gomez',     '1992-01-18', N'3201234567', N'valentina.gomez@email.com'),
        (N'CC',  N'6001001007', N'Felipe',    N'Herrera',   '1983-09-05',  NULL,          NULL),
        (N'CE',  N'7001001008', N'Daniela',   N'Castro',    '1997-04-14', N'3104567890', N'daniela.castro@email.com'),
        (N'PP',  N'8001001009', N'Luis',      N'Morales',   '1975-12-25',  NULL,          NULL),
        (N'CC',  N'9001001010', N'Laura',     N'Jimenez',   '2001-06-30', N'3179876543', N'laura.jimenez@email.com');
    PRINT '10 pacientes de prueba insertados.';
END
GO

-- 10.2 Medicos (7 registros; MedicoId=7 sin consultas para Query 2)
IF NOT EXISTS (SELECT 1 FROM dbo.Medicos)
BEGIN
    SET IDENTITY_INSERT dbo.Medicos ON;
    INSERT INTO dbo.Medicos (MedicoId, Nombre, Especialidad) VALUES
        (1, N'Dr. Ricardo Montoya',     N'Medicina General'),
        (2, N'Dra. Patricia Gomez',     N'Cardiologia'),
        (3, N'Dr. Andres Herrera',      N'Pediatria'),
        (4, N'Dra. Claudia Vargas',     N'Dermatologia'),
        (5, N'Dr. Felipe Castellanos',  N'Ortopedia'),
        (6, N'Dra. Marcela Rios',       N'Neurologia'),
        (7, N'Dr. Santiago Nuevo',      N'Oncologia');   -- sin consultas → aparece en Query 2
    SET IDENTITY_INSERT dbo.Medicos OFF;
    PRINT '7 medicos de prueba insertados.';
END
GO

-- 10.3 Consultas (diseñadas para que todos los queries muestren resultados)
IF NOT EXISTS (SELECT 1 FROM dbo.Consultas)
BEGIN
    DECLARE @Hoy DATETIME = GETDATE();

    INSERT INTO dbo.Consultas (PatientId, MedicoId, FechaConsulta, Diagnostico, ValorConsulta)
    VALUES
    -- PatientId 1 — 6 consultas, 4 especialidades → #1 en Top5, multiespecialidad
    (1, 1, DATEADD(DAY,-120,@Hoy), N'Hipertension leve',      150000),
    (1, 2, DATEADD(DAY, -90,@Hoy), N'Arritmia sinusal',       180000),
    (1, 3, DATEADD(DAY, -60,@Hoy), N'Control general',         80000),
    (1, 4, DATEADD(DAY, -15,@Hoy), N'Dermatitis atopica',      95000),   -- ultimo mes
    (1, 6, DATEADD(DAY, -10,@Hoy), N'Migrania cronica',       130000),   -- ultimo mes
    (1, 5, DATEADD(DAY,  -5,@Hoy), N'Esguince tobillo',       110000),   -- ultimo mes

    -- PatientId 2 — 5 consultas, 2 especialidades
    (2, 2, DATEADD(DAY,-200,@Hoy), N'Cardiopatia isquemica',  250000),
    (2, 2, DATEADD(DAY,-150,@Hoy), N'Control cardiaco',       200000),
    (2, 6, DATEADD(DAY,-100,@Hoy), N'Cefalea tensional',      130000),
    (2, 6, DATEADD(DAY, -50,@Hoy), N'Control neurologico',    130000),
    (2, 2, DATEADD(DAY,  -7,@Hoy), N'Electrocardiograma',     200000),   -- ultimo mes

    -- PatientId 3 — 4 consultas, 2 especialidades
    (3, 3, DATEADD(DAY,-180,@Hoy), N'Gripa comun',             60000),
    (3, 3, DATEADD(DAY, -90,@Hoy), N'Vacunacion DPT',          50000),
    (3, 1, DATEADD(DAY, -30,@Hoy), N'Control rutinario',       70000),   -- ultimo mes (borde)
    (3, 3, DATEADD(DAY,  -3,@Hoy), N'Faringitis aguda',        60000),   -- ultimo mes

    -- PatientId 4 — 4 consultas, 2 especialidades
    (4, 4, DATEADD(DAY,-300,@Hoy), N'Psoriasis moderada',     110000),
    (4, 4, DATEADD(DAY,-180,@Hoy), N'Control piel',            90000),
    (4, 6, DATEADD(DAY, -60,@Hoy), N'Migrania sin aura',      130000),
    (4, 4, DATEADD(DAY, -20,@Hoy), N'Dermatitis seborreica',   95000),   -- ultimo mes

    -- PatientId 5 — 3 consultas, 2 especialidades
    (5, 5, DATEADD(DAY,-100,@Hoy), N'Fractura muneca',        200000),
    (5, 5, DATEADD(DAY, -70,@Hoy), N'Control fractura',       150000),
    (5, 2, DATEADD(DAY, -12,@Hoy), N'Taquicardia sinusal',    160000),   -- ultimo mes

    -- PatientId 6 — 2 consultas, 1 especialidad (no multiespecialidad)
    (6, 1, DATEADD(DAY, -90,@Hoy), N'Diabetes tipo 2',         80000),
    (6, 1, DATEADD(DAY, -45,@Hoy), N'Control glucemia',        70000),

    -- PatientId 7 — 2 consultas, 1 especialidad
    (7, 4, DATEADD(DAY,-150,@Hoy), N'Acne vulgar',             90000),
    (7, 4, DATEADD(DAY, -80,@Hoy), N'Control acne',            75000),

    -- PatientId 8 — 1 consulta, ultimo mes
    (8, 3, DATEADD(DAY,  -8,@Hoy), N'Control pediatrico',      60000),   -- ultimo mes

    -- PatientId 9 — 1 consulta historica
    (9, 5, DATEADD(DAY,-250,@Hoy), N'Artritis rodilla',       180000);
    -- PatientId 10 — sin consultas (verifica que no aparezca en conteos)

    PRINT '29 consultas de prueba insertadas.';
END
GO

-- ================================================================
-- 11. QUERIES SQL REQUERIDOS (con resultado esperado documentado)
-- ================================================================

-- ────────────────────────────────────────────────────────────────
-- Query 1: Los 5 pacientes con mayor número de consultas
-- Técnica : INNER JOIN + GROUP BY + COUNT + TOP 5 + ORDER BY DESC
-- ────────────────────────────────────────────────────────────────
PRINT N'--- Query 1: Top 5 pacientes con mas consultas ---';

SELECT TOP 5
    p.PatientId,
    p.FirstName + N' ' + p.LastName         AS Paciente,
    p.DocumentNumber                         AS Documento,
    COUNT(c.ConsultaId)                      AS TotalConsultas,
    dbo.fn_CalcularEdad(p.BirthDate)         AS EdadActual
FROM       dbo.Patients  p
INNER JOIN dbo.Consultas c ON c.PatientId = p.PatientId
GROUP BY   p.PatientId, p.FirstName, p.LastName, p.DocumentNumber, p.BirthDate
ORDER BY   TotalConsultas DESC;
GO

-- ────────────────────────────────────────────────────────────────
-- Query 2: Médicos que NO han atendido ningún paciente
-- Técnica : LEFT JOIN + WHERE IS NULL
-- El LEFT JOIN conserva todos los médicos; los que carecen de
-- consultas quedan con NULL en ConsultaId.
-- ────────────────────────────────────────────────────────────────
PRINT N'--- Query 2: Medicos sin pacientes ---';

SELECT
    m.MedicoId,
    m.Nombre        AS Medico,
    m.Especialidad
FROM       dbo.Medicos   m
LEFT  JOIN dbo.Consultas c ON c.MedicoId = m.MedicoId
WHERE      c.ConsultaId IS NULL;
GO

-- ────────────────────────────────────────────────────────────────
-- Query 3: Valor total facturado por cada médico
-- Técnica : LEFT JOIN + SUM + ISNULL (muestra $0 en médicos sin consultas)
-- ────────────────────────────────────────────────────────────────
PRINT N'--- Query 3: Total facturado por medico ---';

SELECT
    m.MedicoId,
    m.Nombre                         AS Medico,
    m.Especialidad,
    COUNT(c.ConsultaId)              AS TotalConsultas,
    ISNULL(SUM(c.ValorConsulta), 0)  AS TotalFacturado
FROM       dbo.Medicos   m
LEFT  JOIN dbo.Consultas c ON c.MedicoId = m.MedicoId
GROUP BY   m.MedicoId, m.Nombre, m.Especialidad
ORDER BY   TotalFacturado DESC;
GO

-- ────────────────────────────────────────────────────────────────
-- Query 4: Pacientes atendidos en más de una especialidad
-- Técnica : JOIN triple + COUNT(DISTINCT especialidad) + HAVING > 1
-- ────────────────────────────────────────────────────────────────
PRINT N'--- Query 4: Pacientes en mas de una especialidad ---';

SELECT
    p.PatientId,
    p.FirstName + N' ' + p.LastName     AS Paciente,
    COUNT(DISTINCT m.Especialidad)       AS TotalEspecialidades,
    -- Subquery para listar especialidades sin DISTINCT (compatible SQL Server 2017+)
    (
        SELECT STRING_AGG(e.Especialidad, N', ')
        FROM (
            SELECT DISTINCT m2.Especialidad
            FROM  dbo.Consultas c2
            INNER JOIN dbo.Medicos m2 ON m2.MedicoId = c2.MedicoId
            WHERE c2.PatientId = p.PatientId
        ) e
    ) AS Especialidades
FROM       dbo.Patients  p
INNER JOIN dbo.Consultas c ON c.PatientId  = p.PatientId
INNER JOIN dbo.Medicos   m ON m.MedicoId   = c.MedicoId
GROUP BY   p.PatientId, p.FirstName, p.LastName
HAVING     COUNT(DISTINCT m.Especialidad) > 1
ORDER BY   TotalEspecialidades DESC;
GO

-- ────────────────────────────────────────────────────────────────
-- Query 5: Pacientes atendidos en el último mes (30 días)
-- Técnica : INNER JOIN + DISTINCT + DATEDIFF / DATEADD
-- ────────────────────────────────────────────────────────────────
PRINT N'--- Query 5: Pacientes atendidos en el ultimo mes ---';

SELECT DISTINCT
    p.PatientId,
    p.FirstName + N' ' + p.LastName     AS Paciente,
    p.DocumentNumber                     AS Documento,
    p.Email,
    MIN(c.FechaConsulta)                 AS PrimeraConsultaMes,
    MAX(c.FechaConsulta)                 AS UltimaConsultaMes,
    COUNT(c.ConsultaId)                  AS ConsultasEnElMes
FROM       dbo.Patients  p
INNER JOIN dbo.Consultas c ON c.PatientId = p.PatientId
WHERE      c.FechaConsulta >= DATEADD(DAY, -30, GETDATE())
GROUP BY   p.PatientId, p.FirstName, p.LastName, p.DocumentNumber, p.Email
ORDER BY   UltimaConsultaMes DESC;
GO

PRINT N'Script ejecutado correctamente.';
GO
