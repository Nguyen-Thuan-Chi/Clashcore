using Clashcore.Data;
using Clashcore.Models;
using Clashcore.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Clashcore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITournamentService _tournamentService;
    private readonly IBracketService _bracketService;

    public TestController(
        ApplicationDbContext db, 
        UserManager<ApplicationUser> userManager,
        ITournamentService tournamentService,
        IBracketService bracketService)
    {
        _db = db;
        _userManager = userManager;
        _tournamentService = tournamentService;
        _bracketService = bracketService;
    }

    [HttpGet("run")]
    public async Task<IActionResult> RunTest()
    {
        try
        {
            var results = new List<string>();
            // 1. Create 4 teams with 5 users each
            for (int i = 1; i <= 4; i++)
            {
                var teamId = Guid.NewGuid().ToString("N").Substring(0, 4);
                var captainEmail = $"test.captain{teamId}@test.com";
                var captain = await GetOrCreateUserAsync(captainEmail, $"Test Captain {teamId}");
                await _userManager.AddToRoleAsync(captain, "Captain");

                var team = new Team { Name = $"Test Team {teamId}", Tag = $"TT{teamId}", CaptainId = captain.Id };
                _db.Teams.Add(team);
                await _db.SaveChangesAsync();

                _db.TeamMembers.Add(new TeamMember { TeamId = team.Id, PlayerId = captain.Id });
                await _db.SaveChangesAsync();

                results.Add($"Created Team {team.Id} with Captain {captainEmail}");

                for (int j = 1; j <= 4; j++)
                {
                    var playerEmail = $"test.player{teamId}.{j}@test.com";
                    var player = await GetOrCreateUserAsync(playerEmail, $"Test Player {teamId}-{j}");
                    await _userManager.AddToRoleAsync(player, "Player");
                    
                    _db.TeamMembers.Add(new TeamMember { TeamId = team.Id, PlayerId = player.Id });
                }
                await _db.SaveChangesAsync();
                results.Add($"Added 4 players to Team {team.Id}");
            }

            // 2. Create Tournament
            var adminUser = await _userManager.FindByEmailAsync("admin@system.com");
            var tournament = await _tournamentService.CreateAsync($"Test Tournament {DateTime.Now.Ticks}", "Test Desc", 4, adminUser!.Id);
            results.Add($"Created Tournament {tournament.Id}");

            await _tournamentService.OpenRegistrationAsync(tournament.Id);
            results.Add($"Opened Registration for Tournament {tournament.Id}");

            // 3. Register Teams
            var allTeams = _db.Teams.OrderByDescending(t => t.Id).Take(4).ToList();
            foreach (var t in allTeams)
            {
                var regResult = await _tournamentService.RegisterTeamAsync(tournament.Id, t.Id, t.CaptainId);
                results.Add($"Team {t.Id} registration: {(regResult.Success ? "Success" : regResult.Message)}");
                
                var registration = _db.TournamentRegistrations.FirstOrDefault(r => r.TeamId == t.Id && r.TournamentId == tournament.Id);
                if (registration != null) {
                    var approveResult = await _tournamentService.ApproveRegistrationAsync(registration.Id);
                    results.Add($"Approved registration for Team {t.Id}: {(approveResult.Success ? "Success" : approveResult.Message)}");
                }
            }

            // 4. Generate Bracket
            await _bracketService.GenerateBracketAsync(tournament.Id);
            results.Add($"Generated bracket for Tournament {tournament.Id}");

            // Verify Matches
            var matches = _db.Matches.Where(m => m.TournamentId == tournament.Id).ToList();
            results.Add($"Total matches generated: {matches.Count}");
            foreach(var m in matches) {
                var teamNames = string.Join(" vs ", _db.MatchParticipants.Where(p => p.MatchId == m.Id).Select(p => p.Team.Name));
                results.Add($"Match {m.Id} (Round {m.Round}): {teamNames}");
            }
            
            return Ok(new { Success = true, Log = results });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Success = false, Error = ex.Message, StackTrace = ex.StackTrace, Inner = ex.InnerException?.Message });
        }
    }

    private async Task<ApplicationUser> GetOrCreateUserAsync(string email, string displayName)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email, DisplayName = displayName, EmailConfirmed = true };
            var res = await _userManager.CreateAsync(user, "Test1234!");
            if (res.Succeeded)
            {
                _db.PlayerProfiles.Add(new PlayerProfile { UserId = user.Id, MMR = 1200 });
                await _db.SaveChangesAsync();
            }
            else
            {
                throw new Exception($"Failed to create user {email}: {string.Join(", ", res.Errors.Select(e => e.Description))}");
            }
        }
        return user;
    }
}
