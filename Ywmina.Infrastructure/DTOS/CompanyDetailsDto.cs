using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS
{
    public class CompanyDetailsDto
    {
        // من AppUser
        public string UserId { get; set; }
        public string? FullName { get; set; }       // اسم المستخدم
        public string? Email { get; set; }          // البريد الإلكتروني
        public string? ProfilePicture { get; set; } // الصورة

        // من Company
        public string? Industry { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? About { get; set; }
        public string? OwnerFullName { get; set; }
        public string? OwnerPhone { get; set; }
        public string? CompanyLegalName { get; set; }
        public string? StreetAddress { get; set; }
        public string? PostalCode { get; set; }
        public string? LegalCity { get; set; }
        public string? LegalCountry { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? VATNumber { get; set; }

        public string? Status { get; set; } // اسم الحالة كنص (Pending, Approved ...)
    }

}
