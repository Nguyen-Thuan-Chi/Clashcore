using Clashcore.Data;
using Clashcore.Models;
using Clashcore.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Services;

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<UserProfileViewModel?> GetUserProfileAsync(string username)
    {
        var user = await _userManager.FindByNameAsync(username)
                ?? await _userManager.Users.FirstOrDefaultAsync(u => u.DisplayName == username)
                ?? await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == username + "@test.com");

        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var profile = await _context.PlayerProfiles
            .FirstOrDefaultAsync(p => p.UserId == user.Id);

        int mmr = profile?.MMR ?? 1000;

        string rankTier = mmr switch
        {
            >= 1200 => "Diamond",
            >= 1000 => "Gold",
            >= 800  => "Silver",
            _       => "Bronze"
        };

        var history = await _context.PlayerMatchHistories
            .Include(h => h.TeamAtMatchTime)
            .Include(h => h.OpponentTeam)
            .Include(h => h.OpponentPlayer)
            .Where(h => h.PlayerId == user.Id)
            .OrderByDescending(h => h.Date)
            .ToListAsync();

        int totalMatches = history.Count;
        int wins = history.Count(h => h.IsWinner);
        int losses = totalMatches - wins;
        string winRate = totalMatches > 0 ? $"{(wins * 100.0 / totalMatches):0}%" : "0%";

        // Build LoL stats from cached matches (never calls Riot API here)
        LolStatsViewModel? lolStats = null;
        string? riotId = null;

        if (!string.IsNullOrWhiteSpace(user.RiotGameName))
        {
            riotId = $"{user.RiotGameName}#{user.RiotTagLine}";

            var cached = await _context.LolMatchCaches
                .Where(m => m.UserId == user.Id)
                .OrderByDescending(m => m.GameEndTimestamp)
                .Take(20)
                .ToListAsync();

            if (cached.Count > 0)
            {
                // Aggregate stats
                int totalWins = cached.Count(m => m.Win);
                double avgK = cached.Average(m => m.Kills);
                double avgD = cached.Average(m => m.Deaths);
                double avgA = cached.Average(m => m.Assists);
                double avgCS = cached.Average(m => m.CSPerMin);

                // Top 3 champions
                var topChamps = cached
                    .GroupBy(m => m.ChampionName)
                    .Select(g => new ChampionStat
                    {
                        ChampionName = g.Key,
                        GamesPlayed = g.Count(),
                        Wins = g.Count(m => m.Win),
                        AvgKills = Math.Round(g.Average(m => m.Kills), 1),
                        AvgDeaths = Math.Round(g.Average(m => m.Deaths), 1),
                        AvgAssists = Math.Round(g.Average(m => m.Assists), 1)
                    })
                    .OrderByDescending(c => c.GamesPlayed)
                    .Take(3)
                    .ToList();

                // Recent match summaries with 10-player data parsed
                var recentMatches = new List<LolMatchSummary>();
                foreach (var m in cached)
                {
                    var summary = new LolMatchSummary
                    {
                        ChampionName = m.ChampionName,
                        Win = m.Win,
                        Kills = m.Kills,
                        Deaths = m.Deaths,
                        Assists = m.Assists,
                        CS = m.CS,
                        CSPerMin = m.CSPerMin,
                        GameMode = m.GameMode,
                        GameDurationSeconds = m.GameDurationSeconds,
                        GameEndTimestamp = m.GameEndTimestamp,
                        ParticipantsJson = m.ParticipantsJson
                    };

                    if (!string.IsNullOrWhiteSpace(m.ParticipantsJson) && m.ParticipantsJson != "[]")
                    {
                        try
                        {
                            var participants = System.Text.Json.JsonSerializer.Deserialize<List<MatchParticipantDto>>(m.ParticipantsJson);
                            if (participants != null && participants.Count > 0)
                            {
                                // Attach frontend UI helpers
                                foreach (var p in participants)
                                {
                                    p.IsSelf = p.Puuid == riotId || string.Equals(p.ChampionName, m.ChampionName, StringComparison.OrdinalIgnoreCase);
                                    // simple OP score calc
                                    double op = p.KDA + (p.TotalDamageDealtToChampions / 15000.0) + (p.WardsPlaced * 0.1);
                                    p.OpScore = Math.Round(op, 1).ToString();
                                }

                                summary.BlueTeam = participants.Where(p => p.TeamId == 100).ToList();
                                summary.RedTeam = participants.Where(p => p.TeamId == 200).ToList();

                                // Simple MVP / ACE logic (highest score on winning/losing team)
                                var winMvp = participants.Where(p => p.Win).OrderByDescending(p => double.Parse(p.OpScore)).FirstOrDefault();
                                var loseAce = participants.Where(p => !p.Win).OrderByDescending(p => double.Parse(p.OpScore)).FirstOrDefault();
                                
                                if (winMvp != null) winMvp.IsMvp = true;
                                if (loseAce != null) loseAce.IsAce = true;

                                // Basic Totals
                                summary.BlueTeamKills = summary.BlueTeam.Sum(p => p.Kills);
                                summary.RedTeamKills = summary.RedTeam.Sum(p => p.Kills);
                            }
                        }
                        catch { /* Ignore invalid JSON */ }
                    }
                    recentMatches.Add(summary);
                }

                lolStats = new LolStatsViewModel
                {
                    TotalGames = cached.Count,
                    TotalWins = totalWins,
                    WinRate = Math.Round(totalWins * 100.0 / cached.Count, 0),
                    AvgKills = Math.Round(avgK, 1),
                    AvgDeaths = Math.Round(avgD, 1),
                    AvgAssists = Math.Round(avgA, 1),
                    AvgCSPerMin = Math.Round(avgCS, 1),
                    LastUpdated = user.LolStatsLastUpdated,
                    TopChampions = topChamps,
                    RecentMatches = recentMatches
                };
            }
            else
            {
                // Linked but no data yet — show empty state
                lolStats = new LolStatsViewModel
                {
                    LastUpdated = user.LolStatsLastUpdated
                };
            }
        }

        return new UserProfileViewModel
        {
            Username = user.UserName!,
            DisplayName = user.DisplayName,
            SystemRoles = roles.ToList(),
            MMR = mmr,
            RankTier = rankTier,
            TotalMatches = totalMatches,
            Wins = wins,
            Losses = losses,
            WinRateFormatted = winRate,
            RecentMatches = history.Take(15).ToList(),
            LolStats = lolStats,
            RiotId = riotId
        };
    }

    public async Task<ProPlayerViewModel?> GetProPlayerAsync(int id)
    {
        var pro = await _context.ProPlayers
            .Include(p => p.Team)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pro == null) return null;

        // Calculate team stats based on Tournament ProMatch for WinRate
        var teamMatches = await _context.ProMatches
            .Where(m => m.TeamAId == pro.TeamId || m.TeamBId == pro.TeamId)
            .ToListAsync();

        int played = teamMatches.Count;
        int wins = teamMatches.Count(m => m.WinnerId == pro.TeamId);
        string winRate = played > 0 ? $"{(wins * 100.0 / played):0}%" : "0%";

        return new ProPlayerViewModel
        {
            Id = pro.Id,
            Name = pro.Name,
            Role = pro.Role,
            ProfileImageUrl = pro.ProfileImageUrl,
            Country = pro.Country,
            TeamName = pro.Team.Name,
            TeamLogoUrl = pro.Team.LogoUrl,
            TournamentMatchesPlayed = played,
            TournamentWinRate = winRate,
            MockKDA = "3.5 / 1.2 / 6.8" // Fake mock KDA as requested
        };
    }
}
