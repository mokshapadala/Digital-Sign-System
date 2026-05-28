namespace DigitalSign.Web.Models
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Mobile { get; set; }
        public string Company { get; set; }
        public string Designation { get; set; }
        public string City { get; set; }
        public DateTime? DateOfBirth { get; set; }

    }
}