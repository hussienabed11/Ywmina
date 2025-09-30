using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.DTOS.ManageAgentDTO
{
    public class AgentDetails
    {
        public string UserId { get; set; } // نفس Id الـ AppUser
        public string FullName { get; set; }
        public string Photo { get; set; }

        // Step 1: Personal Info
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Nationality { get; set; }
       
        public string? Address { get; set; }


        public string? LevelOfEducation { get; set; }
        public string? FieldOfStudy { get; set; }
        public string? Institution { get; set; }
        public string? InstitutionURL { get; set; }
        public DateTime? EndDate { get; set; }



        // Step 2: Professional Info
        public string? CurrentJobTitle { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? Skills { get; set; }
        public string? Languages { get; set; }
        public string? LinkedInProfile { get; set; }
        public string? VoiceRecord { get; set; }


        // Step 3: Additional Details
        public string? EmploymentType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ExpectedSalary { get; set; }
        public string? NotesCoverLetter { get; set; }
        public string? CvFilePath { get; set; }

        // الحالة
        public AgentStatus Status { get; set; } = AgentStatus.NewComing;
    }
}
