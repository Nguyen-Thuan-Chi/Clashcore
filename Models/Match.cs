namespace Clashcore.Models;

public class Match
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public int Round { get; set; }
    public int MatchOrder { get; set; }
    public int? NextMatchId { get; set; }
    public bool IsBye { get; set; }

    public Tournament Tournament { get; set; } = null!;
    public Match? NextMatch { get; set; }
    public ICollection<Match> PreviousMatches { get; set; } = new List<Match>();
    public ICollection<MatchParticipant> Participants { get; set; } = new List<MatchParticipant>();
}
