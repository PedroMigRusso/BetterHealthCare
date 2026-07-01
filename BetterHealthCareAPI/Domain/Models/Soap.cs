namespace BetterHealthCareAPI.Domain.Models
{
    public class Soap
    {
        public int Id { get; set; }

        public int EpisodeId { get; set; }
        public Episode Episode { get; set; } = null!;

        public string Subjective { get; set; } = string.Empty;  // Patient's complaints
        public string Objective { get; set; } = string.Empty;   // Clinical observations
        public string Assessment { get; set; } = string.Empty;  // Diagnosis
        public string Plan { get; set; } = string.Empty;        // Intervention plan
    }
}
