using System.ComponentModel.DataAnnotations;

namespace Ywmina.Infrastructure.DTOS.AuthDTO
{
    // DTOs/RegisterDto.cs

    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, MinLength(6)]
        public string Password { get; set; }
    }

}
