using System.ComponentModel.DataAnnotations;

namespace BetterHealthCareAPI.Application.Dto
{
    public class EpisodeDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int HealthProblemId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public int CreatedById { get; set; }
        public string CreatedByName { get; set; } = string.Empty;

        public SoapDto? Soap { get; set; }
        public ICollection<MedicalFileDto> Files { get; set; } = new List<MedicalFileDto>();
    }

    public class CreateEpisodeDto
    {
        [Required]
        public int HealthProblemId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public int CreatedById { get; set; }
    }
}
