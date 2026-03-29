namespace Clashcore.Models;

public class ProPlayer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Top, Jgl, Mid, ADC, Sup
    public string ProfileImageUrl { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public int TeamId { get; set; }
    public ProTeam Team { get; set; } = null!;
}
