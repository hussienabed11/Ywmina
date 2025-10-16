using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany;
using Microsoft.AspNetCore.Identity;
using Ywmina.Infrastructure.DTOS.ManageAgentDTO;
using Ywmina.Infrastructure.DTOS.ManageCompanyDTO;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using AutoMapper;
using System.Numerics;
using System.ComponentModel.Design;
using Microsoft.Extensions.Logging;

namespace Ywmina.Core.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<CompanyService> _logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<CompanyService>();



        public CompanyService(AppDbContext db, IWebHostEnvironment env, UserManager<AppUser> userManager, IMapper mapper, IHttpContextAccessor httpContextAccessor, ILogger<CompanyService> logger)
        {
            _db = db;
            _env = env;
            _userManager = userManager;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<List<AllCompanyDTO>> GetAllAsync()
        {
            var query = from user in _db.Users
                        join userRole in _db.UserRoles on user.Id equals userRole.UserId
                        join role in _db.Roles on userRole.RoleId equals role.Id
                        where role.Name == "Company"
                        join company in _db.Companies on user.Id equals company.UserId into companyGroup
                        from company in companyGroup.DefaultIfEmpty() // Left Join
                        orderby user.CreatedAt descending
                        select new AllCompanyDTO
                        {
                            Id = user.Id,
                            Name = user.FullName,
                            Email = user.Email,
                            Industry = company != null ? company.Industry : null,
                            Status = company != null ? company.Status.ToString() : "No Data"
                        };

            return await query.ToListAsync();
        }

        //Assignments
        public async Task<List<AllCompanyDTO>> GetAllActiveCompAsync()
        {
            var companies = await _db.Companies
                .Where(p => p.Status == CompanyStatus.Approved)
                .Include(p => p.AppUser)
                .Include(p => p.CompanyAgents)
                .OrderByDescending(p => p.AppUser.CreatedAt)
                .Select(p => new AllCompanyDTO
                {
                    Id = p.UserId,
                    Name = p.AppUser.FullName,
                    Email = p.AppUser.Email,
                    Industry = p.Industry,
                    Status = p.Status.ToString(),

                    // هنا بنحسب عدد الـ Agents لكل شركة
                    CurrentAssignedAgents = p.CompanyAgents
                        .Count()
                })
                .ToListAsync();

            return companies;
        }




        public async Task<Company?> GetCompanyByUserIdAsync(string userId)
        {
            return await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Company> RegisterCompanyAsync(CompanyProfileDto dto, string userId, IFormFile? logoFile = null)
        {
            try
            {
                var user = await _db.Users.FindAsync(userId);
                if (user == null)
                    throw new Exception("User not found");

                // تحديث اسم المستخدم إذا كان فارغاً
                if (string.IsNullOrEmpty(user.FullName) && !string.IsNullOrEmpty(dto.GeneralInfo.CompanyName))
                {
                    user.FullName = dto.GeneralInfo.CompanyName.Trim();
                    _db.Users.Update(user);
                }

                var company = new Company
                {
                    UserId = userId,
                    Industry = dto.GeneralInfo.Industry?.Trim(),
                    City = dto.GeneralInfo.City?.Trim(),
                    Country = dto.GeneralInfo.Country?.Trim(),
                    About = dto.GeneralInfo.About?.Trim(),
                   

                    CompanyLegalName = dto.LegalInfo?.CompanyLegalName?.Trim(),
                    StreetAddress = dto.LegalInfo?.StreetAddress?.Trim(),
                    PostalCode = dto.LegalInfo?.PostalCode?.Trim(),
                    LegalCity = dto.LegalInfo?.LegalCity?.Trim(),
                    LegalCountry = dto.LegalInfo?.LegalCountry?.Trim(),
                    VATNumber = dto.LegalInfo?.VATNumber?.Trim(),

                    LinkedInUrl = dto.LinkedInUrl?.Trim(),
                    WebsiteUrl = dto.WebsiteUrl?.Trim(),

                    Status = CompanyStatus.Pending,
                  
                };

                await _db.Companies.AddAsync(company);
                await _db.SaveChangesAsync();

                return company;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RegisterCompanyAsync for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> UpdateCompanyAsync(string userId, CompanyProfileDto dto, IFormFile? logoFile = null)
        {
            try
            {
                var company = await GetCompanyByUserIdAsync(userId);
                if (company == null)
                    return false;

                var user = await _db.Users.FindAsync(userId);
                if (user != null && !string.IsNullOrEmpty(dto.GeneralInfo.CompanyName))
                {
                    user.FullName = dto.GeneralInfo.CompanyName.Trim();
                    _db.Users.Update(user);
                }

                // تحديث البيانات العامة
                company.Industry = dto.GeneralInfo.Industry?.Trim();
                company.City = dto.GeneralInfo.City?.Trim();
                company.Country = dto.GeneralInfo.Country?.Trim();
                company.About = dto.GeneralInfo.About?.Trim();
               

                // تحديث البيانات القانونية
                if (dto.LegalInfo != null)
                {
                    company.CompanyLegalName = dto.LegalInfo.CompanyLegalName?.Trim();
                    company.StreetAddress = dto.LegalInfo.StreetAddress?.Trim();
                    company.PostalCode = dto.LegalInfo.PostalCode?.Trim();
                    company.LegalCity = dto.LegalInfo.LegalCity?.Trim();
                    company.LegalCountry = dto.LegalInfo.LegalCountry?.Trim();
                    company.VATNumber = dto.LegalInfo.VATNumber?.Trim();
                    company.AppUser.IsProfileCompleted = true;
                }

                // تحديث الـ URLs
                company.LinkedInUrl = dto.LinkedInUrl?.Trim();
                company.WebsiteUrl = dto.WebsiteUrl?.Trim();


                _db.Companies.Update(company);
                return await _db.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateCompanyAsync for user {UserId}", userId);
                return false;
            }
        }
        public async Task<bool> ApproveCompanyAsync(string userId)
        {
            var company = await GetCompanyByUserIdAsync(userId);
            if (company == null) return false;

            company.Status = CompanyStatus.Approved;
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> RejectCompanyAsync(string userId)
        {
            var company = await GetCompanyByUserIdAsync(userId);
            if (company == null) return false;

            company.Status = CompanyStatus.Rejected;
            return await _db.SaveChangesAsync() > 0;
        }

        // Company Request
        public async Task<List<CompanyRequest>> GetRequestsAsync()
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // جلب الشركة المرتبطة بالمستخدم الحالي
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            return await _db.CompanyRequests.Where(x => x.CompanyId == company.UserId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
        public async Task<RequestByIdDto> GetByIdRequestsAsync(int id)
        {
            var request = await _db.CompanyRequests
                .Include(c => c.Company)
                .ThenInclude(c => c.AppUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (request == null)
                return null!;

            // جميع الوكلاء
            var agents = await _db.AgentProfiles
                .Include(x => x.CompanyAgents)
                    .ThenInclude(ca => ca.Company)
                        .ThenInclude(c => c.AppUser)
                .Include(a => a.AppUser)
                .ToListAsync();

            // الوكلاء المرتبطين بالشركة الحالية من جدول CompanyAgents
            var assignedAgentIds = await _db.CompanyAgents
                .Where(ca => ca.CompanyId == request.CompanyId)
                .Select(ca => ca.AgentId)
                .ToListAsync();

            // Assigned Agents (المسندين للشركة)
            var assignedAgents = agents
                .Where(a => assignedAgentIds.Contains(a.UserId))
                .Select(a => new AgentDto
                {
                    Id = a.UserId,
                    FullName = a.AppUser.FullName,
                    Email = a.AppUser.Email,
                    JopStatus=a.JopStatus.ToString(),
                    Experience = a.YearsOfExperience ?? 0,
                    ProfilePicture = a.AppUser.ProfilePictureUrl,
                    Languages = a.Languages?.Split(',').ToList() ?? new List<string>()
                })
                .ToList();

            // Available Agents (اللي مش مرتبطين بالشركة دي)
            var availableAgents = agents
                .Where(a => !assignedAgentIds.Contains(a.UserId))
                .Select(a => new AgentDto
                {
                    Id = a.UserId,
                    FullName = a.AppUser.FullName,
                    Email = a.AppUser.Email,
                    JopStatus = a.JopStatus.ToString(),
                    Experience = a.YearsOfExperience ?? 0,
                    ProfilePicture = a.AppUser.ProfilePictureUrl,
                    Languages = a.Languages?.Split(',').ToList() ?? new List<string>(),
                    Companies = a.CompanyAgents != null
                        ? a.CompanyAgents
                            .Where(ca =>
                                ca.AgentId == a.UserId &&
                                ca.Company != null &&
                                ca.Company.AppUser != null &&
                                ca.CompanyId != request.CompanyId // ⬅️ استبعاد الشركة الحالية
                            )
                            .Select(ca => ca.Company.AppUser.FullName)
                            .ToList()
                        : new List<string>()
                })
                .OrderBy(a => a.Companies.Count) // ⬅️ اللي عدد شركاتهم أقل ييجوا الأول
                .ThenBy(a => a.FullName)
                .ToList();

            // بناء الـ DTO النهائي
            var dto = new RequestByIdDto
            {
                Id = request.Id,
                Title = request.Title,
                TeamSize = request.TeamSize,
                Languages = request.Languages,
                Department = request.Department,
                UrgencyLevel = request.UrgencyLevel,
                ExpectedStartDate = request.ExpectedStartDate,
                CreatedAt = request.CreatedAt,
                Requirements = request.Requirements,
                JobDescription = request.JobDescription,
                Code = request.Code,
                Status = request.Status,
                CompanyId = request.CompanyId,
                AssignedAgents = assignedAgents,
                AvailableAgents = availableAgents
            };

            return dto;
        }


        public async Task<List<AgentDto>> GetAllMyAgents(string userId)
        {
            // جلب الشركة الخاصة بالمستخدم الحالي
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null)
                throw new Exception("No company found for the logged-in user.");

            // جلب الـ Agents المرتبطين بهذه الشركة من الجدول الوسيط
            var agentIds = await _db.CompanyAgents
                .Where(ca => ca.CompanyId == company.UserId)
                .Select(ca => ca.AgentId)
                .ToListAsync();

            // جلب بيانات الـ Agents الكاملة
            var agents = await _db.AgentProfiles
                .Include(a => a.AppUser)
                .Where(a => agentIds.Contains(a.UserId))
                .ToListAsync();

            // تحويل البيانات إلى DTO
            var agentDtos = agents.Select(a => new AgentDto
            {
                Id = a.UserId,
                FullName = a.AppUser.FullName,
                Email = a.AppUser.Email,
                Phone = a.PhoneNumber,
                JopStatus = a.JopStatus.ToString(),
                CurrentJobTitle = a.CurrentJobTitle,
                Experience = a.YearsOfExperience ?? 0,
                ProfilePicture = a.AppUser.ProfilePictureUrl,
                Languages = a.Languages?.Split(',').ToList() ?? new List<string>()
            }).ToList();

            return agentDtos;
        }



        public async Task AddRequestAsync(CompanyRequestInputDto dto)
        {
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // جلب الشركة المرتبطة بالمستخدم الحالي
            var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
            if (company == null)
                throw new Exception("No company found for the logged-in user.");


            var currentYear = DateTime.Now.Year;

            // ✅ احسب آخر رقم تم استخدامه في السنة الحالية
            var lastRequest = await _db.CompanyRequests
                .Where(r => r.Code.StartsWith($"REQ-{currentYear}-"))
                .OrderByDescending(r => r.Id)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastRequest != null)
            {
                var parts = lastRequest.Code.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }
            var newCode = $"REQ-{currentYear}-{nextNumber}";

            var entity = new CompanyRequest
            {
                CompanyId = userId,
                Title = dto.Title,
                TeamSize = dto.TeamSize,
                Department = dto.Department,
                UrgencyLevel = dto.UrgencyLevel,
                ExpectedStartDate = dto.ExpectedStartDate,
                Requirements = dto.Requirements,
                JobDescription = dto.JobDescription,

                Languages = dto.Languages != null ? string.Join(",", dto.Languages) : null,

                Code = newCode
            };

            await _db.CompanyRequests.AddAsync(entity);
            await _db.SaveChangesAsync();
        }


    }
}
