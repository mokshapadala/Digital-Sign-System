using System.ComponentModel.DataAnnotations;

namespace DigitalSign.Web.Models
{
    public class RegisterViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }
        [Required]
        public string Mobile { get; set; }
        [Required]
        public string Company { get; set; }
        [Required]
        public string Designation { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public DateTime? DateOfBirth { get; set; }

    }
}