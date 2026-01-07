using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Guestbook.Data
{
    // Design-time factory for EF Core tools
    public class GuestbookContextFactory : IDesignTimeDbContextFactory<GuestbookContext>
    {
        public GuestbookContext CreateDbContext(string[] args)
        {
            // Build config to read the connection string from appsettings.json
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            var builder = new DbContextOptionsBuilder<GuestbookContext>();
            var connectionString = configuration.GetConnectionString("Guestbook") ?? "Data Source=guestbook.db";
            builder.UseSqlite(connectionString);

            return new GuestbookContext(builder.Options);
        }
    }
}
