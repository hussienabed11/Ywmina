using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;


namespace Ywmina.Core.Services
{
    namespace Ywmina.Core.Services
    {
        public class AgentService : IAgentService
        {
            private readonly AppDbContext _db;
            private readonly IWebHostEnvironment _env;

            public AgentService(AppDbContext db, IWebHostEnvironment env)
            {
                _db = db;
                _env = env;
            }

            public async Task<AgentProfile?> GetProfileAsync(string userId)
            {
                return await _db.AgentProfiles
                    .Include(p => p.AppUser)
                    .FirstOrDefaultAsync(x => x.UserId == userId);
            }

            public async Task UpdatePersonalInfoAsync(string userId, PersonalInfoDto dto)
            {
                var profile = await GetProfileAsync(userId) ?? throw new Exception("Profile not found");

                profile.PhoneNumber = dto.PhoneNumber ?? profile.PhoneNumber;
                profile.DateOfBirth = dto.DateOfBirth ?? profile.DateOfBirth;
                profile.Nationality = dto.Nationality ?? profile.Nationality;
                profile.City = dto.City ?? profile.City;
                profile.Country = dto.Country ?? profile.Country;
                profile.Address = dto.Address ?? profile.Address;

                await CheckAndMarkProfileCompleted(profile);
                await _db.SaveChangesAsync();
            }

            public async Task UpdateProfessionalInfoAsync(string userId, ProfessionalInfoDto dto, IFormFile? voiceFile = null)
            {
                var profile = await GetProfileAsync(userId) ?? throw new Exception("Profile not found");

                profile.CurrentJobTitle = dto.CurrentJobTitle ?? profile.CurrentJobTitle;
                profile.YearsOfExperience = dto.YearsOfExperience ?? profile.YearsOfExperience;
                profile.Skills = dto.Skills ?? profile.Skills;
                profile.Languages = dto.Languages ?? profile.Languages;
                profile.LinkedInProfile = dto.LinkedInProfile ?? profile.LinkedInProfile;

                if (voiceFile != null)
                {
                    profile.VoiceRecord = await SaveFileAsync(voiceFile, "voices");
                }

                await CheckAndMarkProfileCompleted(profile);
                await _db.SaveChangesAsync();
            }

            public async Task UpdateAdditionalInfoAsync(string userId, AdditionalInfoDto dto, IFormFile? cvFile = null)
            {
                var profile = await GetProfileAsync(userId) ?? throw new Exception("Profile not found");

                profile.EmploymentType = dto.EmploymentType ?? profile.EmploymentType;
                profile.ExpectedSalary = dto.ExpectedSalary ?? profile.ExpectedSalary;
                profile.NotesCoverLetter = dto.NotesCoverLetter ?? profile.NotesCoverLetter;

                if (cvFile != null)
                {
                    profile.CvFilePath = await SaveFileAsync(cvFile, "cvs");
                }

                await CheckAndMarkProfileCompleted(profile);
                await _db.SaveChangesAsync();
            }

            public async Task SetStatusAsync(string userId, AgentStatus status)
            {
                var profile = await GetProfileAsync(userId) ?? throw new Exception("Profile not found");
                profile.Status = status;

                if (status == AgentStatus.ProfileCompleted)
                {
                    var user = await _db.Users.FindAsync(userId);
                    if (user != null) user.IsProfileCompleted = true;
                }

                await _db.SaveChangesAsync();
            }

            private async Task<string> SaveFileAsync(IFormFile file, string folder)
            {
                if (file == null || file.Length == 0)
                    return null;

                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", folder);

                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var filePath = Path.Combine(uploadsPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);

                return $"/uploads/{folder}/{fileName}";
            }

            private async Task CheckAndMarkProfileCompleted(AgentProfile profile)
            {
                // تحقق إن كل Step فيه بيانات أساسية
                bool step1Ok = !string.IsNullOrWhiteSpace(profile.PhoneNumber);
                bool step2Ok = !string.IsNullOrWhiteSpace(profile.Skills) || !string.IsNullOrWhiteSpace(profile.Languages);
                bool step3Ok = !string.IsNullOrWhiteSpace(profile.CvFilePath) || profile.ExpectedSalary != null;

                if (step1Ok && step2Ok && step3Ok)
                {
                    profile.Status = AgentStatus.ProfileCompleted;

                    var user = await _db.Users.FindAsync(profile.UserId);
                    if (user != null) user.IsProfileCompleted = true;
                }
            }
        }
    }

}
