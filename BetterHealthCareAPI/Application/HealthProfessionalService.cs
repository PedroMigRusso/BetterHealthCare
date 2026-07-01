using AutoMapper;
using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using BetterHealthCareAPI.Domain.Models;
using BetterHealthCareAPI.Infrastructure;
using Microsoft.Extensions.Logging;

namespace BetterHealthCareAPI.Application
{
    public class HealthProfessionalService : IHealthProfessionalService
    {
        private readonly BetterHealthCareDbContext _context;
        private readonly IRepository<HealthProfessional> _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<HealthProfessionalService> _logger;

        public HealthProfessionalService(BetterHealthCareDbContext context,
                                         IRepository<HealthProfessional> repo,
                                         IMapper mapper,
                                         ILogger<HealthProfessionalService> logger)
        {
            _context = context;
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<HealthProfessionalDto>> GetAllAsync()
        {
            var professionals = await _repo.GetAllAsync();
            return _mapper.Map<List<HealthProfessionalDto>>(professionals);
        }

        public async Task<HealthProfessionalDto?> GetByIdAsync(int id)
        {
            var professional = await _repo.GetByIdAsync(id);
            return professional == null ? null : _mapper.Map<HealthProfessionalDto>(professional);
        }

        public async Task<int> CreateAsync(CreateHealthProfessionalDto dto)
        {
            var professional = _mapper.Map<HealthProfessional>(dto);
            await _repo.AddAsync(professional);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created health professional {Id} ({CardNumber})", professional.Id, professional.CardNumber);
            return professional.Id;
        }

        public async Task<bool> UpdateAsync(int id, CreateHealthProfessionalDto dto)
        {
            var professional = await _repo.GetByIdAsync(id);
            if (professional == null) return false;
            _mapper.Map(dto, professional);
            _repo.Update(professional);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Updated health professional {Id}", id);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var professional = await _repo.GetByIdAsync(id);
            if (professional == null) return false;
            _repo.Remove(professional);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted health professional {Id}", id);
            return true;
        }
    }
}
