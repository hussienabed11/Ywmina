using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany;

namespace Ywmina.Core.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public CompanyService(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<Company?> GetCompanyByUserIdAsync(string userId)
        {
            return await _db.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Company> RegisterCompanyAsync(CompanyProfileDto dto, string userId, IFormFile? logoFile = null)
        {
            string? logoPath = null;
            if (logoFile != null)
                logoPath = await SaveFileAsync(logoFile, "company-logos");

            var company = new Company
            {
                UserId = userId,
                CompanyName = dto.GeneralInfo.CompanyName,
                Industry = dto.GeneralInfo.Industry,
                City = dto.GeneralInfo.City,
                Country = dto.GeneralInfo.Country,
                LinkedInUrl = dto.LinkedInUrl,
                WebsiteUrl = dto.WebsiteUrl,
                LogoPath = logoPath,
                Status = CompanyStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _db.Companies.AddAsync(company);
            await _db.SaveChangesAsync();

            return company;
        }

        public async Task<bool> UpdateCompanyAsync(string userId, CompanyProfileDto dto, IFormFile? logoFile = null)
        {
            var company = await GetCompanyByUserIdAsync(userId);
            if (company == null) return false;

            company.CompanyName = dto.GeneralInfo.CompanyName;
            company.Industry = dto.GeneralInfo.Industry;
            company.City = dto.GeneralInfo.City;
            company.Country = dto.GeneralInfo.Country;
            company.LinkedInUrl = dto.LinkedInUrl;
            company.WebsiteUrl = dto.WebsiteUrl;

            if (logoFile != null)
                company.LogoPath = await SaveFileAsync(logoFile, "company-logos");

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

        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{folder}/{fileName}";
        }
    }
}
