using System.ComponentModel.DataAnnotations;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany
{
    public class CompanyGeneralInfoDto
    {
        [Required, MaxLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Industry { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }
    }
}
