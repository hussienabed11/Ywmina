using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.Entites
{
    public class Company
    {
        [Key]
        [ForeignKey("AppUser")]
        public string UserId { get; set; } // نفس Id بتاع AppUser
        public virtual AppUser AppUser { get; set; }

        //[Required, MaxLength(200)]
        //public string? CompanyName { get; set; }

        [MaxLength(100)]
        public string? Industry { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }
        [MaxLength(500)]  
        public string? About { get; set; }


        //public string? OwnerFullName { get; set; }
        //public string? OwnerPhone { get; set; }



        public string? CompanyLegalName { get; set; }
        public string? StreetAddress { get; set; }
        public string? PostalCode { get; set; }
        public string? LegalCity { get; set; }
        public string? LegalCountry { get; set; }



        public string? LinkedInUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? VATNumber { get; set; }

      
        public ICollection<AgentProfile> Agents { get; set; }


        public CompanyStatus Status { get; set; } = CompanyStatus.Pending;
        public ICollection<CompanyAgent> CompanyAgents { get; set; }

        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
