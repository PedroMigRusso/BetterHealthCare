namespace BetterHealthCareAPI.Application.Dto
{
    public class IcpcDto
    {
        public string Code { get; set; } = string.Empty;
        public char Category { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
