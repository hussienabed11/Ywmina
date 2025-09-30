using Ywmina.Core.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS.AuthDTO;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly AppDbContext _db;

        public AuthService(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, AppDbContext db)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
        }

        public async Task<IdentityResult> RegisterAgentAsync(RegisterDto dto)
        {
            // 1. Check if email already exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "This email address is already registered."
                });
            }

            // 2. Generate UserName from email
            var userName = dto.Email.Split('@')[0];
            if (await _userManager.FindByNameAsync(userName) != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateUserName",
                    Description = "This username is already taken, please try with a different email."
                });
            }

            // 3. Create new user
            var user = new AppUser
            {
                UserName = userName,
                Email = dto.Email,
                FullName = dto.FullName,
                IsProfileCompleted = false
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return result;

            // 4. Ensure Agent role exists
            if (!await _roleManager.RoleExistsAsync("Agent"))
            {
                var role = new AppRole { Name = "Agent" };
                await _roleManager.CreateAsync(role);
            }

            // 5. Assign Agent role to user
            await _userManager.AddToRoleAsync(user, "Agent");

            // 6. Create Agent profile
            var profile = new AgentProfile
            {
                UserId = user.Id,
                Status = AgentStatus.NewComing
            };
            _db.AgentProfiles.Add(profile);
            await _db.SaveChangesAsync();

            return result;
        }
        public async Task<IdentityResult> RegisterCompanyAsync(RegisterDto dto)
        {
            // 1. Check if email already exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "This email address is already registered."
                });
            }

            // 2. Generate UserName from email
            var userName = dto.Email.Split('@')[0];
            if (await _userManager.FindByNameAsync(userName) != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateUserName",
                    Description = "This username is already taken, please try with a different email."
                });
            }

            // 3. إنشاء يوزر جديد
            var user = new AppUser
            {
                UserName = userName,
                Email = dto.Email,
                FullName = dto.FullName,
                IsProfileCompleted = false,
                CreatedAt = DateTime.UtcNow // 👈 لو عندك عمود CreatedAt
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return result;

            await _db.SaveChangesAsync();

            // 4. Ensure Company role exists
            if (!await _roleManager.RoleExistsAsync("Company"))
            {
                var role = new AppRole { Name = "Company" };
                await _roleManager.CreateAsync(role);
            }

            // 5. Assign Company role to user
            await _userManager.AddToRoleAsync(user, "Company");

            // 6. إنشاء بروفايل للـ Company بعد ما ضمنّا إن الـ Id محفوظ
            var profile = new Company
            {
                UserId = user.Id,              // 👈 دلوقتي Id أكيد موجود
                Status = CompanyStatus.Pending
            };

            _db.Companies.Add(profile);
            await _db.SaveChangesAsync();

            return result;
        }


        public async Task<SignInResult> PasswordSignInAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return SignInResult.Failed;

            // Using Password verification via UserManager (we can use SignInManager in controller instead)
            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            return isValid ? SignInResult.Success : SignInResult.Failed;
        }

        public async Task<AppUser?> FindByEmailAsync(string email) => await _userManager.Users.Include(u => u.AgentProfile).FirstOrDefaultAsync(u => u.Email == email);
    }

}
