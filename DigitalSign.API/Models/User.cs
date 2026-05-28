using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // Admin / Signer
        public DateTime? DateOfBirth { get; internal set; }
        public string City { get; internal set; }
        public string Designation { get; internal set; }
        public string Company { get; internal set; }
        public string Mobile { get; internal set; }
    }
}
