using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public interface IConsultaRepository
    {
        Task<List<Consulta>> GetByPatientIdAsync(int patientId);
        Task<PagedResult<Consulta>> GetPagedAsync(int page, int pageSize, int? patientId, int? medicoId);
        Task<Consulta?> GetByIdAsync(int id);
        Task<Consulta> CreateAsync(Consulta consulta);
        Task UpdateAsync(Consulta consulta);
        Task DeleteAsync(Consulta consulta);
    }
}
