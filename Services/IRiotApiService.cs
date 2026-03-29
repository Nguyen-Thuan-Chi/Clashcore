namespace Clashcore.Services;

public interface IRiotApiService
{
    /// <summary>
    /// Fetch up to <paramref name="count"/> recent ranked matches and 
    /// upsert them into the LolMatchCache table for the given user.
    /// </summary>
    Task<RiotFetchResult> FetchAndCacheMatchesAsync(string userId, string gameName, string tagLine, string region, int count = 20);
}

public record RiotFetchResult(bool Success, string? ErrorMessage, int MatchesFetched);
