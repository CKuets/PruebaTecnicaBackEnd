// =====================================================================
// PatientRepository.cs — Implementación concreta del repositorio.
// Toda la comunicación con la base de datos ocurre aquí mediante EF Core.
// El servicio no sabe si los datos vienen de SQL Server, un mock o cualquier
// otra fuente; solo llama a los métodos de la interfaz.
// =====================================================================

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Data;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        // El contexto es inyectado por DI; tiene el ciclo de vida Scoped
        // (una instancia por request HTTP).
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context)
        {
            _context = context;
        }

        // Construye una consulta paginada con filtros opcionales.
        public async Task<PagedResult<Patient>> GetPagedAsync(
            int page,
            int pageSize,
            string? name,
            string? documentNumber)
        {
            // AsNoTracking() mejora el rendimiento: EF Core no rastrea cambios
            // porque solo estamos leyendo, no vamos a hacer Update después.
            var query = _context.Patients.AsNoTracking().AsQueryable();

            // Si se envió un nombre, filtra registros donde FirstName O LastName lo contenga.
            // Contains() se traduce a SQL LIKE '%name%'.
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p =>
                    p.FirstName.Contains(name) ||
                    p.LastName.Contains(name));
            }

            // Si se envió un número de documento, busca coincidencia exacta (no LIKE).
            if (!string.IsNullOrWhiteSpace(documentNumber))
            {
                query = query.Where(p => p.DocumentNumber == documentNumber);
            }

            // Cuenta el total ANTES de paginar, para calcular el número de páginas.
            var totalRecords = await query.CountAsync();

            // Aplica orden descendente por fecha de creación (más nuevos primero),
            // luego salta los registros de páginas anteriores y toma los de esta página.
            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)  // Skip(0) en pág. 1, Skip(10) en pág. 2, etc.
                .Take(pageSize)               // Toma solo los registros de esta página.
                .ToListAsync();

            return new PagedResult<Patient>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                // Ceil: 11 registros / 10 por página = 1.1 → 2 páginas.
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                Items = items
            };
        }

        // Busca un paciente por ID. FirstOrDefaultAsync retorna null si no existe.
        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);
        }

        // Busca por combinación única de tipo y número de documento.
        // Se usa para detectar duplicados antes de crear o actualizar un paciente.
        public async Task<Patient?> GetByDocumentAsync(string documentType, string documentNumber)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p =>
                    p.DocumentType == documentType &&
                    p.DocumentNumber == documentNumber);
        }

        // Agrega el paciente al contexto y persiste los cambios en BD.
        // EF Core llena PatientId y CreatedAt después de SaveChangesAsync.
        public async Task<Patient> CreateAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient; // Ahora patient.PatientId tiene el ID generado por BD.
        }

        // Marca la entidad como modificada y persiste todos los campos en BD.
        public async Task UpdateAsync(Patient patient)
        {
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
        }

        // Marca la entidad para eliminación y persiste. La cascada elimina las Consultas.
        public async Task DeleteAsync(Patient patient)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
        }

        // Ejecuta el stored procedure directamente con FromSqlRaw.
        // Se usa SqlParameter para evitar SQL Injection.
        // AsNoTracking() porque es solo lectura (reporte/exportación).
        public async Task<List<Patient>> GetCreatedAfterAsync(DateTime date)
        {
            var param = new SqlParameter("@Date", date);

            return await _context.Patients
                .FromSqlRaw("EXEC sp_GetPatientsCreatedAfter @Date", param)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
