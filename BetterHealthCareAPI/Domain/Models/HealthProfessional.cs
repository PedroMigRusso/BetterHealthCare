namespace BetterHealthCareAPI.Domain.Models
{
    public enum ProfessionalRole
    {
        Doctor,
        Nurse,
        Specialist
    }

    public class HealthProfessional
    {
        public int Id { get; set; }
        public string CardNumber { get; set; } = string.Empty; // Professional health card
        public string Name { get; set; } = string.Empty;
        public ProfessionalRole Role { get; set; }
    }
}
