namespace PlatformService.Dtos
{
    public class PlatformReadDto
    {
        public int PlatformID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string Cost { get; set; } = string.Empty;
    }
}
