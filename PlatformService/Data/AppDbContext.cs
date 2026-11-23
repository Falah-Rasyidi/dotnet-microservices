using Microsoft.EntityFrameworkCore;
using PlatformService.Models;

namespace PlatformService.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Platform> PlatformID { get; set; }
        public DbSet<Platform> Name { get; set; }
        public DbSet<Platform> Publisher { get; set; }
        public DbSet<Platform> Cost { get; set; }
    }
}
