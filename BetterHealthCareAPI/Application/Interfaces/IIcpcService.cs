using BetterHealthCareAPI.Application.Dto;

namespace BetterHealthCareAPI.Application.Interfaces
{
    public interface IIcpcService
    {
        Task<IEnumerable<IcpcDto>> GetAllAsync();
        Task<IEnumerable<IcpcDto>> GetByCategoryAsync(char category);
        Task<IcpcDto?> GetByCodeAsync(string code);
    }
}
