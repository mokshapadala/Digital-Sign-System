namespace DigitalSign.API.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public int DocumentId { get; set; }

        public string Action { get; set; }

        public int PerformedBy { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
