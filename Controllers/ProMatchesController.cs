using Clashcore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Controllers;

public class ProMatchesController : Controller
{
    private readonly ApplicationDbContext _db;
    public ProMatchesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var matches = await _db.ProMatches
            .Include(m => m.TeamA)
            .Include(m => m.TeamB)
            .Include(m => m.Winner)
            .OrderByDescending(m => m.Status == Models.ProMatchStatus.Live ? 0 : 1)
            .ThenBy(m => m.MatchTime)
            .ToListAsync();
        return View(matches);
    }
}
