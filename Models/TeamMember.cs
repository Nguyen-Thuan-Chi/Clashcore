namespace Clashcore.Models;

public class TeamMember
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string PlayerId { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public Team Team { get; set; } = null!;
    public ApplicationUser Player { get; set; } = null!;
}
