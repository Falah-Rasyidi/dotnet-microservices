using CommandService.Models;

namespace CommandService.Data
{
    public interface ICommandRepo
    {
        bool SaveChanges();

        // Platforms
        IEnumerable<Platform> GetAllPlatforms();
        void CreatePlatform(Platform platform);
        bool PlatformExists(int platformID);
        bool ExternalPlatformExists(int externalPlatformID);

        // Commands
        IEnumerable<Command> GetCommandsForPlatform(int platformID);
        Command GetCommand(int platformID, int commandID);
        void CreateCommand(int platformID, Command command);
    }
}
