using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;

namespace PruebaTecnica.Api.Services
{
    public class MedicoService : IMedicoService
    {
        private readonly IMedicoRepository _repository;
        public MedicoService(IMedicoRepository repository) => _repository = repository;

        public async Task<ApiResponse<List<MedicoDto>>> GetAllAsync()
        {
            var medicos = await _repository.GetAllAsync();
            return ApiResponse<List<MedicoDto>>.Ok(medicos.Select(MapToDto).ToList(), "Médicos consultados correctamente.");
        }

        public async Task<ApiResponse<MedicoDto>> GetByIdAsync(int id)
        {
            var medico = await _repository.GetByIdAsync(id);
            if (medico is null) return ApiResponse<MedicoDto>.Fail("Médico no encontrado.");
            return ApiResponse<MedicoDto>.Ok(MapToDto(medico), "Médico consultado correctamente.");
        }

        public async Task<ApiResponse<MedicoDto>> CreateAsync(CreateMedicoDto dto)
        {
            var medico = new Medico { Nombre = dto.Nombre.Trim(), Especialidad = dto.Especialidad.Trim() };
            var created = await _repository.CreateAsync(medico);
            return ApiResponse<MedicoDto>.Ok(MapToDto(created), "Médico creado correctamente.");
        }

        public async Task<ApiResponse<MedicoDto>> UpdateAsync(int id, UpdateMedicoDto dto)
        {
            var medico = await _repository.GetByIdAsync(id);
            if (medico is null) return ApiResponse<MedicoDto>.Fail("Médico no encontrado.");

            if (!string.IsNullOrWhiteSpace(dto.Nombre))       medico.Nombre       = dto.Nombre.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Especialidad)) medico.Especialidad = dto.Especialidad.Trim();

            await _repository.UpdateAsync(medico);
            return ApiResponse<MedicoDto>.Ok(MapToDto(medico), "Médico actualizado correctamente.");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var medico = await _repository.GetByIdAsync(id);
            if (medico is null) return ApiResponse<bool>.Fail("Médico no encontrado.");
            await _repository.DeleteAsync(medico);
            return ApiResponse<bool>.Ok(true, "Médico eliminado correctamente.");
        }

        private static MedicoDto MapToDto(Medico m) => new() { MedicoId = m.MedicoId, Nombre = m.Nombre, Especialidad = m.Especialidad };
    }
}
