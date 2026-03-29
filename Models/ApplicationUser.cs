using Microsoft.AspNetCore.Identity;

namespace Clashcore.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Riot Account Link
    public string? RiotGameName { get; set; }
    public string? RiotTagLine { get; set; }
    public string? RiotRegion { get; set; }
    public DateTime? LolStatsLastUpdated { get; set; }

    public PlayerProfile? PlayerProfile { get; set; }
    public ICollection<Team> CaptainedTeams { get; set; } = new List<Team>();
    public ICollection<TeamMember> TeamMemberships { get; set; } = new List<TeamMember>();
    public ICollection<LolMatchCache> LolMatches { get; set; } = new List<LolMatchCache>();
}
