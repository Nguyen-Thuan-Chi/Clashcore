using Clashcore.Models;
using Clashcore.Services;
using Clashcore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Clashcore.Controllers;

public class TournamentController : Controller
{
    private readonly ITournamentService _tournamentService;
    private readonly IBracketService _bracketService;
    private readonly ITeamService _teamService;
    private readonly UserManager<ApplicationUser> _userManager;

    public TournamentController(ITournamentService tournamentService,
        IBracketService bracketService, ITeamService teamService,
        UserManager<ApplicationUser> userManager)
    {
        _tournamentService = tournamentService;
        _bracketService = bracketService;
        _teamService = teamService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
        => View(await _tournamentService.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var tournament = await _tournamentService.GetByIdWithDetailsAsync(id);
        if (tournament == null) return NotFound();

        var stats = await _tournamentService.GetRegistrationStatsAsync(id);
        ViewBag.Stats = stats;

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User)!;
            var captainTeam = await _teamService.GetCaptainTeamAsync(userId);
            ViewBag.CaptainTeam = captainTeam;

            if (captainTeam != null)
            {
                var existingReg = tournament.Registrations
                    .FirstOrDefault(r => r.TeamId == captainTeam.Id);
                ViewBag.ExistingRegistration = existingReg;
            }
        }

        return View(tournament);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateTournamentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var userId = _userManager.GetUserId(User)!;
        var tournament = await _tournamentService.CreateAsync(model.Name, model.Description, model.MaxTeams, userId);
        TempData["Success"] = "Tournament created successfully!";
        return RedirectToAction("Details", new { id = tournament.Id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> OpenRegistration(int id)
    {
        await _tournamentService.OpenRegistrationAsync(id);
        TempData["Success"] = "Registration is now open!";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Captain")]
    public async Task<IActionResult> RegisterTeam(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var captainTeam = await _teamService.GetCaptainTeamAsync(userId);

        if (captainTeam == null)
        {
            TempData["Error"] = "You don't have a team to register.";
            return RedirectToAction("Details", new { id });
        }

        var (success, message) = await _tournamentService.RegisterTeamAsync(id, captainTeam.Id, userId);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("Details", new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Organizer")]
    public async Task<IActionResult> ApproveRegistration(int id, int tournamentId)
    {
        var (success, message) = await _tournamentService.ApproveRegistrationAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("Details", new { id = tournamentId });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Organizer")]
    public async Task<IActionResult> RejectRegistration(int id, int tournamentId)
    {
        var (success, message) = await _tournamentService.RejectRegistrationAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("Details", new { id = tournamentId });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> GenerateBracket(int id)
    {
        try
        {
            await _bracketService.GenerateBracketAsync(id);
            TempData["Success"] = "Bracket generated! Tournament is now locked.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Bracket", new { id });
    }

    public async Task<IActionResult> Bracket(int id)
    {
        var tournament = await _tournamentService.GetByIdWithDetailsAsync(id);
        if (tournament == null) return NotFound();
        return View(tournament);
    }
}
