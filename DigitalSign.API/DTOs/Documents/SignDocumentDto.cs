using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.DTOs.Documents
{
    public class SignDocumentDto
    {
        [Required]
        public int DocumentId { get; set; }
    }
}
