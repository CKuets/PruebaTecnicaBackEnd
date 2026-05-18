# PruebaTecnica — API REST .NET 9 + SQL Server

API RESTful para gestión de pacientes, médicos y consultas médicas, construida con .NET 9, Entity Framework Core y SQL Server.

---

## Requisitos

| Herramienta | Versión mínima |
|---|---|
| .NET SDK | 9.0 |
| SQL Server | 2019 Express o superior |
| Visual Studio / VS Code | Cualquier versión reciente |

---

## Instalación y configuración

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd PruebaTecnica
```

### 2. Crear la base de datos

Ejecutar el script completo en SQL Server Management Studio o con `sqlcmd`:

```bash
sqlcmd -S "TU_SERVIDOR\INSTANCIA" -E -i PruebaTecnica.Api/Database/full_setup.sql
```

El script crea:
- Base de datos `PruebaTecnicaDB`
- Tablas: `Patients`, `Medicos`, `Consultas`
- Stored procedures: `sp_GetPatientsCreatedAfter`, `sp_GetConsultasByMedico`, `sp_GetFacturacionPorMedico`
- Función: `fn_CalcularEdad`
- Índices de optimización
- Datos de prueba (10 pacientes, 7 médicos, 29 consultas)
- 5 consultas SQL documentadas con resultado

### 3. Configurar la cadena de conexión

Editar `PruebaTecnica.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR\\INSTANCIA;Database=PruebaTecnicaDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 4. Ejecutar la API

```bash
cd PruebaTecnica.Api
dotnet run --launch-profile https
```

La API queda disponible en:
- **HTTPS:** `https://localhost:7229`
- **HTTP:** `http://localhost:5039`
- **Swagger UI:** `https://localhost:7229/swagger`

---

## Endpoints

### Patients

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/patients` | Listar con paginación y filtros |
| GET | `/api/patients/{id}` | Obtener por ID |
| POST | `/api/patients` | Crear paciente |
| PUT | `/api/patients/{id}` | Actualizar (parcial o total) |
| DELETE | `/api/patients/{id}` | Eliminar paciente |
| GET | `/api/patients/report?createdAfter=YYYY-MM-DD` | Pacientes por fecha (stored procedure) |

**Filtros en GET /api/patients:**
- `page` (default: 1), `pageSize` (default: 10, máx: 100)
- `name` — búsqueda parcial en firstName o lastName
- `documentNumber` — coincidencia exacta

### Médicos

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/medicos` | Listar todos |
| GET | `/api/medicos/{id}` | Obtener por ID |
| POST | `/api/medicos` | Crear |
| PUT | `/api/medicos/{id}` | Actualizar |
| DELETE | `/api/medicos/{id}` | Eliminar |

### Consultas

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/consultas` | Listar con paginación |
| GET | `/api/consultas/{id}` | Obtener por ID |
| GET | `/api/consultas/by-patient/{patientId}` | Consultas de un paciente |
| POST | `/api/consultas` | Registrar consulta |
| PUT | `/api/consultas/{id}` | Actualizar |
| DELETE | `/api/consultas/{id}` | Eliminar |

---

## Arquitectura

```
Controllers/        → Capa HTTP: recibe request, delega al Service
Services/           → Lógica de negocio: validaciones, transformaciones
Repositories/       → Acceso a datos vía EF Core
Models/             → Entidades: Patient, Medico, Consulta
Dtos/               → DTOs de entrada/salida por entidad
Data/               → AppDbContext con configuraciones Fluent API
Common/             → ApiResponse<T> y PagedResult<T>
Database/           → full_setup.sql (DB completa + preguntas SQL)
```

### Decisiones técnicas

- **Repository Pattern**: aísla el acceso a datos para facilitar pruebas con mocks (xUnit + Moq).
- **ApiResponse\<T\> genérico**: todas las respuestas tienen `success`, `message`, `data` y `details[]`, dando consistencia al frontend.
- **PagedResult\<T\>**: paginación del lado del servidor para no cargar tablas completas.
- **PUT parcial**: solo se actualizan los campos enviados (no nulos), evitando borrado accidental de datos.
- **Cascade Delete en Consultas**: eliminar un paciente elimina sus consultas automáticamente.
- **CORS**: configurado para `localhost:4200` en desarrollo.
- **ReferenceHandler.IgnoreCycles**: evita bucles infinitos al serializar relaciones de navegación.

---

## Pruebas unitarias

```bash
cd PruebaTecnica.Tests
dotnet test
```

Cubre los endpoints de pacientes con xUnit + Moq (sin base de datos real).

---

## Base de datos — Preguntas técnicas

El archivo `PruebaTecnica.Api/Database/full_setup.sql` contiene la respuesta completa al documento de preguntas técnicas de BD:

| Sección | Contenido |
|---|---|
| Tablas | `Patients`, `Medicos`, `Consultas` con FKs |
| Stored Procedures | `sp_GetPatientsCreatedAfter`, `sp_GetConsultasByMedico`, `sp_GetFacturacionPorMedico` |
| Función | `fn_CalcularEdad(FechaNacimiento)` → edad en años |
| Índices | 5 índices sobre columnas de filtro/join frecuentes |
| Query 1 | Top 5 pacientes con más consultas |
| Query 2 | Médicos sin pacientes (LEFT JOIN + IS NULL) |
| Query 3 | Total facturado por médico (SUM + ISNULL) |
| Query 4 | Pacientes en más de una especialidad (COUNT DISTINCT + HAVING) |
| Query 5 | Pacientes atendidos en el último mes (DATEADD -30 días) |
