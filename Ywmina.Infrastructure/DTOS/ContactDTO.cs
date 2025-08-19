using System.ComponentModel.DataAnnotations;

namespace Ywmina.Infrastructure.DTOS
{
    public class ContactDTO
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Person type is required.")]
        public string PersonType { get; set; } // Company or Agent

        [Required(ErrorMessage = "Message is required.")]
        public string Message { get; set; }
    }
}
