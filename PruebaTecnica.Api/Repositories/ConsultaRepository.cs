// =====================================================================
// ConsultaRepository.cs — Acceso a datos de consultas con EF Core.
// Incluye relaciones con Medico y Patient mediante Include() para
// evitar el problema N+1 (no hacer una query extra por cada consulta).
// =====================================================================

using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Data;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Repositories
{
    public class ConsultaRepository : IConsultaRepository
    {
        private readonly AppDbContext _context;

        public ConsultaRepository(AppDbContext context)
        {
            _context = context;
        }

        // Devuelve todas las consultas de un paciente específico, ordenadas de más reciente a más antigua.
        // Include(c => c.Medico) hace un JOIN con Medicos para traer nombre y especialidad en una sola query.
        public async Task<List<Consulta>> GetByPatientIdAsync(int patientId)
        {
            return await _context.Consultas
                .AsNoTracking()
                .Include(c => c.Medico)   // JOIN implícito a la tabla Medicos.
                .Where(c => c.PatientId == patientId)
                .OrderByDescending(c => c.FechaConsulta)
                .ToListAsync();
        }

        // Lista paginada de consultas con filtros opcionales por paciente y/o médico.
        public async Task<PagedResult<Consulta>> GetPagedAsync(int page, int pageSize, int? patientId, int? medicoId)
        {
            // Include para traer el nombre del médico junto con cada consulta.
            var query = _context.Consultas.AsNoTracking().Include(c => c.Medico).AsQueryable();

            // Filtra por paciente si se proporcionó el parámetro.
            if (patientId.HasValue)
                query = query.Where(c => c.PatientId == patientId.Value);

            // Filtra por médico si se proporcionó el parámetro.
            if (medicoId.HasValue)
                query = query.Where(c => c.MedicoId == medicoId.Value);

            // Cuenta total antes de paginar (para calcular TotalPages).
            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.FechaConsulta)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Consulta>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = total,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize),
                Items = items
            };
        }

        // Busca una consulta por ID incluyendo tanto el médico como el paciente.
        // Se usa para editar o eliminar una consulta específica.
        public async Task<Consulta?> GetByIdAsync(int id)
        {
            return await _context.Consultas
                .Include(c => c.Medico)   // Trae los datos del médico.
                .Include(c => c.Patient)  // Trae los datos del paciente.
                .FirstOrDefaultAsync(c => c.ConsultaId == id);
        }

        // Crea la consulta en BD y luego carga la relación con Medico explícitamente.
        // Esto es necesario porque la consulta recién insertada no tiene la navegación
        // Medico cargada (solo tiene MedicoId). Con LoadAsync la traemos de BD
        // para que el MapToDto pueda acceder a Medico.Nombre y Medico.Especialidad.
        public async Task<Consulta> CreateAsync(Consulta consulta)
        {
            _context.Consultas.Add(consulta);
            await _context.SaveChangesAsync();
            // Carga la propiedad de navegación Medico justo después de insertar.
            await _context.Entry(consulta).Reference(c => c.Medico).LoadAsync();
            return consulta;
        }

        // Persiste los cambios sobre una consulta existente.
        public async Task UpdateAsync(Consulta consulta)
        {
            _context.Consultas.Update(consulta);
            await _context.SaveChangesAsync();
        }

        // Elimina la consulta de la BD.
        public async Task DeleteAsync(Consulta consulta)
        {
            _context.Consultas.Remove(consulta);
            await _context.SaveChangesAsync();
        }
    }
}
