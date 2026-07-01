using AutoMapper;
using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using BetterHealthCareAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BetterHealthCareAPI.Application
{
    public class IcpcService : IIcpcService
    {
        private readonly BetterHealthCareDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<IcpcService> _logger;

        public IcpcService(BetterHealthCareDbContext context, IMapper mapper, ILogger<IcpcService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<IcpcDto>> GetAllAsync()
        {
            var codes = await _context.IcpcCodes.OrderBy(i => i.Code).ToListAsync();
            return _mapper.Map<List<IcpcDto>>(codes);
        }

        public async Task<IEnumerable<IcpcDto>> GetByCategoryAsync(char category)
        {
            var codes = await _context.IcpcCodes
                .Where(i => i.Category == category)
                .OrderBy(i => i.Code)
                .ToListAsync();
            return _mapper.Map<List<IcpcDto>>(codes);
        }

        public async Task<IcpcDto?> GetByCodeAsync(string code)
        {
            var icpc = await _context.IcpcCodes.FindAsync(code);
            return icpc == null ? null : _mapper.Map<IcpcDto>(icpc);
        }
    }
}
