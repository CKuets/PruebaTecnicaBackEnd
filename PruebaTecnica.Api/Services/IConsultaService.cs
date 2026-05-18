using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;

namespace PruebaTecnica.Api.Services
{
    public interface IConsultaService
    {
        Task<ApiResponse<List<ConsultaDto>>> GetByPatientIdAsync(int patientId);
        Task<ApiResponse<PagedResult<ConsultaDto>>> GetPagedAsync(int page, int pageSize, int? patientId, int? medicoId);
        Task<ApiResponse<ConsultaDto>> GetByIdAsync(int id);
        Task<ApiResponse<ConsultaDto>> CreateAsync(CreateConsultaDto dto);
        Task<ApiResponse<ConsultaDto>> UpdateAsync(int id, UpdateConsultaDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
