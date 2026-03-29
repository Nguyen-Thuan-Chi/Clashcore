using Clashcore.Models;

namespace Clashcore.Services;

public interface ITeamService
{
    Task<bool> IsUserCaptainAsync(string userId);
    Task<bool> DoesUserOwnTeamAsync(string userId);
    Task<bool> IsUserInAnyTeamAsync(string userId);
    Task<int?> GetUserTeamIdAsync(string userId);
    Task<Team?> GetCaptainTeamAsync(string userId);
    Task<bool> IsTeamLockedForTournamentAsync(int teamId);
}
