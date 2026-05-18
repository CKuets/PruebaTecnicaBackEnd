using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public interface IMedicoRepository
    {
        Task<List<Medico>> GetAllAsync();
        Task<Medico?> GetByIdAsync(int id);
        Task<Medico> CreateAsync(Medico medico);
        Task UpdateAsync(Medico medico);
        Task DeleteAsync(Medico medico);
    }
}
