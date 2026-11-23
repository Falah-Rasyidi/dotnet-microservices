using PlatformService.Models;

namespace PlatformService.Data
{
    public class PlatformRepoImpl(AppDbContext context) : IPlatformRepo
    {
        public void CreatePlatform(Platform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);

            context.Platform.Add(platform);
        }

        public IEnumerable<Platform> GetAllPlatforms()
        {
            return context.Platform.ToList();
        }

        public Platform GetPlatformByID(int id)
        {
            return context.Platform.FirstOrDefault(p => p.PlatformID == id);
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() >= 0;
        }
    }
}
