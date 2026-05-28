using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.Models
{
    public class Document
    {
        [Key]

        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Required]
        public string Hash { get; set; }

        public string Status { get; set; } // Pending / Signed

        public DateTime UploadedAt { get; set; }

        public int UploadedBy { get; set; }
    }
}
