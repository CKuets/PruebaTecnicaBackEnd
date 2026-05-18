// =====================================================================
// MedicoRepository.cs — Acceso a datos de médicos con EF Core.
// Operaciones simples de CRUD sin lógica de negocio.
// =====================================================================

using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Data;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public class MedicoRepository : IMedicoRepository
    {
        private readonly AppDbContext _context;

        public MedicoRepository(AppDbContext context)
        {
            _context = context;
        }

        // Devuelve todos los médicos ordenados alfabéticamente por nombre.
        // AsNoTracking() mejora el rendimiento en lecturas (no se rastrea cambios).
        public async Task<List<Medico>> GetAllAsync()
        {
            return await _context.Medicos
                .AsNoTracking()
                .OrderBy(m => m.Nombre)
                .ToListAsync();
        }

        // Busca un médico por su ID. Retorna null si no existe.
        // Sin AsNoTracking porque puede necesitarse para Update posterior.
        public async Task<Medico?> GetByIdAsync(int id)
        {
            return await _context.Medicos
                .FirstOrDefaultAsync(m => m.MedicoId == id);
        }

        // Inserta el médico en la BD. Después de SaveChangesAsync,
        // medico.MedicoId tiene el ID asignado por IDENTITY.
        public async Task<Medico> CreateAsync(Medico medico)
        {
            _context.Medicos.Add(medico);
            await _context.SaveChangesAsync();
            return medico;
        }

        // Marca todos los campos del médico como modificados y persiste en BD.
        public async Task UpdateAsync(Medico medico)
        {
            _context.Medicos.Update(medico);
            await _context.SaveChangesAsync();
        }

        // Elimina el médico. Si tiene consultas, SQL Server lanza un error
        // por la restricción RESTRICT (configurada en AppDbContext).
        public async Task DeleteAsync(Medico medico)
        {
            _context.Medicos.Remove(medico);
            await _context.SaveChangesAsync();
        }
    }
}
