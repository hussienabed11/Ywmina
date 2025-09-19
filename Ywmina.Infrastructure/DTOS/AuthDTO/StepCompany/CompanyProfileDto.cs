using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany
{
    public class CompanyProfileDto
    {
        public CompanyGeneralInfoDto GeneralInfo { get; set; } = new CompanyGeneralInfoDto();
        public string? LinkedInUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public CompanyStatus Status { get; set; } = CompanyStatus.Pending;
    }
}
