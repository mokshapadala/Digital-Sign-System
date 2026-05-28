using System.ComponentModel.DataAnnotations;

namespace DigitalSign.API.DTOs.Documents
{
    public class AssignSignerDto
    {
        [Required]
        public List<int> DocumentIds { get; set; }

        [Required]
        public int SignerId { get; set; }
    }
}
