using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public interface IPatientRepository
    {
        Task<PagedResult<Patient>> GetPagedAsync(int page, int pageSize, string? name, string? documentNumber);
        Task<Patient?> GetByIdAsync(int id);
        // Se usa para validar duplicados antes de crear o actualizar.
        Task<Patient?> GetByDocumentAsync(string documentType, string documentNumber);
        Task<Patient> CreateAsync(Patient patient);
        Task UpdateAsync(Patient patient);
        Task DeleteAsync(Patient patient);
        Task<List<Patient>> GetCreatedAfterAsync(DateTime date); // Ejecuta sp_GetPatientsCreatedAfter.
    }
}
