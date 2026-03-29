namespace Clashcore.Models;

public class MatchParticipant
{
    public int Id { get; set; }
    public int MatchId { get; set; }
    public int TeamId { get; set; }
    public int Score { get; set; }
    public bool IsWinner { get; set; }

    public Match Match { get; set; } = null!;
    public Team Team { get; set; } = null!;
}
