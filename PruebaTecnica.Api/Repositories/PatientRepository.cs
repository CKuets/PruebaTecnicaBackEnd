using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Data;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context) => _context = context;

        public async Task<PagedResult<Patient>> GetPagedAsync(int page, int pageSize, string? name, string? documentNumber)
        {
            // AsNoTracking mejora el rendimiento en lecturas: EF Core no rastrea cambios.
            var query = _context.Patients.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.FirstName.Contains(name) || p.LastName.Contains(name));

            if (!string.IsNullOrWhiteSpace(documentNumber))
                query = query.Where(p => p.DocumentNumber == documentNumber);

            var totalRecords = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Patient>
            {
                Page         = page,
                PageSize     = pageSize,
                TotalRecords = totalRecords,
                TotalPages   = (int)Math.Ceiling(totalRecords / (double)pageSize),
                Items        = items
            };
        }

        public async Task<Patient?> GetByIdAsync(int id) =>
            await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == id);

        public async Task<Patient?> GetByDocumentAsync(string documentType, string documentNumber) =>
            await _context.Patients.FirstOrDefaultAsync(p =>
                p.DocumentType == documentType && p.DocumentNumber == documentNumber);

        public async Task<Patient> CreateAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task UpdateAsync(Patient patient)
        {
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Patient patient)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Patient>> GetCreatedAfterAsync(DateTime date)
        {
            // SqlParameter evita SQL Injection al pasar el parámetro al stored procedure.
            var param = new SqlParameter("@Date", date);
            return await _context.Patients
                .FromSqlRaw("EXEC sp_GetPatientsCreatedAfter @Date", param)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
