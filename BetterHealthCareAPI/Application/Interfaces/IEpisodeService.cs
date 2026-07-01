using BetterHealthCareAPI.Application.Dto;

namespace BetterHealthCareAPI.Application.Interfaces
{
    public interface IEpisodeService
    {
        Task<IEnumerable<EpisodeDto>> GetByPatientAsync(int patientId);
        Task<EpisodeDto?> GetByIdAsync(int patientId, int episodeId);
        Task<int> CreateAsync(int patientId, CreateEpisodeDto dto);
        Task<bool> DeleteAsync(int patientId, int episodeId);

        // SOAP — upsert: creates if absent, replaces if exists
        Task<SoapDto?> GetSoapAsync(int episodeId);
        Task<bool> UpsertSoapAsync(int episodeId, CreateSoapDto dto);

        // Files attached to an episode
        Task<IEnumerable<MedicalFileDto>> GetFilesAsync(int episodeId);
        Task<bool> AttachFileAsync(int episodeId, int fileId);
        Task<bool> DetachFileAsync(int episodeId, int fileId);
    }
}
