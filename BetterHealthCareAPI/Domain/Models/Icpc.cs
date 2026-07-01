namespace BetterHealthCareAPI.Domain.Models
{
    public class Icpc
    {
        public string Code { get; set; } = string.Empty;       // e.g. "K86"
        public char Category { get; set; }                      // e.g. 'K'
        public string Description { get; set; } = string.Empty; // e.g. "Hypertension uncomplicated"
    }
}
