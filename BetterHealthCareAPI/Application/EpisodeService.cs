using AutoMapper;
using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using BetterHealthCareAPI.Domain.Models;
using BetterHealthCareAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BetterHealthCareAPI.Application
{
    public class EpisodeService : IEpisodeService
    {
        private readonly BetterHealthCareDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<EpisodeService> _logger;

        public EpisodeService(BetterHealthCareDbContext context,
                              IMapper mapper,
                              ILogger<EpisodeService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<EpisodeDto>> GetByPatientAsync(int patientId)
        {
            var episodes = await _context.Episodes
                .Include(e => e.CreatedBy)
                .Include(e => e.Soap)
                .Include(e => e.Files)
                .Where(e => e.PatientId == patientId)
                .OrderByDescending(e => e.Date)
                .ToListAsync();

            return _mapper.Map<List<EpisodeDto>>(episodes);
        }

        public async Task<EpisodeDto?> GetByIdAsync(int patientId, int episodeId)
        {
            var episode = await _context.Episodes
                .Include(e => e.CreatedBy)
                .Include(e => e.Soap)
                .Include(e => e.Files)
                .FirstOrDefaultAsync(e => e.Id == episodeId && e.PatientId == patientId);

            return episode == null ? null : _mapper.Map<EpisodeDto>(episode);
        }

        public async Task<int> CreateAsync(int patientId, CreateEpisodeDto dto)
        {
            var episode = _mapper.Map<Episode>(dto);
            episode.PatientId = patientId;
            _context.Episodes.Add(episode);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created episode {Id} for patient {PatientId}", episode.Id, patientId);
            return episode.Id;
        }

        public async Task<bool> DeleteAsync(int patientId, int episodeId)
        {
            var episode = await _context.Episodes
                .FirstOrDefaultAsync(e => e.Id == episodeId && e.PatientId == patientId);

            if (episode == null) return false;

            _context.Episodes.Remove(episode);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted episode {Id}", episodeId);
            return true;
        }

        public async Task<SoapDto?> GetSoapAsync(int episodeId)
        {
            var soap = await _context.Soaps.FirstOrDefaultAsync(s => s.EpisodeId == episodeId);
            return soap == null ? null : _mapper.Map<SoapDto>(soap);
        }

        public async Task<bool> UpsertSoapAsync(int episodeId, CreateSoapDto dto)
        {
            var episodeExists = await _context.Episodes.AnyAsync(e => e.Id == episodeId);
            if (!episodeExists) return false;

            var soap = await _context.Soaps.FirstOrDefaultAsync(s => s.EpisodeId == episodeId);

            if (soap == null)
            {
                soap = _mapper.Map<Soap>(dto);
                soap.EpisodeId = episodeId;
                _context.Soaps.Add(soap);
            }
            else
            {
                _mapper.Map(dto, soap);
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Upserted SOAP for episode {EpisodeId}", episodeId);
            return true;
        }

        public async Task<IEnumerable<MedicalFileDto>> GetFilesAsync(int episodeId)
        {
            var files = await _context.MedicalFiles
                .Where(f => f.EpisodeId == episodeId)
                .ToListAsync();

            return _mapper.Map<List<MedicalFileDto>>(files);
        }

        public async Task<bool> AttachFileAsync(int episodeId, int fileId)
        {
            var file = await _context.MedicalFiles.FindAsync(fileId);
            if (file == null) return false;

            file.EpisodeId = episodeId;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Attached file {FileId} to episode {EpisodeId}", fileId, episodeId);
            return true;
        }

        public async Task<bool> DetachFileAsync(int episodeId, int fileId)
        {
            var file = await _context.MedicalFiles
                .FirstOrDefaultAsync(f => f.Id == fileId && f.EpisodeId == episodeId);

            if (file == null) return false;

            file.EpisodeId = null;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Detached file {FileId} from episode {EpisodeId}", fileId, episodeId);
            return true;
        }
    }
}
