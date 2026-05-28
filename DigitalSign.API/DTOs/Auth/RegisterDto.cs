using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Name should contain only alphabets")]
        public string Name { get; set; }

        [Required]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9-]+\.[a-zA-Z]{2,}$",
         ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Required]
        [RegularExpression(
            @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*?&]).{6,}$",
            ErrorMessage = "Password must contain at least one letter, one number, one special character and be at least 6 characters long"
        )]
        public string Password { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }

        // 🔥 NEW VALIDATIONS

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit mobile number")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
        public string Company { get; set; }

        [Required(ErrorMessage = "Designation is required")]
        [StringLength(100, ErrorMessage = "Designation cannot exceed 100 characters")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "City should contain only alphabets")]
        public string City { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
    }
}