using Clashcore.Data;
using Clashcore.Models;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Services;

public class BracketService : IBracketService
{
    private readonly ApplicationDbContext _db;
    public BracketService(ApplicationDbContext db) => _db = db;

    public async Task GenerateBracketAsync(int tournamentId)
    {
        var tournament = await _db.Tournaments.FindAsync(tournamentId)
            ?? throw new InvalidOperationException("Tournament not found");

        if (tournament.IsLocked)
            throw new InvalidOperationException("Tournament is already locked");

        var teamIds = await _db.TournamentRegistrations
            .Where(r => r.TournamentId == tournamentId && r.Status == RegistrationStatus.Approved)
            .Select(r => r.TeamId)
            .ToListAsync();

        if (teamIds.Count < 2)
            throw new InvalidOperationException("Need at least 2 approved teams");

        var rng = new Random();
        teamIds = teamIds.OrderBy(_ => rng.Next()).ToList();

        int totalSlots = 1;
        while (totalSlots < teamIds.Count) totalSlots *= 2;
        int numByes = totalSlots - teamIds.Count;
        int totalRounds = (int)Math.Log2(totalSlots);

        // Create matches for each round (from final down to round 1 for linking)
        var matchesByRound = new Dictionary<int, List<Match>>();

        for (int round = 1; round <= totalRounds; round++)
        {
            int matchCount = totalSlots / (int)Math.Pow(2, round);
            var roundMatches = new List<Match>();
            for (int order = 1; order <= matchCount; order++)
            {
                var match = new Match
                {
                    TournamentId = tournamentId,
                    Round = round,
                    MatchOrder = order
                };
                roundMatches.Add(match);
                _db.Matches.Add(match);
            }
            matchesByRound[round] = roundMatches;
        }

        await _db.SaveChangesAsync();

        // Link NextMatchId: every 2 consecutive matches in round N feed into 1 match in round N+1
        for (int round = 1; round < totalRounds; round++)
        {
            var current = matchesByRound[round];
            var next = matchesByRound[round + 1];
            for (int i = 0; i < current.Count; i++)
                current[i].NextMatchId = next[i / 2].Id;
        }

        await _db.SaveChangesAsync();

        // Place teams in Round 1
        // First numByes matches get BYE (1 real team, auto-advance)
        // Remaining matches get 2 real teams
        var r1 = matchesByRound[1];
        int teamIdx = 0;

        for (int i = 0; i < r1.Count; i++)
        {
            var match = r1[i];

            if (i < numByes)
            {
                match.IsBye = true;
                var tid = teamIds[teamIdx++];

                _db.MatchParticipants.Add(new MatchParticipant
                {
                    MatchId = match.Id,
                    TeamId = tid,
                    IsWinner = true,
                    Score = 0
                });

                // Advance to next round
                if (match.NextMatchId.HasValue)
                {
                    _db.MatchParticipants.Add(new MatchParticipant
                    {
                        MatchId = match.NextMatchId.Value,
                        TeamId = tid,
                        Score = 0,
                        IsWinner = false
                    });
                }
            }
            else
            {
                var t1 = teamIds[teamIdx++];
                var t2 = teamIds[teamIdx++];

                _db.MatchParticipants.Add(new MatchParticipant { MatchId = match.Id, TeamId = t1 });
                _db.MatchParticipants.Add(new MatchParticipant { MatchId = match.Id, TeamId = t2 });
            }
        }

        tournament.IsLocked = true;
        tournament.Status = TournamentStatus.BracketGenerated;
        await _db.SaveChangesAsync();
    }
}
