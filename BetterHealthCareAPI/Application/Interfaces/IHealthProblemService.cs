using BetterHealthCareAPI.Application.Dto;

namespace BetterHealthCareAPI.Application.Interfaces
{
    public interface IHealthProblemService
    {
        Task<IEnumerable<HealthProblemDto>> GetByPatientAsync(int patientId);
        Task<HealthProblemDto?> GetByIdAsync(int patientId, int problemId);
        Task<int> CreateAsync(int patientId, CreateHealthProblemDto dto);
        Task<bool> UpdateAsync(int patientId, int problemId, CreateHealthProblemDto dto);
        Task<bool> DeleteAsync(int patientId, int problemId);
    }
}
