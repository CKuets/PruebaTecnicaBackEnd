using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Data;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public class MedicoRepository : IMedicoRepository
    {
        private readonly AppDbContext _context;
        public MedicoRepository(AppDbContext context) => _context = context;

        public async Task<List<Medico>> GetAllAsync() =>
            await _context.Medicos.AsNoTracking().OrderBy(m => m.Nombre).ToListAsync();

        public async Task<Medico?> GetByIdAsync(int id) =>
            await _context.Medicos.FirstOrDefaultAsync(m => m.MedicoId == id);

        public async Task<Medico> CreateAsync(Medico medico)
        {
            _context.Medicos.Add(medico);
            await _context.SaveChangesAsync();
            return medico;
        }

        public async Task UpdateAsync(Medico medico)
        {
            _context.Medicos.Update(medico);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Medico medico)
        {
            _context.Medicos.Remove(medico);
            await _context.SaveChangesAsync();
        }
    }
}
