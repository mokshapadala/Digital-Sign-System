namespace DigitalSign.Web.Models
{
    public class AuditDto
    {
        public string SignerName { get; set; }
        public string SignerEmail { get; set; }
        public string Status { get; set; }
        public DateTime? SignedAt { get; set; }
        public string SignedIp { get; set; }
    }
}
