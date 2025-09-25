using Microsoft.AspNetCore.Http;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany
{
    public class CompanyProfileDto
    {
        public CompanyGeneralInfoDto GeneralInfo { get; set; } = new CompanyGeneralInfoDto();
        public CompanyLegalInfoDto? LegalInfo { get; set; } 
        public string? LinkedInUrl { get; set; }
        public string? WebsiteUrl { get; set; } 
        public string? FullName { get; set; } 
        public string? Email { get; set; } 
        public IFormFile? ProfilePicture { get; set; }
        public CompanyStatus Status { get; set; } = CompanyStatus.Pending;
    }
}