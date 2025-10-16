using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.Entites
{
    public class AgentProfile
    {
        [Key]
        [ForeignKey("AppUser")]
        public string UserId { get; set; } // نفس Id الـ AppUser

        public virtual AppUser AppUser { get; set; }

        // Step 1: Personal Info
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Nationality { get; set; }
        //public string? City { get; set; }
        //public string? Country { get; set; }
        public string? Address { get; set; }


        public string? LevelOfEducation { get; set; }
        public string? FieldOfStudy { get; set; }
        public string? Institution { get; set; }
      //  public string? InstitutionURL { get; set; }
        public int? EndYears { get; set; }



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


        public DateTime? InterviewDate { get; set; }
        public string? MeetLink { get; set; }

        public string? CompanyId { get; set; }
        public virtual Company? Company { get; set; }


        // الحالة
        public AgentStatus Status { get; set; } = AgentStatus.NewComing;
        public AgentJopStatus JopStatus { get; set; } = AgentJopStatus.Active;

        public ICollection<CompanyAgent> CompanyAgents { get; set; }

    }
}
