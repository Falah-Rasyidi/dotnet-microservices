using CommandService.Models;

namespace CommandService.Data
{
    public class CommandRepoImpl(AppDbContext context) : ICommandRepo
    {
        public void CreateCommand(int platformID, Command command)
        {
            ArgumentNullException.ThrowIfNull(command);

            command.PlatformID = platformID;
            context.Commands.Add(command);
        }

        public void CreatePlatform(Platform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);

            context.Platforms.Add(platform);
        }

        public bool ExternalPlatformExists(int externalPlatformID)
        {
            return context.Platforms.Any(p => p.PlatformID == externalPlatformID);
        }

        public IEnumerable<Platform> GetAllPlatforms()
        {
            return context.Platforms.ToList();
        }

        public Command GetCommand(int platformID, int commandID)
        {
            return context.Commands.Where(c => c.PlatformID == platformID && c.CommandID == commandID).FirstOrDefault();
        }

        public IEnumerable<Command> GetCommandsForPlatform(int platformID)
        {
            return context.Commands.Where(c => c.PlatformID == platformID).OrderBy(c => c.Platform.Name).ToList();
        }

        public bool PlatformExists(int platformID)
        {
            return context.Platforms.Any(p => p.PlatformID == platformID);
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() >= 0;
        }
    }
}
