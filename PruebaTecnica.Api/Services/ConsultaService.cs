using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;

namespace PruebaTecnica.Api.Services
{
    public class ConsultaService : IConsultaService
    {
        private readonly IConsultaRepository _consultaRepository;
        private readonly IPatientRepository  _patientRepository;
        private readonly IMedicoRepository   _medicoRepository;

        public ConsultaService(IConsultaRepository consultaRepository, IPatientRepository patientRepository, IMedicoRepository medicoRepository)
        {
            _consultaRepository = consultaRepository;
            _patientRepository  = patientRepository;
            _medicoRepository   = medicoRepository;
        }

        public async Task<ApiResponse<List<ConsultaDto>>> GetByPatientIdAsync(int patientId)
        {
            var consultas = await _consultaRepository.GetByPatientIdAsync(patientId);
            return ApiResponse<List<ConsultaDto>>.Ok(consultas.Select(MapToDto).ToList(), "Consultas obtenidas correctamente.");
        }

        public async Task<ApiResponse<PagedResult<ConsultaDto>>> GetPagedAsync(int page, int pageSize, int? patientId, int? medicoId)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var result = await _consultaRepository.GetPagedAsync(page, pageSize, patientId, medicoId);
            var response = new PagedResult<ConsultaDto>
            {
                Page = result.Page, PageSize = result.PageSize,
                TotalRecords = result.TotalRecords, TotalPages = result.TotalPages,
                Items = result.Items.Select(MapToDto).ToList()
            };
            return ApiResponse<PagedResult<ConsultaDto>>.Ok(response, "Consultas obtenidas correctamente.");
        }

        public async Task<ApiResponse<ConsultaDto>> GetByIdAsync(int id)
        {
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta is null) return ApiResponse<ConsultaDto>.Fail("Consulta no encontrada.");
            return ApiResponse<ConsultaDto>.Ok(MapToDto(consulta), "Consulta obtenida correctamente.");
        }

        public async Task<ApiResponse<ConsultaDto>> CreateAsync(CreateConsultaDto dto)
        {
            // Validación explícita de FKs para dar mensajes claros en lugar de dejar que SQL falle.
            if (await _patientRepository.GetByIdAsync(dto.PatientId) is null)
                return ApiResponse<ConsultaDto>.Fail("Paciente no encontrado.");

            if (await _medicoRepository.GetByIdAsync(dto.MedicoId) is null)
                return ApiResponse<ConsultaDto>.Fail("Médico no encontrado.");

            var consulta = new Consulta
            {
                PatientId = dto.PatientId, MedicoId = dto.MedicoId,
                FechaConsulta = dto.FechaConsulta,
                Diagnostico   = dto.Diagnostico.Trim(),
                ValorConsulta = dto.ValorConsulta
            };

            var created = await _consultaRepository.CreateAsync(consulta);
            return ApiResponse<ConsultaDto>.Ok(MapToDto(created), "Consulta creada correctamente.");
        }

        public async Task<ApiResponse<ConsultaDto>> UpdateAsync(int id, UpdateConsultaDto dto)
        {
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta is null) return ApiResponse<ConsultaDto>.Fail("Consulta no encontrada.");

            if (dto.MedicoId.HasValue)
            {
                var medico = await _medicoRepository.GetByIdAsync(dto.MedicoId.Value);
                if (medico is null) return ApiResponse<ConsultaDto>.Fail("Médico no encontrado.");
                consulta.MedicoId = dto.MedicoId.Value;
                consulta.Medico   = medico; // Asigna la navegación para que MapToDto acceda a Medico.Nombre.
            }

            if (dto.FechaConsulta.HasValue)                   consulta.FechaConsulta = dto.FechaConsulta.Value;
            if (!string.IsNullOrWhiteSpace(dto.Diagnostico)) consulta.Diagnostico   = dto.Diagnostico.Trim();
            if (dto.ValorConsulta.HasValue)                   consulta.ValorConsulta = dto.ValorConsulta.Value;

            await _consultaRepository.UpdateAsync(consulta);
            return ApiResponse<ConsultaDto>.Ok(MapToDto(consulta), "Consulta actualizada correctamente.");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta is null) return ApiResponse<bool>.Fail("Consulta no encontrada.");
            await _consultaRepository.DeleteAsync(consulta);
            return ApiResponse<bool>.Ok(true, "Consulta eliminada correctamente.");
        }

        private static ConsultaDto MapToDto(Consulta c) => new()
        {
            ConsultaId         = c.ConsultaId,
            PatientId          = c.PatientId,
            MedicoId           = c.MedicoId,
            MedicoNombre       = c.Medico?.Nombre       ?? string.Empty,
            MedicoEspecialidad = c.Medico?.Especialidad ?? string.Empty,
            FechaConsulta      = c.FechaConsulta,
            Diagnostico        = c.Diagnostico,
            ValorConsulta      = c.ValorConsulta
        };
    }
}
