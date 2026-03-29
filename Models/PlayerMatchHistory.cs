namespace Clashcore.Models;

public enum MatchType
{
    Rank,
    Tournament
}

public class PlayerMatchHistory
{
    public int Id { get; set; }

    // Owner of the history record
    public string PlayerId { get; set; } = string.Empty;
    public ApplicationUser Player { get; set; } = null!;

    public int? MatchId { get; set; }
    public Match? Match { get; set; }

    // Snapshot references
    public int? TeamIdAtMatchTime { get; set; }
    public Team? TeamAtMatchTime { get; set; }

    public string? OpponentPlayerId { get; set; }
    public ApplicationUser? OpponentPlayer { get; set; }

    public int? OpponentTeamId { get; set; }
    public Team? OpponentTeam { get; set; }

    public bool IsWinner { get; set; }
    public string Score { get; set; } = string.Empty;
    public MatchType Type { get; set; } = MatchType.Rank;
    public DateTime Date { get; set; } = DateTime.UtcNow;
}
