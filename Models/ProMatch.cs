namespace Clashcore.Models;

public enum ProMatchStatus
{
    Upcoming,
    Live,
    Finished
}

public class ProMatch
{
    public int Id { get; set; }
    public int TeamAId { get; set; }
    public int TeamBId { get; set; }
    public string TournamentName { get; set; } = string.Empty;
    public ProMatchStatus Status { get; set; } = ProMatchStatus.Upcoming;
    public DateTime MatchTime { get; set; }
    public int? WinnerId { get; set; }

    public ProTeam TeamA { get; set; } = null!;
    public ProTeam TeamB { get; set; } = null!;
    public ProTeam? Winner { get; set; }
}
