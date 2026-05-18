using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Api.Repositories;

namespace PruebaTecnica.Api.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repository;

        public PatientService(IPatientRepository repository) => _repository = repository;

        public async Task<ApiResponse<PagedResult<PatientDto>>> GetPagedAsync(int page, int pageSize, string? name, string? documentNumber)
        {
            // Normalización defensiva: evita pageSize=500 que traería miles de registros.
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var result = await _repository.GetPagedAsync(page, pageSize, name, documentNumber);
            var response = new PagedResult<PatientDto>
            {
                Page = result.Page, PageSize = result.PageSize,
                TotalRecords = result.TotalRecords, TotalPages = result.TotalPages,
                Items = result.Items.Select(MapToDto).ToList()
            };
            return ApiResponse<PagedResult<PatientDto>>.Ok(response, "Pacientes consultados correctamente.");
        }

        public async Task<ApiResponse<PatientDto>> GetByIdAsync(int id)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient is null) return ApiResponse<PatientDto>.Fail("Paciente no encontrado.");
            return ApiResponse<PatientDto>.Ok(MapToDto(patient), "Paciente consultado correctamente.");
        }

        public async Task<ApiResponse<PatientDto>> CreateAsync(CreatePatientDto dto)
        {
            var existing = await _repository.GetByDocumentAsync(dto.DocumentType.Trim(), dto.DocumentNumber.Trim());
            if (existing is not null)
                return ApiResponse<PatientDto>.Fail($"Ya existe un paciente con el documento {dto.DocumentType} {dto.DocumentNumber}.");

            if (dto.BirthDate.Date > DateTime.UtcNow.Date)
                return ApiResponse<PatientDto>.Fail("La fecha de nacimiento no puede ser una fecha futura.");

            var patient = new Patient
            {
                DocumentType   = dto.DocumentType.Trim().ToUpper(),
                DocumentNumber = dto.DocumentNumber.Trim(),
                FirstName      = dto.FirstName.Trim(),
                LastName       = dto.LastName.Trim(),
                BirthDate      = dto.BirthDate.Date,
                PhoneNumber    = dto.PhoneNumber?.Trim(),
                Email          = dto.Email?.Trim().ToLower()
            };

            var created = await _repository.CreateAsync(patient);
            return ApiResponse<PatientDto>.Ok(MapToDto(created), "Paciente creado correctamente.");
        }

        public async Task<ApiResponse<PatientDto>> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient is null) return ApiResponse<PatientDto>.Fail("Paciente no encontrado.");

            var newDocType   = dto.DocumentType?.Trim().ToUpper() ?? patient.DocumentType;
            var newDocNumber = dto.DocumentNumber?.Trim()          ?? patient.DocumentNumber;

            if (newDocType != patient.DocumentType || newDocNumber != patient.DocumentNumber)
            {
                var existing = await _repository.GetByDocumentAsync(newDocType, newDocNumber);
                if (existing is not null && existing.PatientId != id)
                    return ApiResponse<PatientDto>.Fail($"Ya existe otro paciente con el documento {newDocType} {newDocNumber}.");
            }

            if (dto.BirthDate.HasValue && dto.BirthDate.Value.Date > DateTime.UtcNow.Date)
                return ApiResponse<PatientDto>.Fail("La fecha de nacimiento no puede ser una fecha futura.");

            // Solo actualiza los campos que vienen con valor; evita sobreescribir con null accidentalmente.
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

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient is null) return ApiResponse<bool>.Fail("Paciente no encontrado.");
            await _repository.DeleteAsync(patient);
            return ApiResponse<bool>.Ok(true, "Paciente eliminado correctamente.");
        }

        public async Task<ApiResponse<List<PatientDto>>> GetCreatedAfterAsync(DateTime date)
        {
            var patients = await _repository.GetCreatedAfterAsync(date);
            return ApiResponse<List<PatientDto>>.Ok(patients.Select(MapToDto).ToList(), $"Pacientes creados después de {date:yyyy-MM-dd}.");
        }

        private static PatientDto MapToDto(Patient p) => new()
        {
            PatientId = p.PatientId, DocumentType = p.DocumentType, DocumentNumber = p.DocumentNumber,
            FirstName = p.FirstName, LastName = p.LastName, BirthDate = p.BirthDate,
            PhoneNumber = p.PhoneNumber, Email = p.Email, CreatedAt = p.CreatedAt
        };
    }
}
