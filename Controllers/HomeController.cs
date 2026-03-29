using Clashcore.Data;
using Clashcore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.ActiveTournaments = await _db.Tournaments
            .Where(t => t.Status != TournamentStatus.Draft && t.Status != TournamentStatus.Completed)
            .OrderByDescending(t => t.CreatedAt)
            .Take(4)
            .ToListAsync();

        ViewBag.TopPlayers = await _db.PlayerProfiles
            .Include(p => p.User)
            .OrderByDescending(p => p.MMR)
            .Take(5)
            .ToListAsync();

        ViewBag.TotalPlayers = await _db.PlayerProfiles.CountAsync();
        ViewBag.TotalTeams = await _db.Teams.CountAsync();
        ViewBag.TotalTournaments = await _db.Tournaments.CountAsync();

        return View();
    }
}
