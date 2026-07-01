using BetterHealthCareAPI.Application.Dto;

namespace BetterHealthCareAPI.Application.Interfaces
{
    public interface IHealthProfessionalService
    {
        Task<IEnumerable<HealthProfessionalDto>> GetAllAsync();
        Task<HealthProfessionalDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateHealthProfessionalDto dto);
        Task<bool> UpdateAsync(int id, CreateHealthProfessionalDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
