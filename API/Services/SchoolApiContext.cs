using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    public class SchoolApiContext : DbContext
    {
        public SchoolApiContext(DbContextOptions<SchoolApiContext> options)
            : base(options)
        {
        
        }
        public DbSet<School> Schools { get; set; }
    }
}
