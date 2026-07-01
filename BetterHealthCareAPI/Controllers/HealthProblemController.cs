using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BetterHealthCareAPI.Controllers
{
    /// <summary>
    /// Health problems — persistent conditions linked to a patient and an ICPC-2 code
    /// </summary>
    [ApiController]
    [Route("api/patients/{patientId}/problems")]
    public class HealthProblemController : ControllerBase
    {
        private readonly IHealthProblemService _service;
        private readonly ILogger<HealthProblemController> _logger;

        public HealthProblemController(IHealthProblemService service,
                                       ILogger<HealthProblemController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>Retrieves all health problems for a patient</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(int patientId)
        {
            var problems = await _service.GetByPatientAsync(patientId);
            return Ok(problems);
        }

        /// <summary>Retrieves a specific health problem</summary>
        [HttpGet("{problemId}")]
        public async Task<IActionResult> GetById(int patientId, int problemId)
        {
            var problem = await _service.GetByIdAsync(patientId, problemId);
            if (problem == null) return NotFound();
            return Ok(problem);
        }

        /// <summary>Creates a new health problem for a patient</summary>
        [HttpPost]
        public async Task<IActionResult> Create(int patientId, [FromBody] CreateHealthProblemDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var id = await _service.CreateAsync(patientId, dto);
            return CreatedAtAction(nameof(GetById), new { patientId, problemId = id }, dto);
        }

        /// <summary>Updates a health problem</summary>
        [HttpPut("{problemId}")]
        public async Task<IActionResult> Update(int patientId, int problemId, [FromBody] CreateHealthProblemDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _service.UpdateAsync(patientId, problemId, dto);
            if (!success) return NotFound();

            var updated = await _service.GetByIdAsync(patientId, problemId);
            return Ok(updated);
        }

        /// <summary>Deletes a health problem</summary>
        [HttpDelete("{problemId}")]
        public async Task<IActionResult> Delete(int patientId, int problemId)
        {
            var success = await _service.DeleteAsync(patientId, problemId);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
