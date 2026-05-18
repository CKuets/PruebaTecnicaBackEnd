// =====================================================================
// MedicoService.cs — Lógica de negocio para médicos.
// Sigue el mismo patrón que PatientService: valida, transforma y delega.
// =====================================================================

using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;

namespace PruebaTecnica.Api.Services
{
    public class MedicoService : IMedicoService
    {
        private readonly IMedicoRepository _repository;

        public MedicoService(IMedicoRepository repository)
        {
            _repository = repository;
        }

        // Retorna todos los médicos mapeados a DTO, ordenados por nombre (el orden lo aplica el repo).
        public async Task<ApiResponse<List<MedicoDto>>> GetAllAsync()
        {
            var medicos = await _repository.GetAllAsync();
            // Select(MapToDto) transforma cada entidad Medico en un MedicoDto.
            return ApiResponse<List<MedicoDto>>.Ok(medicos.Select(MapToDto).ToList(), "Médicos consultados correctamente.");
        }

        // Busca un médico por ID. Retorna Fail si no existe (el controlador devuelve 404).
        public async Task<ApiResponse<MedicoDto>> GetByIdAsync(int id)
        {
            var medico = await _repository.GetByIdAsync(id);
            if (medico is null)
                return ApiResponse<MedicoDto>.Fail("Médico no encontrado.");

            return ApiResponse<MedicoDto>.Ok(MapToDto(medico), "Médico consultado correctamente.");
        }

        // Crea un médico nuevo. El DTO solo tiene Nombre y Especialidad (ambos requeridos).
        public async Task<ApiResponse<MedicoDto>> CreateAsync(CreateMedicoDto dto)
        {
            var medico = new Medico
            {
                Nombre       = dto.Nombre.Trim(),       // Elimina espacios al inicio y al final.
                Especialidad = dto.Especialidad.Trim()
            };

            var created = await _repository.CreateAsync(medico);
            return ApiResponse<MedicoDto>.Ok(MapToDto(created), "Médico creado correctamente.");
        }

        // Actualiza nombre y/o especialidad. Solo modifica los campos que vienen con valor.
        public async Task<ApiResponse<MedicoDto>> UpdateAsync(int id, UpdateMedicoDto dto)
        {
            var medico = await _repository.GetByIdAsync(id);
            if (medico is null)
                return ApiResponse<MedicoDto>.Fail("Médico no encontrado.");

            // Actualización parcial: solo actualiza si el campo tiene un valor no vacío.
            if (!string.IsNullOrWhiteSpace(dto.Nombre))       medico.Nombre       = dto.Nombre.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Especialidad)) medico.Especialidad = dto.Especialidad.Trim();

            await _repository.UpdateAsync(medico);
            return ApiResponse<MedicoDto>.Ok(MapToDto(medico), "Médico actualizado correctamente.");
        }

        // Elimina un médico. Si tiene consultas asociadas, el repositorio lanzará
        // una excepción por la restricción RESTRICT de SQL Server (no se maneja aquí
        // porque el error lo captura el interceptor global de Angular en el frontend).
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var medico = await _repository.GetByIdAsync(id);
            if (medico is null)
                return ApiResponse<bool>.Fail("Médico no encontrado.");

            await _repository.DeleteAsync(medico);
            return ApiResponse<bool>.Ok(true, "Médico eliminado correctamente.");
        }

        // Mapea la entidad Medico al DTO que se expone en la API.
        private static MedicoDto MapToDto(Medico m) => new()
        {
            MedicoId     = m.MedicoId,
            Nombre       = m.Nombre,
            Especialidad = m.Especialidad
        };
    }
}
