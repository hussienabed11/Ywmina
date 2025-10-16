using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;
using Ywmina.Infrastructure.DTOS.ManageAgentDTO;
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


        public async Task<List<AllAgentDTO>> GetAllAsync()
        {
            return await _db.AgentProfiles.OrderByDescending(p => p.AppUser.CreatedAt)
                .Include(x=>x.CompanyAgents).ThenInclude(ca => ca.Company)
                .Include(p => p.AppUser)
                .Select(p => new AllAgentDTO
                {
                    Id = p.UserId,
                    Name = p.AppUser.FullName,
                    Email = p.AppUser.Email,
                    PhoneNumber = p.PhoneNumber,
                    Language = p.Languages,
                    EnterView = p.MeetLink,
                    DateMeet = p.InterviewDate,
                    Status = p.Status.ToString(),
                    CompanyName = p.CompanyAgents
    .Where(ca => ca.AgentId == p.UserId)
    .Select(ca => ca.Company.AppUser.FullName)
    .ToList()

                })
                .ToListAsync();
        }


        public async Task<AgentDetails> GetAgentDetailsAsync(string userId)
        {
            var data = await _db.AgentProfiles
             .Include(p => p.AppUser)
             .FirstOrDefaultAsync(x => x.UserId == userId);
            var dto = new AgentDetails
            {
                UserId = data.AppUser.Id,
                FullName = data.AppUser.FullName,
                PhoneNumber = data.PhoneNumber,
                Photo = data.AppUser.ProfilePictureUrl,
                Address = data.Address,
                CurrentJobTitle = data.CurrentJobTitle,
                CvFilePath = data.CvFilePath,
                DateOfBirth = data.DateOfBirth,
                EmploymentType = data.EmploymentType,
                Skills = data.Skills,
                EndDate = data.EndYears,
                ExpectedSalary = data.ExpectedSalary,
                FieldOfStudy = data.FieldOfStudy,
                Institution = data.Institution,
                Status = data.Status,
                Languages = data.Languages,
                LevelOfEducation = data.LevelOfEducation,
                LinkedInProfile = data.LinkedInProfile,
                Nationality = data.Nationality,
                NotesCoverLetter = data.NotesCoverLetter,
                VoiceRecord = data.VoiceRecord,
                YearsOfExperience = data.YearsOfExperience,
                
            };

            return dto;
          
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
                .Include(p => p.AppUser)  
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                var user = await _db.Users.FindAsync(userId); 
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
           // profile.InstitutionURL = dto.InstitutionUrl;
            // profile.StartDate = dto.StartDate;
            profile.EndYears = dto.EndDate;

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
            profile.Languages = string.Join(",", dto.Language); // تخزين اللغات المختارة

            // ✅ لو فيه تسجيل صوت جديد للغة معينة
            if (voiceFile != null && !string.IsNullOrEmpty(dto.SelectedLanguage))
            {
                var fileName = await SaveFileAsync(voiceFile, "voices");

                // نحول الـ VoiceRecords لـ Dictionary
                var records = ParseVoiceRecords(profile.VoiceRecord);

                // 🟢 نخزن التسجيل فقط لو مفيش تسجيل قديم
                if (!records.ContainsKey(dto.SelectedLanguage))
                {
                    records[dto.SelectedLanguage] = fileName;
                    profile.VoiceRecord = string.Join(",", records.Select(kvp => $"{kvp.Key}:{kvp.Value}"));
                }
            }

            await CheckAndMarkProfileCompleted(profile);
            await _db.SaveChangesAsync();
        }

        // 👇 Helper Method لتحويل String لـ Dictionary
        private Dictionary<string, string> ParseVoiceRecords(string? recordsStr)
        {
            var dict = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(recordsStr)) return dict;

            var pairs = recordsStr.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var pair in pairs)
            {
                var parts = pair.Split(':', 2);
                if (parts.Length == 2)
                    dict[parts[0]] = parts[1];
            }
            return dict;
        }


        // ========= STEP 3 =========
        public async Task UpdateAdditionalInfoAsync(string userId, AdditionalInfoDto dto, IFormFile? cvFile = null)
        {
            var profile = await GetOrCreateProfileAsync(userId);

            profile.EmploymentType = dto.EmploymentType;
            profile.ExpectedSalary = dto.ExpectedSalary;
            profile.NotesCoverLetter = dto.CoverLetter;
            profile.Skills = dto.Skills;
            profile.LinkedInProfile = dto.LinkedInProfile;
            profile.AppUser.IsProfileCompleted = true;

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
