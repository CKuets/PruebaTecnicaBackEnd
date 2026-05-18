using PruebaTecnica.Api.Common;
using PruebaTecnica.Api.Dtos;

namespace PruebaTecnica.Api.Services
{
    public interface IMedicoService
    {
        Task<ApiResponse<List<MedicoDto>>> GetAllAsync();
        Task<ApiResponse<MedicoDto>> GetByIdAsync(int id);
        Task<ApiResponse<MedicoDto>> CreateAsync(CreateMedicoDto dto);
        Task<ApiResponse<MedicoDto>> UpdateAsync(int id, UpdateMedicoDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
