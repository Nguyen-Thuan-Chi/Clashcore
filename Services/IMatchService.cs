namespace Clashcore.Services;

public interface IMatchService
{
    Task<bool> EnterResultAsync(int matchId, int winnerTeamId, int winnerScore, int loserScore);
}
