namespace DigitalSign.Web.Models
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string Status { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}