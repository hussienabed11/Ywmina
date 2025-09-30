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

namespace Ywmina.Core.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<AppUser> _userManager;

        public CompanyService(AppDbContext db, IWebHostEnvironment env, UserManager<AppUser> userManager)
        {
            _db = db;
            _env = env;
            _userManager = userManager;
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






        public async Task<Company?> GetCompanyByUserIdAsync(string userId)
        {
            return await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Company> RegisterCompanyAsync(CompanyProfileDto dto, string userId, IFormFile? logoFile = null)
        {
            // جيب الـ User عشان تجيب CompanyName منه
            var user = await _db.Users.FindAsync(userId);
            if (user == null) throw new Exception("User not found");

            // لو CompanyName مش موجود — خده من الـ DTO
            if (string.IsNullOrEmpty(user.FullName))
            {
                user.FullName = dto.GeneralInfo.CompanyName;
                _db.Users.Update(user);
                await _db.SaveChangesAsync();
            }


            var company = new Company
            {
                UserId = userId,
                Industry = dto.GeneralInfo.Industry,
                City = dto.GeneralInfo.City,
                Country = dto.GeneralInfo.Country,
                About = dto.GeneralInfo.About,
                OwnerFullName = dto.GeneralInfo.OwnerFullName,
                OwnerPhone = dto.GeneralInfo.OwnerPhone,

                CompanyLegalName = dto.LegalInfo?.CompanyLegalName,
                StreetAddress = dto.LegalInfo?.StreetAddress,
                PostalCode = dto.LegalInfo?.PostalCode,
                LegalCity = dto.LegalInfo?.LegalCity,
                LegalCountry = dto.LegalInfo?.LegalCountry,
                VATNumber = dto.LegalInfo?.VATNumber,

                LinkedInUrl = dto.LinkedInUrl,
                WebsiteUrl = dto.WebsiteUrl,

                Status = CompanyStatus.Pending
            };

            await _db.Companies.AddAsync(company);
            await _db.SaveChangesAsync();

            return company;
        }

        public async Task<bool> UpdateCompanyAsync(string userId, CompanyProfileDto dto, IFormFile? logoFile = null)
        {
            var company = await GetCompanyByUserIdAsync(userId);
            if (company == null) return false;

            // جيب الـ User عشان تجيب CompanyName منه
            var user = await _db.Users.FindAsync(userId);
            if (user != null && !string.IsNullOrEmpty(dto.GeneralInfo.CompanyName))
            {
                user.FullName = dto.GeneralInfo.CompanyName;
                _db.Users.Update(user);
            }
          

            company.Industry = dto.GeneralInfo.Industry;
            company.City = dto.GeneralInfo.City;
            company.Country = dto.GeneralInfo.Country;
            company.About = dto.GeneralInfo.About;
            company.OwnerFullName = dto.GeneralInfo.OwnerFullName;
            company.OwnerPhone = dto.GeneralInfo.OwnerPhone;

            company.CompanyLegalName = dto.LegalInfo?.CompanyLegalName;
            company.StreetAddress = dto.LegalInfo?.StreetAddress;
            company.PostalCode = dto.LegalInfo?.PostalCode;
            company.LegalCity = dto.LegalInfo?.LegalCity;
            company.LegalCountry = dto.LegalInfo?.LegalCountry;
            company.VATNumber = dto.LegalInfo?.VATNumber;

            company.LinkedInUrl = dto.LinkedInUrl;
            company.WebsiteUrl = dto.WebsiteUrl;

            _db.Companies.Update(company);
            return await _db.SaveChangesAsync() > 0;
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

    }
}
