using System.ComponentModel.DataAnnotations;

namespace BetterHealthCareAPI.Application.Dto
{
    public class HealthProblemDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        [StringLength(10)]
        public string IcpcCode { get; set; } = string.Empty;

        public IcpcDto? Icpc { get; set; }
        public ICollection<EpisodeSummaryDto> Episodes { get; set; } = new List<EpisodeSummaryDto>();
    }

    public class CreateHealthProblemDto
    {
        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        [StringLength(10)]
        public string IcpcCode { get; set; } = string.Empty;
    }

    // Lightweight summary used inside HealthProblemDto to avoid circular nesting
    public class EpisodeSummaryDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
    }
}
