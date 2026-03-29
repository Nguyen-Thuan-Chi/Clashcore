using Clashcore.Models;

namespace Clashcore.ViewModels;

public class UserProfileViewModel
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;

    // Roles from ASP.NET Identity
    public List<string> SystemRoles { get; set; } = new();

    public int MMR { get; set; }
    public string RankTier { get; set; } = string.Empty;

    public int TotalMatches { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public string WinRateFormatted { get; set; } = "0%";

    // Snapshot of internal match history
    public List<PlayerMatchHistory> RecentMatches { get; set; } = new();

    // Riot / LoL stats (null = not linked)
    public LolStatsViewModel? LolStats { get; set; }
    public string? RiotId { get; set; } // "GameName#TAG" display
}

public class ProPlayerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string ProfileImageUrl { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public string TeamName { get; set; } = string.Empty;
    public string TeamLogoUrl { get; set; } = string.Empty;

    public int TournamentMatchesPlayed { get; set; }
    public string TournamentWinRate { get; set; } = "0%";
    
    // Fake mock KDA
    public string MockKDA { get; set; } = "0.0 / 0.0 / 0.0";
}

// ─── LoL Stats ViewModels ────────────────────────────────────────────────────

public class LolStatsViewModel
{
    // Performance (avg of cached matches)
    public double AvgKills { get; set; }
    public double AvgDeaths { get; set; }
    public double AvgAssists { get; set; }
    public double KDA => AvgDeaths > 0
        ? Math.Round((AvgKills + AvgAssists) / AvgDeaths, 2)
        : AvgKills + AvgAssists;
    public double WinRate { get; set; }    // 0–100
    public double AvgCSPerMin { get; set; }

    // Aggregate counts
    public int TotalGames { get; set; }
    public int TotalWins { get; set; }
    public int TotalLosses => TotalGames - TotalWins;

    // When last refreshed from Riot API
    public DateTime? LastUpdated { get; set; }

    // Top 3 most-played champions
    public List<ChampionStat> TopChampions { get; set; } = new();

    // Recent matches (newest first, up to 20)
    public List<LolMatchSummary> RecentMatches { get; set; } = new();
}

public class LolMatchSummary
{
    public string ChampionName { get; set; } = string.Empty;
    public bool Win { get; set; }
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    public int CS { get; set; }
    public double CSPerMin { get; set; }
    public string GameMode { get; set; } = string.Empty;
    public int GameDurationSeconds { get; set; }
    public DateTime GameEndTimestamp { get; set; }

    // Computed helpers
    public string KDAFormatted => $"{Kills}/{Deaths}/{Assists}";
    public string DurationFormatted => $"{GameDurationSeconds / 60}:{GameDurationSeconds % 60:D2}";
    public string TimeAgo
    {
        get
        {
            var diff = DateTime.UtcNow - GameEndTimestamp;
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m ago";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h ago";
            return $"{(int)diff.TotalDays}d ago";
        }
    }

    // 10-Player OP.GG fields
    public string ParticipantsJson { get; set; } = "[]";
    public List<MatchParticipantDto> BlueTeam { get; set; } = new();
    public List<MatchParticipantDto> RedTeam { get; set; } = new();
    
    public int BlueTeamKills { get; set; }
    public int RedTeamKills { get; set; }
    public int BlueTeamGold { get; set; }
    public int RedTeamGold { get; set; }
}

public class MatchParticipantDto
{
    public string RiotIdGameName { get; set; } = string.Empty;
    public string ChampionName { get; set; } = string.Empty;
    public int TeamId { get; set; } // 100 or 200
    public bool Win { get; set; }
    public string Puuid { get; set; } = string.Empty;
    
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    
    public int Item0 { get; set; }
    public int Item1 { get; set; }
    public int Item2 { get; set; }
    public int Item3 { get; set; }
    public int Item4 { get; set; }
    public int Item5 { get; set; }
    public int Item6 { get; set; }
    
    public int Summoner1Id { get; set; }
    public int Summoner2Id { get; set; }
    
    public int PrimaryRuneId { get; set; }
    public int SecondaryRuneStyle { get; set; }
    
    public int TotalDamageDealtToChampions { get; set; }
    public int WardsPlaced { get; set; }
    public int TotalMinionsKilled { get; set; }

    // UI Runtime properties (not saved in JSON blob)
    public bool IsSelf { get; set; }
    public bool IsMvp { get; set; }
    public bool IsAce { get; set; }
    public string OpScore { get; set; } = "0.0";
    public int RankInGame { get; set; }
    
    // UI Format Helpers
    public string KDAFormatted => $"{Kills}/{Deaths}/{Assists}";
    public double KDA => Deaths > 0 ? Math.Round((Kills + Assists) / (double)Deaths, 2) : Kills + Assists;
}

public class ChampionStat
{
    public string ChampionName { get; set; } = string.Empty;
    public int GamesPlayed { get; set; }
    public int Wins { get; set; }
    public double WinRate => GamesPlayed > 0 ? Math.Round(Wins * 100.0 / GamesPlayed, 0) : 0;
    public double AvgKills { get; set; }
    public double AvgDeaths { get; set; }
    public double AvgAssists { get; set; }
    public double KDA => AvgDeaths > 0
        ? Math.Round((AvgKills + AvgAssists) / AvgDeaths, 2)
        : AvgKills + AvgAssists;
}
