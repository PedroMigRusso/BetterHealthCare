using System.ComponentModel.DataAnnotations;

namespace BetterHealthCareAPI.Application.Dto
{
    public class SoapDto
    {
        public int Id { get; set; }
        public int EpisodeId { get; set; }

        public string Subjective { get; set; } = string.Empty;
        public string Objective { get; set; } = string.Empty;
        public string Assessment { get; set; } = string.Empty;
        public string Plan { get; set; } = string.Empty;
    }

    public class CreateSoapDto
    {
        [Required]
        public string Subjective { get; set; } = string.Empty;

        [Required]
        public string Objective { get; set; } = string.Empty;

        [Required]
        public string Assessment { get; set; } = string.Empty;

        [Required]
        public string Plan { get; set; } = string.Empty;
    }
}
