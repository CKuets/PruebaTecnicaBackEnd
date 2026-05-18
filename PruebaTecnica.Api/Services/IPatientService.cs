using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;

namespace PruebaTecnica.Api.Services
{
    // Contrato de lógica de negocio para pacientes.
    public interface IPatientService
    {
        Task<ApiResponse<PagedResult<PatientDto>>> GetPagedAsync(int page, int pageSize, string? name, string? documentNumber);
        Task<ApiResponse<PatientDto>> GetByIdAsync(int id);
        Task<ApiResponse<PatientDto>> CreateAsync(CreatePatientDto dto);
        Task<ApiResponse<PatientDto>> UpdateAsync(int id, UpdatePatientDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);

        // Consulta vía stored procedure: pacientes creados después de una fecha.
        Task<ApiResponse<List<PatientDto>>> GetCreatedAfterAsync(DateTime date);
    }
}
