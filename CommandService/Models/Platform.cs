namespace CommandService.Models
{
    public class Platform
    {
        public int PlatformID { get; set; } = 0;
        public int ExternalID { get; set; } = 0;
        public string Name { get; set; } = string.Empty;

        // Navigation properties
        public List<Command> Commands { get; set; }
    }
}
