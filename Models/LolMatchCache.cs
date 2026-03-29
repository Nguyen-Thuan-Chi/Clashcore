namespace Clashcore.Models;

/// <summary>
/// Cached LoL match data per user — populated on "Update Stats" click, not on every profile load.
/// This prevents hammering the Riot API and avoids rate limiting.
/// </summary>
public class LolMatchCache
{
    public int Id { get; set; }

    // FK to ApplicationUser
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    // Riot match identifier (unique per match)
    public string MatchId { get; set; } = string.Empty;

    // Champion
    public string ChampionName { get; set; } = string.Empty;

    // Result
    public bool Win { get; set; }

    // KDA
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }

    // Farm
    public int CS { get; set; }
    public double CSPerMin { get; set; }

    // Game info
    public string GameMode { get; set; } = string.Empty;
    public int GameDurationSeconds { get; set; }
    public DateTime GameEndTimestamp { get; set; }

    // JSON array of 10 match participants for OP.GG UI
    public string ParticipantsJson { get; set; } = "[]";

    // Audit
    public DateTime CachedAt { get; set; } = DateTime.UtcNow;
}
