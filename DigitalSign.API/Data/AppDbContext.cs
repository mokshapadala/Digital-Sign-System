using DigitalSign.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalSign.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SignerAssignment> SignerAssignments { get; set; }

    }
}
