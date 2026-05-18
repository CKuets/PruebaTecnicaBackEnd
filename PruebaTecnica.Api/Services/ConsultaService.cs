// =====================================================================
// ConsultaService.cs — Lógica de negocio para consultas médicas.
// Este servicio necesita 3 repositorios porque valida que tanto el
// paciente como el médico existan antes de crear o actualizar una consulta.
// =====================================================================

using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;

namespace PruebaTecnica.Api.Services
{
    public class ConsultaService : IConsultaService
    {
        // Se inyectan los tres repositorios necesarios para las validaciones cruzadas.
        private readonly IConsultaRepository _consultaRepository;
        private readonly IPatientRepository _patientRepository;   // Para verificar que el paciente existe.
        private readonly IMedicoRepository _medicoRepository;     // Para verificar que el médico existe.

        public ConsultaService(
            IConsultaRepository consultaRepository,
            IPatientRepository patientRepository,
            IMedicoRepository medicoRepository)
        {
            _consultaRepository = consultaRepository;
            _patientRepository  = patientRepository;
            _medicoRepository   = medicoRepository;
        }

        // Devuelve todas las consultas de un paciente (sin paginar, para el detalle).
        public async Task<ApiResponse<List<ConsultaDto>>> GetByPatientIdAsync(int patientId)
        {
            var consultas = await _consultaRepository.GetByPatientIdAsync(patientId);
            return ApiResponse<List<ConsultaDto>>.Ok(consultas.Select(MapToDto).ToList(), "Consultas obtenidas correctamente.");
        }

        // Lista paginada de consultas con filtros opcionales.
        public async Task<ApiResponse<PagedResult<ConsultaDto>>> GetPagedAsync(int page, int pageSize, int? patientId, int? medicoId)
        {
            // Normalización de parámetros de paginación (igual que en PatientService).
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var result = await _consultaRepository.GetPagedAsync(page, pageSize, patientId, medicoId);

            // Mapea las entidades al DTO antes de retornar.
            var response = new PagedResult<ConsultaDto>
            {
                Page         = result.Page,
                PageSize     = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages   = result.TotalPages,
                Items        = result.Items.Select(MapToDto).ToList()
            };

            return ApiResponse<PagedResult<ConsultaDto>>.Ok(response, "Consultas obtenidas correctamente.");
        }

        // Busca una consulta por ID.
        public async Task<ApiResponse<ConsultaDto>> GetByIdAsync(int id)
        {
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta is null)
                return ApiResponse<ConsultaDto>.Fail("Consulta no encontrada.");

            return ApiResponse<ConsultaDto>.Ok(MapToDto(consulta), "Consulta obtenida correctamente.");
        }

        // Crea una nueva consulta médica.
        // Valida que tanto el paciente como el médico existan antes de insertar.
        public async Task<ApiResponse<ConsultaDto>> CreateAsync(CreateConsultaDto dto)
        {
            // Validación de integridad referencial a nivel de servicio (más clara que dejar que SQL falle).
            var patient = await _patientRepository.GetByIdAsync(dto.PatientId);
            if (patient is null)
                return ApiResponse<ConsultaDto>.Fail("Paciente no encontrado.");

            var medico = await _medicoRepository.GetByIdAsync(dto.MedicoId);
            if (medico is null)
                return ApiResponse<ConsultaDto>.Fail("Médico no encontrado.");

            // Construye la entidad Consulta con los datos del DTO.
            var consulta = new Consulta
            {
                PatientId     = dto.PatientId,
                MedicoId      = dto.MedicoId,
                FechaConsulta = dto.FechaConsulta,
                Diagnostico   = dto.Diagnostico.Trim(),
                ValorConsulta = dto.ValorConsulta
            };

            var created = await _consultaRepository.CreateAsync(consulta);
            // CreateAsync ya carga la relación Medico explícitamente, por eso MapToDto puede acceder a Medico.Nombre.
            return ApiResponse<ConsultaDto>.Ok(MapToDto(created), "Consulta creada correctamente.");
        }

        // Actualiza una consulta existente (solo los campos enviados).
        public async Task<ApiResponse<ConsultaDto>> UpdateAsync(int id, UpdateConsultaDto dto)
        {
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta is null)
                return ApiResponse<ConsultaDto>.Fail("Consulta no encontrada.");

            // Si se cambia el médico, verifica que el nuevo médico exista.
            if (dto.MedicoId.HasValue)
            {
                var medico = await _medicoRepository.GetByIdAsync(dto.MedicoId.Value);
                if (medico is null)
                    return ApiResponse<ConsultaDto>.Fail("Médico no encontrado.");
                consulta.MedicoId = dto.MedicoId.Value;
                // Asigna la navegación directamente para que MapToDto pueda acceder a Medico.Nombre.
                consulta.Medico   = medico;
            }

            // Actualización parcial de los demás campos.
            if (dto.FechaConsulta.HasValue)                      consulta.FechaConsulta = dto.FechaConsulta.Value;
            if (!string.IsNullOrWhiteSpace(dto.Diagnostico))    consulta.Diagnostico   = dto.Diagnostico.Trim();
            if (dto.ValorConsulta.HasValue)                      consulta.ValorConsulta = dto.ValorConsulta.Value;

            await _consultaRepository.UpdateAsync(consulta);
            return ApiResponse<ConsultaDto>.Ok(MapToDto(consulta), "Consulta actualizada correctamente.");
        }

        // Elimina una consulta por ID.
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta is null)
                return ApiResponse<bool>.Fail("Consulta no encontrada.");

            await _consultaRepository.DeleteAsync(consulta);
            return ApiResponse<bool>.Ok(true, "Consulta eliminada correctamente.");
        }

        // Mapea la entidad Consulta al DTO de salida.
        // El operador ?. es null-safe: si Medico no se cargó retorna string.Empty.
        private static ConsultaDto MapToDto(Consulta c) => new()
        {
            ConsultaId         = c.ConsultaId,
            PatientId          = c.PatientId,
            MedicoId           = c.MedicoId,
            MedicoNombre       = c.Medico?.Nombre       ?? string.Empty, // Nombre del médico (viene del JOIN/Include).
            MedicoEspecialidad = c.Medico?.Especialidad ?? string.Empty, // Especialidad del médico.
            FechaConsulta      = c.FechaConsulta,
            Diagnostico        = c.Diagnostico,
            ValorConsulta      = c.ValorConsulta
        };
    }
}
