using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.DTOS.AuthDTO;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.Core.Interface
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAgentAsync(RegisterDto dto);
        Task<SignInResult> PasswordSignInAsync(LoginDto dto);
        Task<AppUser?> FindByEmailAsync(string email);
        Task<IdentityResult> RegisterCompanyAsync(RegisterDto dto);
    }
}
