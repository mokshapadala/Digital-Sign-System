using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.DTOs.Documents
{
    public class UploadDocumentDto
    {
        [Required]
        public List<IFormFile> Files { get; set; }
    }
}
