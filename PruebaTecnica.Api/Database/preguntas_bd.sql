-- ============================================================
-- PRUEBA TÉCNICA — Preguntas de Base de Datos
-- Base de datos: PruebaTecnicaDB
-- ============================================================

USE PruebaTecnicaDB;
GO

-- ============================================================
-- 1. CREAR TABLAS
-- ============================================================

IF OBJECT_ID('dbo.Consultas', 'U') IS NOT NULL DROP TABLE dbo.Consultas;
IF OBJECT_ID('dbo.Medicos',   'U') IS NOT NULL DROP TABLE dbo.Medicos;
IF OBJECT_ID('dbo.Pacientes', 'U') IS NOT NULL DROP TABLE dbo.Pacientes;
GO

CREATE TABLE dbo.Pacientes (
    PacienteId      INT            IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(100)  NOT NULL,
    Documento       NVARCHAR(20)   NOT NULL,
    FechaNacimiento DATE           NOT NULL
);
GO

CREATE TABLE dbo.Medicos (
    MedicoId    INT           IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.Consultas (
    ConsultaId     INT             IDENTITY(1,1) PRIMARY KEY,
    PacienteId     INT             NOT NULL,
    MedicoId       INT             NOT NULL,
    FechaConsulta  DATETIME        NOT NULL,
    Diagnostico    NVARCHAR(200)   NOT NULL,
    ValorConsulta  DECIMAL(18,2)   NOT NULL,
    FOREIGN KEY (PacienteId) REFERENCES dbo.Pacientes(PacienteId),
    FOREIGN KEY (MedicoId)   REFERENCES dbo.Medicos(MedicoId)
);
GO

-- ============================================================
-- 2. INSERTAR DATOS ALEATORIOS
-- ============================================================

-- Pacientes
INSERT INTO dbo.Pacientes (Nombre, Documento, FechaNacimiento) VALUES
('Carlos Martínez',   '1001001001', '1990-05-15'),
('María López',       '1001001002', '1985-08-20'),
('Juan García',       '1001001003', '2000-03-10'),
('Sofía Rodríguez',   '1001001004', '1978-11-30'),
('Andrés Torres',     '1001001005', '1995-07-22'),
('Valentina Gómez',   '1001001006', '1992-01-18'),
('Felipe Herrera',    '1001001007', '1983-09-05'),
('Daniela Castro',    '1001001008', '1997-04-14'),
('Luis Morales',      '1001001009', '1975-12-25'),
('Laura Jiménez',     '1001001010', '2001-06-30');
GO

-- Médicos (con especialidades variadas para cubrir el query de múltiples especialidades)
INSERT INTO dbo.Medicos (Nombre, Especialidad) VALUES
('Dr. Ramírez',    'Cardiología'),
('Dra. Peña',      'Pediatría'),
('Dr. Vargas',     'Dermatología'),
('Dra. Ríos',      'Neurología'),
('Dr. Mendoza',    'Traumatología'),
('Dra. Salinas',   'Ginecología'),
('Dr. Aguilar',    'Medicina General');   -- Este médico no tendrá consultas (para el query 2)
GO

-- Consultas (datos históricos + último mes para cubrir todos los queries)
DECLARE @Hoy DATETIME = GETDATE();

INSERT INTO dbo.Consultas (PacienteId, MedicoId, FechaConsulta, Diagnostico, ValorConsulta) VALUES
-- Paciente 1 — más consultas (6 en total, especialidades: Cardiología, Pediatría, Dermatología)
(1, 1, DATEADD(DAY, -120, @Hoy), 'Hipertensión leve',         150000),
(1, 1, DATEADD(DAY, -90,  @Hoy), 'Control hipertensión',      120000),
(1, 2, DATEADD(DAY, -60,  @Hoy), 'Control general',           80000),
(1, 3, DATEADD(DAY, -15,  @Hoy), 'Dermatitis',                95000),   -- último mes
(1, 4, DATEADD(DAY, -10,  @Hoy), 'Migraña',                   130000),  -- último mes
(1, 5, DATEADD(DAY, -5,   @Hoy), 'Esguince tobillo',          110000),  -- último mes

-- Paciente 2 — 5 consultas (especialidades: Cardiología, Neurología)
(2, 1, DATEADD(DAY, -200, @Hoy), 'Arritmia',                  180000),
(2, 1, DATEADD(DAY, -150, @Hoy), 'Control arritmia',          120000),
(2, 4, DATEADD(DAY, -100, @Hoy), 'Cefalea tensional',         130000),
(2, 4, DATEADD(DAY, -50,  @Hoy), 'Control neurológico',       130000),
(2, 1, DATEADD(DAY, -7,   @Hoy), 'Electrocardiograma',        200000),  -- último mes

-- Paciente 3 — 4 consultas (especialidades: Pediatría, Medicina General)
(3, 2, DATEADD(DAY, -180, @Hoy), 'Gripa',                     60000),
(3, 2, DATEADD(DAY, -90,  @Hoy), 'Vacunación',                50000),
(3, 7, DATEADD(DAY, -30,  @Hoy), 'Control rutinario',         70000),   -- último mes
(3, 2, DATEADD(DAY, -3,   @Hoy), 'Faringitis',                60000),   -- último mes

-- Paciente 4 — 4 consultas (especialidades: Ginecología, Dermatología)
(4, 6, DATEADD(DAY, -300, @Hoy), 'Control ginecológico',      150000),
(4, 6, DATEADD(DAY, -180, @Hoy), 'Citología',                 120000),
(4, 3, DATEADD(DAY, -60,  @Hoy), 'Acné',                      90000),
(4, 6, DATEADD(DAY, -20,  @Hoy), 'Seguimiento ginecológico',  150000),  -- último mes

-- Paciente 5 — 3 consultas (especialidades: Traumatología, Cardiología)
(5, 5, DATEADD(DAY, -100, @Hoy), 'Fractura muñeca',           200000),
(5, 5, DATEADD(DAY, -70,  @Hoy), 'Control fractura',          150000),
(5, 1, DATEADD(DAY, -12,  @Hoy), 'Taquicardia',               160000),  -- último mes

-- Paciente 6 — 2 consultas (solo Medicina General)
(6, 7, DATEADD(DAY, -90,  @Hoy), 'Diabetes tipo 2',            80000),
(6, 7, DATEADD(DAY, -45,  @Hoy), 'Control glucemia',           70000),

-- Paciente 7 — 2 consultas (solo Dermatología)
(7, 3, DATEADD(DAY, -150, @Hoy), 'Psoriasis',                 110000),
(7, 3, DATEADD(DAY, -80,  @Hoy), 'Control psoriasis',          90000),

-- Paciente 8 — 1 consulta (último mes)
(8, 2, DATEADD(DAY, -8,   @Hoy), 'Control pediátrico',         60000),  -- último mes

-- Paciente 9 — 1 consulta (histórica)
(9, 5, DATEADD(DAY, -250, @Hoy), 'Artritis rodilla',          180000),

-- Paciente 10 — 0 consultas (para verificar que no aparezca en ciertos resultados)
-- (sin inserts para PacienteId = 10)

-- Nota: Dr. Aguilar (MedicoId = 7) atendió pacientes 3 y 6, así que
-- para demostrar el query de "médico sin pacientes", insertamos un médico extra sin consultas:
(1, 4, DATEADD(DAY, -40,  @Hoy), 'Segunda opinión neurológica', 130000);
GO

-- Agregar médico sin ninguna consulta para demostrar el query 2
INSERT INTO dbo.Medicos (Nombre, Especialidad) VALUES ('Dr. Nuevero', 'Oncología');
GO

-- ============================================================
-- 3. CONSULTAS SQL
-- ============================================================

-- ------------------------------------------------------------
-- Query 1: Los 5 pacientes con mayor número de consultas
-- ------------------------------------------------------------
-- Se agrupa por paciente, se cuenta sus consultas y se ordena
-- de mayor a menor, tomando solo los primeros 5.

SELECT TOP 5
    p.PacienteId,
    p.Nombre                        AS Paciente,
    p.Documento,
    COUNT(c.ConsultaId)             AS TotalConsultas
FROM dbo.Pacientes p
INNER JOIN dbo.Consultas c ON c.PacienteId = p.PacienteId
GROUP BY p.PacienteId, p.Nombre, p.Documento
ORDER BY TotalConsultas DESC;
GO

-- ------------------------------------------------------------
-- Query 2: Médicos que NO han atendido pacientes
-- ------------------------------------------------------------
-- LEFT JOIN + filtro IS NULL identifica los médicos sin
-- ningún registro en Consultas.

SELECT
    m.MedicoId,
    m.Nombre        AS Medico,
    m.Especialidad
FROM dbo.Medicos m
LEFT JOIN dbo.Consultas c ON c.MedicoId = m.MedicoId
WHERE c.ConsultaId IS NULL;
GO

-- ------------------------------------------------------------
-- Query 3: Valor total facturado por cada médico
-- ------------------------------------------------------------
-- SUM sobre ValorConsulta agrupado por médico.
-- Se incluyen médicos con $0 usando LEFT JOIN + ISNULL.

SELECT
    m.MedicoId,
    m.Nombre                            AS Medico,
    m.Especialidad,
    ISNULL(SUM(c.ValorConsulta), 0)     AS TotalFacturado
FROM dbo.Medicos m
LEFT JOIN dbo.Consultas c ON c.MedicoId = m.MedicoId
GROUP BY m.MedicoId, m.Nombre, m.Especialidad
ORDER BY TotalFacturado DESC;
GO

-- ------------------------------------------------------------
-- Query 4: Pacientes atendidos en más de una especialidad
-- ------------------------------------------------------------
-- Se relaciona Consultas con Médicos para obtener la especialidad,
-- luego se cuenta cuántas especialidades DISTINTAS tuvo cada paciente.

SELECT
    p.PacienteId,
    p.Nombre                            AS Paciente,
    COUNT(DISTINCT m.Especialidad)      AS TotalEspecialidades
FROM dbo.Pacientes p
INNER JOIN dbo.Consultas c ON c.PacienteId = p.PacienteId
INNER JOIN dbo.Medicos   m ON m.MedicoId   = c.MedicoId
GROUP BY p.PacienteId, p.Nombre
HAVING COUNT(DISTINCT m.Especialidad) > 1
ORDER BY TotalEspecialidades DESC;
GO

-- ------------------------------------------------------------
-- Query 5: Pacientes atendidos en el último mes
-- ------------------------------------------------------------
-- DATEADD filtra consultas desde hace 30 días hasta hoy.
-- DISTINCT evita duplicados si el paciente tuvo varias consultas
-- en ese período.

SELECT DISTINCT
    p.PacienteId,
    p.Nombre        AS Paciente,
    p.Documento,
    MIN(c.FechaConsulta)    AS PrimeraConsultaMes,
    MAX(c.FechaConsulta)    AS UltimaConsultaMes,
    COUNT(c.ConsultaId)     AS ConsultasEnElMes
FROM dbo.Pacientes p
INNER JOIN dbo.Consultas c ON c.PacienteId = p.PacienteId
WHERE c.FechaConsulta >= DATEADD(DAY, -30, GETDATE())
GROUP BY p.PacienteId, p.Nombre, p.Documento
ORDER BY UltimaConsultaMes DESC;
GO


-- ============================================================
-- 4. PROCEDIMIENTOS ALMACENADOS
-- ============================================================

-- ------------------------------------------------------------
-- SP 1: sp_ResumenMedico
-- Devuelve el resumen de actividad de un médico:
-- total de consultas, pacientes únicos atendidos y
-- valor total facturado.
-- Parámetro: @MedicoId
-- ------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ResumenMedico
    @MedicoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE MedicoId = @MedicoId)
    BEGIN
        RAISERROR('El médico con Id %d no existe.', 16, 1, @MedicoId);
        RETURN;
    END

    SELECT
        m.MedicoId,
        m.Nombre                            AS Medico,
        m.Especialidad,
        COUNT(c.ConsultaId)                 AS TotalConsultas,
        COUNT(DISTINCT c.PacienteId)        AS PacientesUnicos,
        ISNULL(SUM(c.ValorConsulta), 0)     AS TotalFacturado,
        MIN(c.FechaConsulta)                AS PrimeraConsulta,
        MAX(c.FechaConsulta)                AS UltimaConsulta
    FROM dbo.Medicos m
    LEFT JOIN dbo.Consultas c ON c.MedicoId = m.MedicoId
    WHERE m.MedicoId = @MedicoId
    GROUP BY m.MedicoId, m.Nombre, m.Especialidad;
END
GO

-- Ejemplo de uso:
-- EXEC dbo.sp_ResumenMedico @MedicoId = 1;


-- ------------------------------------------------------------
-- SP 2: sp_ConsultasPorRangoFecha
-- Lista todas las consultas realizadas entre dos fechas,
-- con información del paciente y del médico.
-- Parámetros: @FechaInicio, @FechaFin
-- ------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ConsultasPorRangoFecha
    @FechaInicio DATETIME,
    @FechaFin    DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaInicio > @FechaFin
    BEGIN
        RAISERROR('La fecha de inicio no puede ser mayor a la fecha de fin.', 16, 1);
        RETURN;
    END

    SELECT
        c.ConsultaId,
        c.FechaConsulta,
        p.Nombre        AS Paciente,
        p.Documento,
        m.Nombre        AS Medico,
        m.Especialidad,
        c.Diagnostico,
        c.ValorConsulta
    FROM dbo.Consultas c
    INNER JOIN dbo.Pacientes p ON p.PacienteId = c.PacienteId
    INNER JOIN dbo.Medicos   m ON m.MedicoId   = c.MedicoId
    WHERE c.FechaConsulta BETWEEN @FechaInicio AND @FechaFin
    ORDER BY c.FechaConsulta DESC;
END
GO

-- Ejemplo de uso:
-- EXEC dbo.sp_ConsultasPorRangoFecha
--     @FechaInicio = '2024-01-01',
--     @FechaFin    = '2024-12-31';


-- ============================================================
-- 5. FUNCIÓN
-- ============================================================

-- ------------------------------------------------------------
-- fn_EdadPaciente
-- Calcula la edad actual de un paciente en años completos
-- a partir de su FechaNacimiento.
-- Retorna: INT (edad en años)
-- ------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_EdadPaciente
(
    @FechaNacimiento DATE
)
RETURNS INT
AS
BEGIN
    DECLARE @Edad INT;

    SET @Edad = DATEDIFF(YEAR, @FechaNacimiento, GETDATE())
              - CASE
                    WHEN MONTH(@FechaNacimiento) > MONTH(GETDATE()) THEN 1
                    WHEN MONTH(@FechaNacimiento) = MONTH(GETDATE())
                     AND DAY(@FechaNacimiento)   > DAY(GETDATE())   THEN 1
                    ELSE 0
                END;

    RETURN @Edad;
END
GO

-- Ejemplo de uso — edad de todos los pacientes:
SELECT
    PacienteId,
    Nombre,
    FechaNacimiento,
    dbo.fn_EdadPaciente(FechaNacimiento) AS EdadActual
FROM dbo.Pacientes
ORDER BY EdadActual DESC;
GO


-- ============================================================
-- 6. OPTIMIZACIÓN — ÍNDICES SUGERIDOS
-- ============================================================
-- Justificación de cada índice:

-- Índice 1: Consultas.PacienteId
-- El campo PacienteId aparece en WHERE y JOIN en casi todas las
-- consultas. Sin índice, SQL Server hace un table scan completo
-- sobre Consultas cada vez que filtra por paciente.
CREATE NONCLUSTERED INDEX IX_Consultas_PacienteId
    ON dbo.Consultas (PacienteId)
    INCLUDE (MedicoId, FechaConsulta, ValorConsulta);
GO

-- Índice 2: Consultas.MedicoId
-- Mismo argumento para las consultas agrupadas por médico
-- (facturación, resumen por médico, médicos sin pacientes).
CREATE NONCLUSTERED INDEX IX_Consultas_MedicoId
    ON dbo.Consultas (MedicoId)
    INCLUDE (PacienteId, FechaConsulta, ValorConsulta);
GO

-- Índice 3: Consultas.FechaConsulta
-- Optimiza el filtro de rango de fechas (último mes, rango
-- personalizado en el SP). Ordenar por fecha también se beneficia.
CREATE NONCLUSTERED INDEX IX_Consultas_FechaConsulta
    ON dbo.Consultas (FechaConsulta DESC)
    INCLUDE (PacienteId, MedicoId, ValorConsulta);
GO

-- Índice 4: Pacientes.Documento
-- Si se busca o filtra por documento (caso de uso frecuente en
-- sistemas de salud), este índice evita scans en la tabla Pacientes.
CREATE NONCLUSTERED INDEX IX_Pacientes_Documento
    ON dbo.Pacientes (Documento);
GO

-- ============================================================
-- VERIFICACIÓN FINAL
-- ============================================================
SELECT 'Pacientes'  AS Tabla, COUNT(*) AS Registros FROM dbo.Pacientes  UNION ALL
SELECT 'Medicos',             COUNT(*)               FROM dbo.Medicos    UNION ALL
SELECT 'Consultas',           COUNT(*)               FROM dbo.Consultas;
GO
