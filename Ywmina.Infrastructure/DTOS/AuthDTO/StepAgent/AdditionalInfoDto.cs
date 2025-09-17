using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent
{
    // DTOs/AdditionalInfoDto.cs
    public class AdditionalInfoDto
    {
        public string? EmploymentType { get; set; }
        public decimal? ExpectedSalary { get; set; }
        public string? NotesCoverLetter { get; set; }
        // CV uploaded as IFormFile
    }

}
