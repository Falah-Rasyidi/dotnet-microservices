using Microsoft.EntityFrameworkCore;
using PlatformService.Models;

namespace PlatformService.Data
{
    public static class SeedData
    {
        public static void AddPlatforms(IServiceProvider service, bool isProduction)
        {
            var context = service.GetRequiredService<AppDbContext>();

            if (isProduction)
            {
                Console.WriteLine("Applying migrations");
                try
                {
                    context.Database.Migrate();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Couldn't apply migrations: {e.Message}");
                }
            }

            if (context.Platform.Any())
            {
                Console.WriteLine("Database is already populated");
                return;
            }

            context.Platform.AddRange(
                new Platform
                {
                    Name = "Dotnet",
                    Publisher = "Microsoft",
                    Cost = "Free"
                },
                new Platform
                {
                    Name = "SQL Server Express",
                    Publisher = "Microsoft",
                    Cost = "Free"
                },
                new Platform
                {
                    Name = "Kubernetes",
                    Publisher = "Cloud Native Computing Foundation",
                    Cost = "Free"
                }
            );

            context.SaveChanges();
        }
    }
}
