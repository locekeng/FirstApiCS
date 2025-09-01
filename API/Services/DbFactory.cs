using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace API.Services
{
    public class SchoolApiContextFactory : IDesignTimeDbContextFactory<SchoolApiContext>
    {
        public SchoolApiContext CreateDbContext(string[] args)
        {
            // Charger config depuis appsettings.json
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = config.GetConnectionString("SchoolApiContextConnection");

            var optionsBuilder = new DbContextOptionsBuilder<SchoolApiContext>();
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            return new SchoolApiContext(optionsBuilder.Options);
        }
    }
}
