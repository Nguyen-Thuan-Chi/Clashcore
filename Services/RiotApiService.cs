using System.Text.Json;
using Clashcore.Data;
using Clashcore.Models;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Services;

/// <summary>
/// Calls Riot Games API to fetch LoL match data and caches it in the database.
/// API key is read from IConfiguration — NEVER hardcoded.
/// Rate limit: 20 req/s, 100 req/2min (Dev key).
/// </summary>
public class RiotApiService : IRiotApiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<RiotApiService> _logger;
    // RegionalRoute is determined dynamically by the input region
    public RiotApiService(HttpClient http, IConfiguration config,
        ApplicationDbContext db, ILogger<RiotApiService> logger)
    {
        _http = http;
        _config = config;
        _db = db;
        _logger = logger;
    }

    public async Task<RiotFetchResult> FetchAndCacheMatchesAsync(
        string userId, string gameName, string tagLine, string region, int count = 20)
    {
        var apiKey = _config["RiotApi:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return new RiotFetchResult(false, "Riot API key is not configured.", 0);

        try
        {
            var matchRoute = GetRegionalRoute(region);
            var accountRoute = GetAccountRoute(region);

            // Step 1: Get PUUID from Riot ID
            var puuid = await GetPuuidAsync(gameName, tagLine, accountRoute, apiKey);
            if (puuid == null)
                return new RiotFetchResult(false, $"Riot ID '{gameName}#{tagLine}' not found.", 0);

            // Step 2: Get summoner (for level + icon) — optional, not blocking
            // Step 3: Get ranked match IDs (ARAM excluded by using queue=420 for ranked solo)
            var matchIds = await GetMatchIdsAsync(puuid, matchRoute, count, apiKey);
            if (matchIds == null || matchIds.Count == 0)
                return new RiotFetchResult(true, null, 0);

            // Step 4: Fetch match details, skip already-cached matches
            var existingIds = (await _db.LolMatchCaches
                .Where(m => m.UserId == userId)
                .Select(m => m.MatchId)
                .ToListAsync()).ToHashSet();

            int fetched = 0;
            foreach (var matchId in matchIds)
            {
                if (existingIds.Contains(matchId)) continue; // Already cached

                var detail = await GetMatchDetailAsync(matchId, puuid, matchRoute, apiKey);
                if (detail == null) continue;

                _db.LolMatchCaches.Add(new LolMatchCache
                {
                    UserId = userId,
                    MatchId = matchId,
                    ChampionName = detail.ChampionName,
                    Win = detail.Win,
                    Kills = detail.Kills,
                    Deaths = detail.Deaths,
                    Assists = detail.Assists,
                    CS = detail.CS,
                    CSPerMin = detail.CSPerMin,
                    GameMode = detail.GameMode,
                    GameDurationSeconds = detail.GameDurationSeconds,
                    GameEndTimestamp = detail.GameEndTimestamp,
                    ParticipantsJson = detail.ParticipantsJson,
                    CachedAt = DateTime.UtcNow
                });

                fetched++;

                // Respectful rate limiting: 50ms gap between requests
                await Task.Delay(50);
            }

            await _db.SaveChangesAsync();
            return new RiotFetchResult(true, null, fetched);
        }
        catch (HttpRequestException ex) when ((int?)ex.StatusCode == 403 || (int?)ex.StatusCode == 401)
        {
            _logger.LogWarning("Riot API 401/403 — key may be expired or invalid.");
            return new RiotFetchResult(false, "Riot API key is expired or invalid. Please renew it.", 0);
        }
        catch (HttpRequestException ex) when ((int?)ex.StatusCode == 429)
        {
            _logger.LogWarning("Riot API rate limit hit.");
            return new RiotFetchResult(false, "Rate limit reached. Please try again later.", 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Riot API fetch error for user {UserId}", userId);
            return new RiotFetchResult(false, "An error occurred while fetching Riot data.", 0);
        }
    }

    // ─── Private helpers ──────────────────────────────────────────────────────

    private async Task<string?> GetPuuidAsync(string gameName, string tagLine, string route, string apiKey)
    {
        var url = $"https://{route}.api.riotgames.com/riot/account/v1/accounts/by-riot-id/{Uri.EscapeDataString(gameName)}/{Uri.EscapeDataString(tagLine)}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Add("X-Riot-Token", apiKey);

        var res = await _http.SendAsync(req);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();

        var json = await res.Content.ReadAsStreamAsync();
        var doc = await JsonDocument.ParseAsync(json);
        return doc.RootElement.GetProperty("puuid").GetString();
    }

    private async Task<List<string>?> GetMatchIdsAsync(string puuid, string route, int count, string apiKey)
    {
        // queue=420 = Ranked Solo/Duo. Remove for all modes.
        var url = $"https://{route}.api.riotgames.com/lol/match/v5/matches/by-puuid/{puuid}/ids?queue=420&count={count}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Add("X-Riot-Token", apiKey);

        var res = await _http.SendAsync(req);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();

        var json = await res.Content.ReadAsStreamAsync();
        var doc = await JsonDocument.ParseAsync(json);
        return doc.RootElement.EnumerateArray().Select(e => e.GetString()!).ToList();
    }

    private async Task<MatchDetailDto?> GetMatchDetailAsync(string matchId, string puuid, string route, string apiKey)
    {
        var url = $"https://{route}.api.riotgames.com/lol/match/v5/matches/{matchId}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Add("X-Riot-Token", apiKey);

        var res = await _http.SendAsync(req);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();

        var json = await res.Content.ReadAsStreamAsync();
        var doc = await JsonDocument.ParseAsync(json);

        var info = doc.RootElement.GetProperty("info");
        var participants = info.GetProperty("participants");

        // Find the participant matching our puuid
        JsonElement? me = null;
        foreach (var p in participants.EnumerateArray())
        {
            if (p.GetProperty("puuid").GetString() == puuid)
            {
                me = p;
                break;
            }
        }
        if (me == null) return null;

        var gameDuration = info.GetProperty("gameDuration").GetInt32();
        var gameEndTimestamp = info.GetProperty("gameEndTimestamp").GetInt64();
        var gameMode = info.GetProperty("gameMode").GetString() ?? "CLASSIC";

        int cs = me.Value.GetProperty("totalMinionsKilled").GetInt32()
                + me.Value.GetProperty("neutralMinionsKilled").GetInt32();
        double durationMin = gameDuration / 60.0;
        double csPerMin = durationMin > 0 ? Math.Round(cs / durationMin, 1) : 0;

        // Map all 10 participants into a lightweight DTO list
        var participantsList = new List<Clashcore.ViewModels.MatchParticipantDto>();
        foreach (var p in participants.EnumerateArray())
        {
            var pDto = new Clashcore.ViewModels.MatchParticipantDto
            {
                RiotIdGameName = p.TryGetProperty("riotIdGameName", out var gn) ? gn.GetString() ?? "" : p.GetProperty("summonerName").GetString() ?? "",
                ChampionName = p.GetProperty("championName").GetString() ?? "Unknown",
                TeamId = p.GetProperty("teamId").GetInt32(),
                Win = p.GetProperty("win").GetBoolean(),
                Puuid = p.GetProperty("puuid").GetString() ?? "",
                Kills = p.GetProperty("kills").GetInt32(),
                Deaths = p.GetProperty("deaths").GetInt32(),
                Assists = p.GetProperty("assists").GetInt32(),
                Item0 = p.GetProperty("item0").GetInt32(),
                Item1 = p.GetProperty("item1").GetInt32(),
                Item2 = p.GetProperty("item2").GetInt32(),
                Item3 = p.GetProperty("item3").GetInt32(),
                Item4 = p.GetProperty("item4").GetInt32(),
                Item5 = p.GetProperty("item5").GetInt32(),
                Item6 = p.GetProperty("item6").GetInt32(),
                Summoner1Id = p.GetProperty("summoner1Id").GetInt32(),
                Summoner2Id = p.GetProperty("summoner2Id").GetInt32(),
                TotalDamageDealtToChampions = p.GetProperty("totalDamageDealtToChampions").GetInt32(),
                WardsPlaced = p.GetProperty("wardsPlaced").GetInt32(),
                TotalMinionsKilled = p.GetProperty("totalMinionsKilled").GetInt32() + p.GetProperty("neutralMinionsKilled").GetInt32()
            };

            // Grab primary and secondary runes
            try {
                var perks = p.GetProperty("perks").GetProperty("styles");
                var primary = perks[0];
                var secondary = perks[1];
                pDto.PrimaryRuneId = primary.GetProperty("selections")[0].GetProperty("perk").GetInt32();
                pDto.SecondaryRuneStyle = secondary.GetProperty("style").GetInt32();
            } catch { } // fail silently for runes if riot changes API

            participantsList.Add(pDto);
        }

        string participantsJson = JsonSerializer.Serialize(participantsList);

        return new MatchDetailDto
        {
            ChampionName = me.Value.GetProperty("championName").GetString() ?? "Unknown",
            Win = me.Value.GetProperty("win").GetBoolean(),
            Kills = me.Value.GetProperty("kills").GetInt32(),
            Deaths = me.Value.GetProperty("deaths").GetInt32(),
            Assists = me.Value.GetProperty("assists").GetInt32(),
            CS = cs,
            CSPerMin = csPerMin,
            GameMode = gameMode,
            GameDurationSeconds = gameDuration,
            GameEndTimestamp = DateTimeOffset.FromUnixTimeMilliseconds(gameEndTimestamp).UtcDateTime,
            ParticipantsJson = participantsJson
        };
    }

    private record MatchDetailDto
    {
        public string ChampionName { get; init; } = "";
        public bool Win { get; init; }
        public int Kills { get; init; }
        public int Deaths { get; init; }
        public int Assists { get; init; }
        public int CS { get; init; }
        public double CSPerMin { get; init; }
        public string GameMode { get; init; } = "";
        public int GameDurationSeconds { get; init; }
        public DateTime GameEndTimestamp { get; init; }
        public string ParticipantsJson { get; init; } = "";
    }

    private string GetRegionalRoute(string region)
    {
        return region.ToUpper() switch
        {
            "NA1" or "BR1" or "LA1" or "LA2" => "americas",
            "KR" or "JP1" => "asia",
            "EUN1" or "EUW1" or "TR1" or "RU" => "europe",
            "OC1" or "PH2" or "SG2" or "TH2" or "TW2" or "VN2" => "sea",
            _ => "sea" // Match fallback
        };
    }

    private string GetAccountRoute(string region)
    {
        return region.ToUpper() switch
        {
            "NA1" or "BR1" or "LA1" or "LA2" => "americas",
            "EUN1" or "EUW1" or "TR1" or "RU" => "europe",
            _ => "asia" // Korea, Japan, and ALL SEA regions use asia for Account-V1
        };
    }
}
