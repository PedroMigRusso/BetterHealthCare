using AutoMapper;
using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using BetterHealthCareAPI.Domain.Models;
using BetterHealthCareAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BetterHealthCareAPI.Application
{
    public class HealthProblemService : IHealthProblemService
    {
        private readonly BetterHealthCareDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<HealthProblemService> _logger;

        public HealthProblemService(BetterHealthCareDbContext context,
                                    IMapper mapper,
                                    ILogger<HealthProblemService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<HealthProblemDto>> GetByPatientAsync(int patientId)
        {
            var problems = await _context.HealthProblems
                .Include(hp => hp.Icpc)
                .Include(hp => hp.Episodes)
                    .ThenInclude(e => e.CreatedBy)
                .Where(hp => hp.PatientId == patientId)
                .ToListAsync();

            return _mapper.Map<List<HealthProblemDto>>(problems);
        }

        public async Task<HealthProblemDto?> GetByIdAsync(int patientId, int problemId)
        {
            var problem = await _context.HealthProblems
                .Include(hp => hp.Icpc)
                .Include(hp => hp.Episodes)
                    .ThenInclude(e => e.CreatedBy)
                .FirstOrDefaultAsync(hp => hp.Id == problemId && hp.PatientId == patientId);

            return problem == null ? null : _mapper.Map<HealthProblemDto>(problem);
        }

        public async Task<int> CreateAsync(int patientId, CreateHealthProblemDto dto)
        {
            var problem = _mapper.Map<HealthProblem>(dto);
            problem.PatientId = patientId;
            _context.HealthProblems.Add(problem);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created health problem {Id} for patient {PatientId}", problem.Id, patientId);
            return problem.Id;
        }

        public async Task<bool> UpdateAsync(int patientId, int problemId, CreateHealthProblemDto dto)
        {
            var problem = await _context.HealthProblems
                .FirstOrDefaultAsync(hp => hp.Id == problemId && hp.PatientId == patientId);

            if (problem == null) return false;

            _mapper.Map(dto, problem);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Updated health problem {Id}", problemId);
            return true;
        }

        public async Task<bool> DeleteAsync(int patientId, int problemId)
        {
            var problem = await _context.HealthProblems
                .FirstOrDefaultAsync(hp => hp.Id == problemId && hp.PatientId == patientId);

            if (problem == null) return false;

            _context.HealthProblems.Remove(problem);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted health problem {Id}", problemId);
            return true;
        }
    }
}
