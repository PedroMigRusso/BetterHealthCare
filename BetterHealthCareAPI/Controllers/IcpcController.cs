using BetterHealthCareAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BetterHealthCareAPI.Controllers
{
    /// <summary>
    /// ICPC-2 code reference — read-only seed data
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class IcpcController : ControllerBase
    {
        private readonly IIcpcService _service;

        public IcpcController(IIcpcService service)
        {
            _service = service;
        }

        /// <summary>Retrieves all ICPC-2 codes</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var codes = await _service.GetAllAsync();
            return Ok(codes);
        }

        /// <summary>Retrieves all codes for a given category letter (e.g. K = Cardiovascular)</summary>
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(char category)
        {
            var codes = await _service.GetByCategoryAsync(char.ToUpper(category));
            return Ok(codes);
        }

        /// <summary>Retrieves a single ICPC-2 code (e.g. K86)</summary>
        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var icpc = await _service.GetByCodeAsync(code.ToUpper());
            if (icpc == null) return NotFound();
            return Ok(icpc);
        }
    }
}
