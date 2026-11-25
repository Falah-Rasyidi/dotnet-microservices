namespace CommandService.Models
{
    public class Command
    {
        public int CommandID { get; set; } = 0;
        public string HowTo { get; set; } = string.Empty;
        public string CommandLine { get; set; } = string.Empty;

        // Navigation properties
        public int PlatformID { get; set; }
        public Platform Platform { get; set; }
    }
}
