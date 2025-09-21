using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent
{
    // DTOs/ProfessionalInfoDto.cs
    public class ProfessionalInfoDto
    {
        [Required(ErrorMessage = "Job title is required")]
        [Display(Name = "Current Job Title")]
        public string CurrentJobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Years of experience is required")]
        [Range(0, 100, ErrorMessage = "Years must be between 0 and 100")]
        [Display(Name = "Years of Experience")]
        public int YearsOfExperience { get; set; }

        [Required(ErrorMessage = "Skills are required")]
        public string Skills { get; set; } = string.Empty;

        [Required(ErrorMessage = "Language is required")]
        public List<string> Language { get; set; } = new();


        public string? VoiceFileBase64 { get; set; }

        public string? SelectedLanguage { get; set; } // 👈 اللغة اللي بيسجل ليها دلوقتي

        // ملف الصوت
        [Display(Name = "Voice Introduction")]
        public IFormFile? VoiceFile { get; set; }
    }

}
