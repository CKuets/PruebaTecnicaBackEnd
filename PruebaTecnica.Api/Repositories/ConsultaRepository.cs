using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Data;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public class ConsultaRepository : IConsultaRepository
    {
        private readonly AppDbContext _context;
        public ConsultaRepository(AppDbContext context) => _context = context;

        public async Task<List<Consulta>> GetByPatientIdAsync(int patientId) =>
            await _context.Consultas
                .AsNoTracking()
                .Include(c => c.Medico)
                .Where(c => c.PatientId == patientId)
                .OrderByDescending(c => c.FechaConsulta)
                .ToListAsync();

        public async Task<PagedResult<Consulta>> GetPagedAsync(int page, int pageSize, int? patientId, int? medicoId)
        {
            var query = _context.Consultas.AsNoTracking().Include(c => c.Medico).AsQueryable();

            if (patientId.HasValue) query = query.Where(c => c.PatientId == patientId.Value);
            if (medicoId.HasValue)  query = query.Where(c => c.MedicoId  == medicoId.Value);

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(c => c.FechaConsulta)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<Consulta>
            {
                Page = page, PageSize = pageSize, TotalRecords = total,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize), Items = items
            };
        }

        public async Task<Consulta?> GetByIdAsync(int id) =>
            await _context.Consultas
                .Include(c => c.Medico)
                .Include(c => c.Patient)
                .FirstOrDefaultAsync(c => c.ConsultaId == id);

        public async Task<Consulta> CreateAsync(Consulta consulta)
        {
            _context.Consultas.Add(consulta);
            await _context.SaveChangesAsync();
            // La entidad recién insertada no tiene la navegación Medico cargada (solo MedicoId).
            // LoadAsync la trae de BD para que el MapToDto pueda acceder a Medico.Nombre.
            await _context.Entry(consulta).Reference(c => c.Medico).LoadAsync();
            return consulta;
        }

        public async Task UpdateAsync(Consulta consulta)
        {
            _context.Consultas.Update(consulta);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Consulta consulta)
        {
            _context.Consultas.Remove(consulta);
            await _context.SaveChangesAsync();
        }
    }
}
