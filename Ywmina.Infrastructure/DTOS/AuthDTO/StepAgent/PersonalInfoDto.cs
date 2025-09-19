using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent
{
    // DTOs/PersonalInfoDto.cs
    public class PersonalInfoDto
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone format")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Nationality is required")]
        public string Nationality { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Country is required")]
        //public string Country { get; set; } = string.Empty;

        //[Required(ErrorMessage = "City is required")]
        //public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Field of study is required")]
        [Display(Name = "Field of Study")]
        public string FieldOfStudy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Education level is required")]
        [Display(Name = "Education Level")]
        public string EducationLevel { get; set; } = string.Empty;

        [Display(Name = "Institution URL")]
        public string? InstitutionUrl { get; set; }

        [Required(ErrorMessage = "Institution is required")]
        public string Institution { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Start date is required")]
        //[Display(Name = "Start Date")]
        //public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        public IFormFile? ProfilePicture { get; set; }

    }

}
