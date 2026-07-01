using BetterHealthCareAPI.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace BetterHealthCareAPI.Application.Dto
{
    public class HealthProfessionalDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public ProfessionalRole Role { get; set; }
    }

    public class CreateHealthProfessionalDto
    {
        [Required]
        [StringLength(50)]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public ProfessionalRole Role { get; set; }
    }
}
