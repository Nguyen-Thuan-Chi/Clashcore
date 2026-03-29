using Clashcore.Data;
using Clashcore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Controllers;

public class LeaderboardController : Controller
{
    private readonly ApplicationDbContext _db;
    public LeaderboardController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var teams = await _db.Teams
            .Include(t => t.Captain)
            .ThenInclude(c => c.PlayerProfile)
            .OrderByDescending(t => t.Captain != null && t.Captain.PlayerProfile != null ? t.Captain.PlayerProfile.MMR : 0)
            .Take(100)
            .ToListAsync();
        return View(teams);
    }
}
