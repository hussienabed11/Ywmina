using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent
{
    // DTOs/AdditionalInfoDto.cs
    public class AdditionalInfoDto
    {
        [Required(ErrorMessage = "Employment type is required")]
        [Display(Name = "Employment Type")]
        public string EmploymentType { get; set; } = "Full-Time";

        [Required(ErrorMessage = "Expected salary is required")]
        [Display(Name = "Expected Salary / Hourly Rate")]
        public decimal? ExpectedSalary { get; set; }

        [Required(ErrorMessage = "Cover letter is required")]
        [Display(Name = "Notes / Cover Letter")]
        public string CoverLetter { get; set; } = string.Empty;

        [Required(ErrorMessage = "Skills are required")]
        public string Skills { get; set; } = string.Empty;
        public string LinkedInProfile { get; set; } = string.Empty;

        // ملف السيرة الذاتية
        [Display(Name = "Upload CV")]
        public IFormFile? CvFile { get; set; }
    }

}
