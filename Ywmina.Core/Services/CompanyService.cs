using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepCompany;
using Microsoft.AspNetCore.Identity;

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
            //if (user != null)
            //{
            //    user.FullName = dto.FullName;
            //    user.Email = dto.Email;

            //    // ✅ لو رفع صورة جديدة
            //    if (dto.ProfilePicture != null && dto.ProfilePicture.Length > 0)
            //    {
            //        // لو فيه صورة قديمة نمسحها
            //        if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
            //        {
            //            var oldPath = Path.Combine(_env.WebRootPath, "uploads", user.ProfilePictureUrl);
            //            if (File.Exists(oldPath))
            //            {
            //                File.Delete(oldPath);
            //            }
            //        }

            //        // نخزن الصورة الجديدة
            //        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.ProfilePicture.FileName)}";
            //        var filePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

            //        using (var stream = new FileStream(filePath, FileMode.Create))
            //        {
            //            await dto.ProfilePicture.CopyToAsync(stream);
            //        }

            //        // نخزن اسم الصورة في الداتابيز
            //        user.ProfilePictureUrl = fileName;
            //    }

            //    await _userManager.UpdateAsync(user);
            //}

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
