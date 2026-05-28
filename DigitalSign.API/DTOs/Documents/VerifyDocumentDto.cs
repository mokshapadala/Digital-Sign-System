using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.DTOs.Documents
{
    public class VerifyDocumentDto
    {
        [Required]
        public int DocumentId { get; set; }
    }
}
