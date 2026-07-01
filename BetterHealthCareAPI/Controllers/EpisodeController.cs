using BetterHealthCareAPI.Application.Dto;
using BetterHealthCareAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BetterHealthCareAPI.Controllers
{
    /// <summary>
    /// Clinical episodes — specific visits linked to a patient's health problem
    /// </summary>
    [ApiController]
    [Route("api/patients/{patientId}/episodes")]
    public class EpisodeController : ControllerBase
    {
        private readonly IEpisodeService _service;
        private readonly ILogger<EpisodeController> _logger;

        public EpisodeController(IEpisodeService service, ILogger<EpisodeController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>Retrieves all episodes for a patient, newest first</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(int patientId)
        {
            var episodes = await _service.GetByPatientAsync(patientId);
            return Ok(episodes);
        }

        /// <summary>Retrieves a specific episode including its SOAP note and files</summary>
        [HttpGet("{episodeId}")]
        public async Task<IActionResult> GetById(int patientId, int episodeId)
        {
            var episode = await _service.GetByIdAsync(patientId, episodeId);
            if (episode == null) return NotFound();
            return Ok(episode);
        }

        /// <summary>Creates a new clinical episode for a patient</summary>
        [HttpPost]
        public async Task<IActionResult> Create(int patientId, [FromBody] CreateEpisodeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var id = await _service.CreateAsync(patientId, dto);
            return CreatedAtAction(nameof(GetById), new { patientId, episodeId = id }, dto);
        }

        /// <summary>Deletes an episode</summary>
        [HttpDelete("{episodeId}")]
        public async Task<IActionResult> Delete(int patientId, int episodeId)
        {
            var success = await _service.DeleteAsync(patientId, episodeId);
            if (!success) return NotFound();
            return NoContent();
        }

        // ── SOAP ─────────────────────────────────────────────────────────────

        /// <summary>Retrieves the SOAP note for an episode</summary>
        [HttpGet("{episodeId}/soap")]
        public async Task<IActionResult> GetSoap(int episodeId)
        {
            var soap = await _service.GetSoapAsync(episodeId);
            if (soap == null) return NotFound();
            return Ok(soap);
        }

        /// <summary>Creates or replaces the SOAP note for an episode</summary>
        [HttpPut("{episodeId}/soap")]
        public async Task<IActionResult> UpsertSoap(int episodeId, [FromBody] CreateSoapDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _service.UpsertSoapAsync(episodeId, dto);
            if (!success) return NotFound("Episode not found");

            var soap = await _service.GetSoapAsync(episodeId);
            return Ok(soap);
        }

        // ── Files ─────────────────────────────────────────────────────────────

        /// <summary>Retrieves all files attached to an episode</summary>
        [HttpGet("{episodeId}/files")]
        public async Task<IActionResult> GetFiles(int episodeId)
        {
            var files = await _service.GetFilesAsync(episodeId);
            return Ok(files);
        }

        /// <summary>Attaches an existing medical file to an episode</summary>
        [HttpPost("{episodeId}/files/{fileId}")]
        public async Task<IActionResult> AttachFile(int episodeId, int fileId)
        {
            var success = await _service.AttachFileAsync(episodeId, fileId);
            if (!success) return NotFound("File not found");
            return Ok();
        }

        /// <summary>Detaches a medical file from an episode</summary>
        [HttpDelete("{episodeId}/files/{fileId}")]
        public async Task<IActionResult> DetachFile(int episodeId, int fileId)
        {
            var success = await _service.DetachFileAsync(episodeId, fileId);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
