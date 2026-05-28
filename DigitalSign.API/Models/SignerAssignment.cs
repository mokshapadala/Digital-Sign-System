using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.Models
{
    public class SignerAssignment
    {
        public int Id { get; set; }

        [Required]
        public int DocumentId { get; set; }

        [Required]
        public int SignerId { get; set; }   // User who signs

        [Required]
        public string Status { get; set; }  // Pending / Signed

        public DateTime? SignedAt { get; set; }

        public string? SignedIp { get; set; }
    }
}
