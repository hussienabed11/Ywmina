using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.Entites
{
    public class AppUser : IdentityUser
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(200)]
        public string? CompanyName { get; set; }
        public string? ProfilePictureUrl { get; set; }

        public bool IsProfileCompleted { get; set; } = false;

        public virtual AgentProfile? AgentProfile { get; set; }
    }
}
