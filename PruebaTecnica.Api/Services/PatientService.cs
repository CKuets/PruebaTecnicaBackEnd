// =====================================================================
// PatientService.cs — Capa de lógica de negocio para pacientes.
// Aquí viven todas las reglas: validaciones, transformaciones y
// decisiones que NO corresponden a la BD ni al controlador HTTP.
// El controlador delega aquí; el servicio delega al repositorio.
// =====================================================================

using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;

namespace PruebaTecnica.Api.Services
{
    public class PatientService : IPatientService
    {
        // El repositorio es inyectado por DI. En los tests se reemplaza por un Mock.
        private readonly IPatientRepository _repository;

        public PatientService(IPatientRepository repository)
        {
            _repository = repository;
        }

        // Retorna una página de pacientes con filtros opcionales.
        // Normaliza parámetros inválidos (page=0→1, pageSize=200→100) antes de ir a BD.
        public async Task<ApiResponse<PagedResult<PatientDto>>> GetPagedAsync(
            int page,
            int pageSize,
            string? name,
            string? documentNumber)
        {
            // Normalización defensiva de parámetros de paginación.
            if (page <= 0) page = 1;             // La página mínima es 1.
            if (pageSize <= 0) pageSize = 10;    // El tamaño mínimo es 10.
            if (pageSize > 100) pageSize = 100;  // Limitamos a 100 para proteger el servidor.

            var result = await _repository.GetPagedAsync(page, pageSize, name, documentNumber);

            // Convierte las entidades Patient a PatientDto (nunca se exponen entidades directamente).
            var response = new PagedResult<PatientDto>
            {
                Page = result.Page,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = result.TotalPages,
                Items = result.Items.Select(MapToDto).ToList()
            };

            return ApiResponse<PagedResult<PatientDto>>.Ok(response, "Pacientes consultados correctamente.");
        }

        // Busca un paciente por ID. Retorna Fail si no existe.
        public async Task<ApiResponse<PatientDto>> GetByIdAsync(int id)
        {
            var patient = await _repository.GetByIdAsync(id);

            // Si no se encontró, se retorna Fail (el controlador devolverá 404).
            if (patient is null)
                return ApiResponse<PatientDto>.Fail("Paciente no encontrado.");

            return ApiResponse<PatientDto>.Ok(MapToDto(patient), "Paciente consultado correctamente.");
        }

        // Crea un nuevo paciente aplicando validaciones de negocio.
        public async Task<ApiResponse<PatientDto>> CreateAsync(CreatePatientDto dto)
        {
            // Regla 1: No puede existir otro paciente con el mismo tipo+número de documento.
            var existing = await _repository.GetByDocumentAsync(
                dto.DocumentType.Trim(),
                dto.DocumentNumber.Trim());

            if (existing is not null)
                return ApiResponse<PatientDto>.Fail(
                    $"Ya existe un paciente con el documento {dto.DocumentType} {dto.DocumentNumber}.");

            // Regla 2: La fecha de nacimiento no puede ser en el futuro.
            if (dto.BirthDate.Date > DateTime.UtcNow.Date)
                return ApiResponse<PatientDto>.Fail("La fecha de nacimiento no puede ser una fecha futura.");

            // Mapea el DTO de entrada a la entidad Patient, normalizando los datos.
            var patient = new Patient
            {
                DocumentType   = dto.DocumentType.Trim().ToUpper(),   // Siempre en mayúsculas (CC, TI...).
                DocumentNumber = dto.DocumentNumber.Trim(),
                FirstName      = dto.FirstName.Trim(),
                LastName       = dto.LastName.Trim(),
                BirthDate      = dto.BirthDate.Date,                  // Solo la fecha, sin hora.
                PhoneNumber    = dto.PhoneNumber?.Trim(),              // null si no viene.
                Email          = dto.Email?.Trim().ToLower()           // Siempre en minúsculas.
            };

            var created = await _repository.CreateAsync(patient);
            return ApiResponse<PatientDto>.Ok(MapToDto(created), "Paciente creado correctamente.");
        }

        // Actualiza un paciente existente. Solo modifica los campos que vienen con valor
        // (PUT parcial): si el frontend omite un campo, no se sobreescribe con null.
        public async Task<ApiResponse<PatientDto>> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await _repository.GetByIdAsync(id);

            if (patient is null)
                return ApiResponse<PatientDto>.Fail("Paciente no encontrado.");

            // Calcula los nuevos valores del documento para verificar duplicados.
            // Si el DTO no trae un nuevo valor, usa el actual de la entidad.
            var newDocType   = dto.DocumentType?.Trim().ToUpper()   ?? patient.DocumentType;
            var newDocNumber = dto.DocumentNumber?.Trim()            ?? patient.DocumentNumber;

            // Solo verifica duplicado si el documento efectivamente cambió.
            if (newDocType != patient.DocumentType || newDocNumber != patient.DocumentNumber)
            {
                var existing = await _repository.GetByDocumentAsync(newDocType, newDocNumber);
                // Si existe otro paciente diferente con ese documento, rechaza la operación.
                if (existing is not null && existing.PatientId != id)
                    return ApiResponse<PatientDto>.Fail(
                        $"Ya existe otro paciente con el documento {newDocType} {newDocNumber}.");
            }

            // Validación de fecha futura si se envió una nueva fecha de nacimiento.
            if (dto.BirthDate.HasValue && dto.BirthDate.Value.Date > DateTime.UtcNow.Date)
                return ApiResponse<PatientDto>.Fail("La fecha de nacimiento no puede ser una fecha futura.");

            // Actualización selectiva: solo se modifica cada campo si viene con un valor válido.
            if (!string.IsNullOrWhiteSpace(dto.DocumentType))   patient.DocumentType   = dto.DocumentType.Trim().ToUpper();
            if (!string.IsNullOrWhiteSpace(dto.DocumentNumber)) patient.DocumentNumber = dto.DocumentNumber.Trim();
            if (!string.IsNullOrWhiteSpace(dto.FirstName))      patient.FirstName      = dto.FirstName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.LastName))       patient.LastName       = dto.LastName.Trim();
            if (dto.BirthDate.HasValue)                         patient.BirthDate      = dto.BirthDate.Value.Date;
            if (dto.PhoneNumber is not null)                     patient.PhoneNumber    = dto.PhoneNumber.Trim();
            if (dto.Email is not null)                           patient.Email          = dto.Email.Trim().ToLower();

            await _repository.UpdateAsync(patient);
            return ApiResponse<PatientDto>.Ok(MapToDto(patient), "Paciente actualizado correctamente.");
        }

        // Elimina un paciente. La cascada en BD elimina también sus Consultas.
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var patient = await _repository.GetByIdAsync(id);

            if (patient is null)
                return ApiResponse<bool>.Fail("Paciente no encontrado.");

            await _repository.DeleteAsync(patient);
            return ApiResponse<bool>.Ok(true, "Paciente eliminado correctamente.");
        }

        // Llama al stored procedure para el reporte/exportación CSV del frontend.
        public async Task<ApiResponse<List<PatientDto>>> GetCreatedAfterAsync(DateTime date)
        {
            var patients = await _repository.GetCreatedAfterAsync(date);
            var dtos = patients.Select(MapToDto).ToList();
            return ApiResponse<List<PatientDto>>.Ok(dtos, $"Pacientes creados después de {date:yyyy-MM-dd}.");
        }

        // Método privado de mapeo: convierte la entidad Patient (modelo de BD)
        // al PatientDto (lo que se expone en la API). Nunca se exponen entidades
        // directamente para no filtrar datos internos ni crear dependencias.
        private static PatientDto MapToDto(Patient p) => new()
        {
            PatientId      = p.PatientId,
            DocumentType   = p.DocumentType,
            DocumentNumber = p.DocumentNumber,
            FirstName      = p.FirstName,
            LastName       = p.LastName,
            BirthDate      = p.BirthDate,
            PhoneNumber    = p.PhoneNumber,
            Email          = p.Email,
            CreatedAt      = p.CreatedAt
        };
    }
}
