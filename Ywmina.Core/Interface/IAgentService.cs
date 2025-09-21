using Microsoft.AspNetCore.Http;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Core.Interface
{
    public interface IAgentService
    {
        Task<AgentProfile?> GetProfileAsync(string userId);
      //  Task UpdatePersonalInfoAsync(string userId, PersonalInfoDto dto);
    //    Task UpdateProfessionalInfoAsync(string userId, ProfessionalInfoDto dto, IFormFile? voiceFile = null);
      //  Task UpdateAdditionalInfoAsync(string userId, AdditionalInfoDto dto, IFormFile? cvFile = null);
     //   Task SetStatusAsync(string userId, AgentStatus status);

        Task UpdatePersonalInfoAsync(string userId, PersonalInfoDto dto);
          Task UpdateProfessionalInfoAsync(string userId, ProfessionalInfoDto dto, IFormFile? voiceFile = null);
      //  Task UpdateProfessionalInfoAsync(
      //    string userId,
      //    ProfessionalInfoDto dto,
      //    Dictionary<string, IFormFile> voices
      //);
        Task UpdateAdditionalInfoAsync(string userId, AdditionalInfoDto dto, IFormFile? cvFile = null);
    }
}
