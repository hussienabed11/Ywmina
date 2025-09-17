using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent
{
    // DTOs/ProfessionalInfoDto.cs
    public class ProfessionalInfoDto
    {
        public string? CurrentJobTitle { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? Skills { get; set; }
        public string? Languages { get; set; }
        public string? LinkedInProfile { get; set; }
        // voice file will be uploaded separately as IFormFile
    }

}
