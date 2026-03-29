namespace Clashcore.Services;

public interface IBracketService
{
    Task GenerateBracketAsync(int tournamentId);
}
