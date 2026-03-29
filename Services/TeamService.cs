using Clashcore.Data;
using Clashcore.Models;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Services;

public class TeamService : ITeamService
{
    private readonly ApplicationDbContext _db;

    public TeamService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> IsUserCaptainAsync(string userId)
    {
        return await _db.Teams.AnyAsync(t => t.CaptainId == userId);
    }

    public async Task<bool> DoesUserOwnTeamAsync(string userId)
    {
        return await IsUserCaptainAsync(userId);
    }

    public async Task<bool> IsUserInAnyTeamAsync(string userId)
    {
        return await _db.TeamMembers.AnyAsync(tm => tm.PlayerId == userId);
    }

    public async Task<int?> GetUserTeamIdAsync(string userId)
    {
        var membership = await _db.TeamMembers.FirstOrDefaultAsync(tm => tm.PlayerId == userId);
        return membership?.TeamId;
    }

    public async Task<Team?> GetCaptainTeamAsync(string userId)
    {
        return await _db.Teams
            .Include(t => t.Members)
            .FirstOrDefaultAsync(t => t.CaptainId == userId);
    }

    public async Task<bool> IsTeamLockedForTournamentAsync(int teamId)
    {
        return await _db.TournamentRegistrations
            .Include(r => r.Tournament)
            .AnyAsync(r => r.TeamId == teamId
                && r.Status == RegistrationStatus.Approved
                && !r.Tournament.Status.Equals(TournamentStatus.Completed));
    }
}
