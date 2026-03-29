using Clashcore.Data;
using Clashcore.Services;
using Clashcore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Controllers;

[Authorize(Roles = "Admin,Organizer")]
public class MatchController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IMatchService _matchService;

    public MatchController(ApplicationDbContext db, IMatchService matchService)
    {
        _db = db;
        _matchService = matchService;
    }

    public async Task<IActionResult> EnterResult(int id)
    {
        var match = await _db.Matches
            .Include(m => m.Participants).ThenInclude(p => p.Team)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (match == null) return NotFound();
        if (match.IsBye || match.Participants.Count != 2)
        {
            TempData["Error"] = "Cannot enter result for this match.";
            return RedirectToAction("Bracket", "Tournament", new { id = match.TournamentId });
        }

        if (match.Participants.Any(p => p.IsWinner))
        {
            TempData["Error"] = "Result already entered for this match.";
            return RedirectToAction("Bracket", "Tournament", new { id = match.TournamentId });
        }

        var teams = match.Participants.ToList();
        var vm = new EnterResultViewModel
        {
            MatchId = match.Id,
            Team1Id = teams[0].TeamId,
            Team1Name = teams[0].Team.Name,
            Team2Id = teams[1].TeamId,
            Team2Name = teams[1].Team.Name
        };

        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EnterResult(EnterResultViewModel model)
    {
        var match = await _db.Matches.FindAsync(model.MatchId);
        if (match == null) return NotFound();

        var success = await _matchService.EnterResultAsync(
            model.MatchId, model.WinnerTeamId, model.WinnerScore, model.LoserScore);

        TempData[success ? "Success" : "Error"] = success
            ? "Match result recorded!"
            : "Failed to enter result.";

        return RedirectToAction("Bracket", "Tournament", new { id = match.TournamentId });
    }
}
