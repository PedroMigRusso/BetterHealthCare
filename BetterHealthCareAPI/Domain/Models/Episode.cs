namespace BetterHealthCareAPI.Domain.Models
{
    public class Episode
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int HealthProblemId { get; set; }
        public HealthProblem HealthProblem { get; set; } = null!;

        public DateTime Date { get; set; }

        public int CreatedById { get; set; }
        public HealthProfessional CreatedBy { get; set; } = null!;

        public Soap? Soap { get; set; }
        public ICollection<MedicalFile> Files { get; set; } = new List<MedicalFile>();
    }
}
