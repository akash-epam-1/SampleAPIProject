using Microsoft.EntityFrameworkCore;
using SampleAPIProject.Models.Domain;

namespace SampleAPIProject.Data
{
    public class SampleDBContext : DbContext
    {
        public SampleDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
    }
}
