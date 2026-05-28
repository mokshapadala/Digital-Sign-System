namespace DigitalSign.Web.Models
{
    public class VerifyResultDto
    {
        public int DocumentId { get; set; }
        public bool IsValid { get; set; }
        public string StoredHash { get; set; }
        public string CurrentHash { get; set; }
    }
}