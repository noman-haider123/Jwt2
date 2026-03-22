using Microsoft.EntityFrameworkCore;

namespace FirstProject.Models
{
    public class ContactDbContext : DbContext
    {
        public ContactDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Register> Registers { get; set; }
    }
}
