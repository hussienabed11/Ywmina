using System.ComponentModel.DataAnnotations;

namespace Ywmina.Infrastructure.DTOS.AuthDTO
{
    public class LoginDto
    {
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Password { get; set; }
        public string? ReturnUrl { get; set; }

    }
}
