using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Core.Services
{
    public class AgentService : IAgentService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<AppUser> _userManager;


        public AgentService(AppDbContext db, IWebHostEnvironment env, UserManager<AppUser> userManager)
        {
            _db = db;
            _env = env;
            _userManager = userManager;
        }


        public async Task<AgentProfile?> GetProfileAsync(string userId)
        {
            return await _db.AgentProfiles
                .Include(p => p.AppUser)
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        private async Task<AgentProfile> GetOrCreateProfileAsync(string userId)
        {
            var profile = await _db.AgentProfiles
                .Include(p => p.AppUser)  // نحمل اليوزر كمان
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                var user = await _db.Users.FindAsync(userId); // هات اليوزر
                profile = new AgentProfile
                {
                    UserId = userId,
                    AppUser = user
                };
                _db.AgentProfiles.Add(profile);
                await _db.SaveChangesAsync();
            }

            return profile;
        }


        // ========= STEP 1 =========
        public async Task UpdatePersonalInfoAsync(string userId, PersonalInfoDto dto)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.FullName = dto.FullName;
                user.Email = dto.Email;

                // ✅ لو رفع صورة جديدة
                if (dto.ProfilePicture != null && dto.ProfilePicture.Length > 0)
                {
                    // لو فيه صورة قديمة نمسحها
                    if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, "uploads", user.ProfilePictureUrl);
                        if (File.Exists(oldPath))
                        {
                            File.Delete(oldPath);
                        }
                    }

                    // نخزن الصورة الجديدة
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.ProfilePicture.FileName)}";
                    var filePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.ProfilePicture.CopyToAsync(stream);
                    }

                    // نخزن اسم الصورة في الداتابيز
                    user.ProfilePictureUrl = fileName;
                }

                await _userManager.UpdateAsync(user);
            }

            profile.PhoneNumber = dto.Phone;
            profile.DateOfBirth = dto.DateOfBirth;
            profile.Nationality = dto.Nationality;
            //profile.Country = dto.Country;
            //profile.City = dto.City;
            profile.Address = dto.Address;
            profile.FieldOfStudy = dto.FieldOfStudy;
            profile.LevelOfEducation = dto.EducationLevel;
            profile.Institution = dto.Institution;
            profile.InstitutionURL = dto.InstitutionUrl;
            // profile.StartDate = dto.StartDate;
            profile.EndDate = dto.EndDate;

            await CheckAndMarkProfileCompleted(profile);
            await _db.SaveChangesAsync();
        }

        // ========= STEP 2 =========
        public async Task UpdateProfessionalInfoAsync(string userId, ProfessionalInfoDto dto, IFormFile? voiceFile = null)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            profile.CurrentJobTitle = dto.CurrentJobTitle;
            profile.YearsOfExperience = dto.YearsOfExperience;
            profile.Skills = dto.Skills;
            profile.Languages = dto.Language;

            if (voiceFile != null)
                profile.VoiceRecord = await SaveFileAsync(voiceFile, "voices");

            await CheckAndMarkProfileCompleted(profile);
            await _db.SaveChangesAsync();
        }

        // ========= STEP 3 =========
        public async Task UpdateAdditionalInfoAsync(string userId, AdditionalInfoDto dto, IFormFile? cvFile = null)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            profile.EmploymentType = dto.EmploymentType;
            profile.ExpectedSalary = dto.ExpectedSalary;
            profile.NotesCoverLetter = dto.CoverLetter;
            profile.Skills = dto.Skills;

            if (cvFile != null)
                profile.CvFilePath = await SaveFileAsync(cvFile, "cvs");

            await CheckAndMarkProfileCompleted(profile);
            await _db.SaveChangesAsync();
        }

        // ========= Helpers =========
        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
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
            bool step1Ok = !string.IsNullOrWhiteSpace(profile.AppUser.FullName) &&
                           !string.IsNullOrWhiteSpace(profile.PhoneNumber);
            bool step2Ok = !string.IsNullOrWhiteSpace(profile.Skills) &&
                           !string.IsNullOrWhiteSpace(profile.CurrentJobTitle);
            bool step3Ok = !string.IsNullOrWhiteSpace(profile.CvFilePath);

            if (step1Ok && step2Ok && step3Ok)
            {
                profile.Status = AgentStatus.ProfileCompleted;

                var user = await _db.Users.FindAsync(profile.UserId);
                if (user != null)
                    user.IsProfileCompleted = true;
            }
        }
    }
}
