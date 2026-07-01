using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BetterHealthCareAPI.Controllers
{
    /// <summary>
    /// Health professional management (doctors, nurses, specialists)
    /// </summary>
    [ApiController]
    [Route("api/professionals")]
    public class HealthProfessionalController : ControllerBase
    {
        private readonly IHealthProfessionalService _service;
        private readonly ILogger<HealthProfessionalController> _logger;

        public HealthProfessionalController(IHealthProfessionalService service,
                                            ILogger<HealthProfessionalController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>Retrieves all health professionals</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var professionals = await _service.GetAllAsync();
            return Ok(professionals);
        }

        /// <summary>Retrieves a health professional by ID</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var professional = await _service.GetByIdAsync(id);
            if (professional == null) return NotFound();
            return Ok(professional);
        }

        /// <summary>Registers a new health professional</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHealthProfessionalDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, dto);
        }

        /// <summary>Updates a health professional</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateHealthProfessionalDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound();

            var updated = await _service.GetByIdAsync(id);
            return Ok(updated);
        }

        /// <summary>Deletes a health professional</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
