namespace BetterHealthCareAPI.Domain.Models
{
    public class MedicalFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string? Base64 { get; set; }
        public DateTime DateOfCreation { get; set; }

        // v2: optional link to an Episode
        public int? EpisodeId { get; set; }
        public Episode? Episode { get; set; }
    }
}
