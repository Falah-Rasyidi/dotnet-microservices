using CommandService.Models;

namespace CommandService.Dtos
{
    public class CommandReadDto
    {
        public int CommandID { get; set; } = 0;
        public string HowTo { get; set; } = string.Empty;
        public string CommandLine { get; set; } = string.Empty;

        public int PlatformID { get; set; }
    }
}
