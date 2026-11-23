using PlatformService.Models;

namespace PlatformService.Data
{
    public static class SeedData
    {
        public static void AddPlatforms(IServiceProvider service)
        {
            var context = service.GetRequiredService<AppDbContext>();
            
            if (context.Platform.Any())
            {
                Console.WriteLine("Database is already populated");
                return;
            }

            Console.WriteLine("Seeding database...");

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
