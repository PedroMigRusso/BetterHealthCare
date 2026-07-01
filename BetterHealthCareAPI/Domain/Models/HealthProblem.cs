namespace BetterHealthCareAPI.Domain.Models
{
    public class HealthProblem
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public string Description { get; set; } = string.Empty; // e.g. "Hypertension"
        public DateTime StartDate { get; set; }

        // FK to ICPC seed table — professionals pick from the list, never create codes
        public string IcpcCode { get; set; } = string.Empty;
        public Icpc Icpc { get; set; } = null!;

        public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
    }
}
