using Microsoft.AspNetCore.Http;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany;
using Ywmina.Infrastructure.DTOS.ManageAgentDTO;
using Ywmina.Infrastructure.DTOS.ManageCompanyDTO;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.Core.Interface
{
    public interface ICompanyService
    {
        Task<Company?> GetCompanyByUserIdAsync(string userId);
        Task<Company> RegisterCompanyAsync(CompanyProfileDto dto, string userId, IFormFile? logoFile = null);
        Task<bool> UpdateCompanyAsync(string userId, CompanyProfileDto dto, IFormFile? logoFile = null);
        Task<bool> ApproveCompanyAsync(string userId);
        Task<bool> RejectCompanyAsync(string userId);

        Task<List<AllCompanyDTO>> GetAllAsync();
        Task<List<AllCompanyDTO>> GetAllActiveCompAsync();


        // Company Request
        Task<List<CompanyRequest>> GetRequestsAsync();
        Task AddRequestAsync(CompanyRequestInputDto dto);
        Task<RequestByIdDto> GetByIdRequestsAsync(int id);
        Task<List<AgentDto>> GetAllMyAgents(string userId);
    }
}
