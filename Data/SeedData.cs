using Clashcore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        string[] roles = { "Admin", "Organizer", "Captain", "Player" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@system.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "System Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                context.PlayerProfiles.Add(new PlayerProfile
                {
                    UserId = adminUser.Id,
                    MMR = 1000
                });
                await context.SaveChangesAsync();
            }
        }

        await SeedProMatchesAsync(context);
    }

    private static async Task SeedProMatchesAsync(ApplicationDbContext context)
    {
        if (await context.ProTeams.AnyAsync()) return;

        var t1 = new ProTeam { Name = "T1", Region = "LCK", LogoUrl = "/images/pro/t1.svg" };
        var geng = new ProTeam { Name = "Gen.G", Region = "LCK", LogoUrl = "/images/pro/geng.svg" };
        var g2 = new ProTeam { Name = "G2 Esports", Region = "LEC", LogoUrl = "/images/pro/g2.svg" };
        var fnatic = new ProTeam { Name = "Fnatic", Region = "LEC", LogoUrl = "/images/pro/fnc.svg" };
        var jdg = new ProTeam { Name = "JDG Intel Esports", Region = "LPL", LogoUrl = "/images/pro/jdg.svg" };
        var blg = new ProTeam { Name = "Bilibili Gaming", Region = "LPL", LogoUrl = "/images/pro/blg.svg" };
        var c9 = new ProTeam { Name = "Cloud9", Region = "LCS", LogoUrl = "/images/pro/c9.svg" };
        var tl = new ProTeam { Name = "Team Liquid", Region = "LCS", LogoUrl = "/images/pro/tl.svg" };
        var dk = new ProTeam { Name = "Dplus KIA", Region = "LCK", LogoUrl = "/images/pro/dk.svg" };
        var hle = new ProTeam { Name = "Hanwha Life Esports", Region = "LCK", LogoUrl = "/images/pro/hle.svg" };

        context.ProTeams.AddRange(t1, geng, g2, fnatic, jdg, blg, c9, tl, dk, hle);
        await context.SaveChangesAsync();

        var now = DateTime.UtcNow;

        context.ProMatches.AddRange(
            new ProMatch
            {
                TeamAId = t1.Id, TeamBId = geng.Id,
                TournamentName = "LCK Spring 2026 — Playoffs",
                Status = ProMatchStatus.Finished,
                MatchTime = now.AddDays(-2),
                WinnerId = t1.Id
            },
            new ProMatch
            {
                TeamAId = g2.Id, TeamBId = fnatic.Id,
                TournamentName = "LEC Spring 2026 — Week 8",
                Status = ProMatchStatus.Live,
                MatchTime = now.AddMinutes(-45),
                WinnerId = null
            },
            new ProMatch
            {
                TeamAId = jdg.Id, TeamBId = blg.Id,
                TournamentName = "LPL Spring 2026 — Semifinals",
                Status = ProMatchStatus.Finished,
                MatchTime = now.AddDays(-1),
                WinnerId = jdg.Id
            },
            new ProMatch
            {
                TeamAId = c9.Id, TeamBId = tl.Id,
                TournamentName = "LCS Spring 2026 — Finals",
                Status = ProMatchStatus.Upcoming,
                MatchTime = now.AddDays(3).Date.AddHours(19),
                WinnerId = null
            },
            new ProMatch
            {
                TeamAId = dk.Id, TeamBId = hle.Id,
                TournamentName = "LCK Spring 2026 — Week 9",
                Status = ProMatchStatus.Upcoming,
                MatchTime = now.AddDays(1).Date.AddHours(17),
                WinnerId = null
            },
            new ProMatch
            {
                TeamAId = t1.Id, TeamBId = dk.Id,
                TournamentName = "LCK Spring 2026 — Semifinals",
                Status = ProMatchStatus.Upcoming,
                MatchTime = now.AddDays(5).Date.AddHours(18),
                WinnerId = null
            }
        );

        await context.SaveChangesAsync();
    }
}
