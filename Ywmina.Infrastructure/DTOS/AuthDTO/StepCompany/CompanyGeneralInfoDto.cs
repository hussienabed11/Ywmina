using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany
{
    public class CompanyGeneralInfoDto
    {
        [Required(ErrorMessage = "Company name is required"), MaxLength(200)]
        public string? CompanyName { get; set; } // ← Required

        [Required, MaxLength(100)]
        public string? City { get; set; }

        [Required, MaxLength(100)]
        public string? Country { get; set; }

        [Required]
        public string? Industry { get; set; }

        [Required, MaxLength(500)]
        public string? About { get; set; }

        //[Required, MaxLength(100)]
        //public string? OwnerFullName { get; set; }

        //[Required, MaxLength(20)]
        //public string? OwnerPhone { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}