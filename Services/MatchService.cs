using Clashcore.Data;
using Clashcore.Models;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Services;

public class MatchService : IMatchService
{
    private readonly ApplicationDbContext _db;
    public MatchService(ApplicationDbContext db) => _db = db;

    public async Task<bool> EnterResultAsync(int matchId, int winnerTeamId, int winnerScore, int loserScore)
    {
        var match = await _db.Matches
            .Include(m => m.Participants)
            .FirstOrDefaultAsync(m => m.Id == matchId);

        if (match == null || match.IsBye) return false;
        if (match.Participants.Count != 2) return false;
        if (match.Participants.Any(p => p.IsWinner)) return false; // already has result

        var winner = match.Participants.FirstOrDefault(p => p.TeamId == winnerTeamId);
        var loser = match.Participants.FirstOrDefault(p => p.TeamId != winnerTeamId);
        if (winner == null || loser == null) return false;

        winner.IsWinner = true;
        winner.Score = winnerScore;
        loser.IsWinner = false;
        loser.Score = loserScore;

        // Advance winner to next match
        if (match.NextMatchId.HasValue)
        {
            _db.MatchParticipants.Add(new MatchParticipant
            {
                MatchId = match.NextMatchId.Value,
                TeamId = winnerTeamId,
                Score = 0,
                IsWinner = false
            });
        }

        // Update MMR: winners +25, losers -15
        var winnerPlayerIds = await _db.TeamMembers
            .Where(tm => tm.TeamId == winnerTeamId).Select(tm => tm.PlayerId).ToListAsync();
        var loserPlayerIds = await _db.TeamMembers
            .Where(tm => tm.TeamId == loser.TeamId).Select(tm => tm.PlayerId).ToListAsync();

        var winProfiles = await _db.PlayerProfiles
            .Where(p => winnerPlayerIds.Contains(p.UserId)).ToListAsync();
        foreach (var p in winProfiles) p.MMR += 25;

        var loseProfiles = await _db.PlayerProfiles
            .Where(p => loserPlayerIds.Contains(p.UserId)).ToListAsync();
        foreach (var p in loseProfiles) p.MMR -= 15;

        // Check if final match → complete tournament
        if (!match.NextMatchId.HasValue)
        {
            var tournament = await _db.Tournaments.FindAsync(match.TournamentId);
            if (tournament != null) tournament.Status = TournamentStatus.Completed;
        }

        await _db.SaveChangesAsync();
        return true;
    }
}
