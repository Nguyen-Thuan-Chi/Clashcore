using Clashcore.Data;
using Clashcore.Models;
using Clashcore.Services;
using Clashcore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Controllers;

public class TeamController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITournamentService _tournamentService;
    private readonly ITeamService _teamService;

    public TeamController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITournamentService tournamentService, ITeamService teamService)
    {
        _db = db;
        _userManager = userManager;
        _signInManager = signInManager;
        _tournamentService = tournamentService;
        _teamService = teamService;
    }

    public async Task<IActionResult> Index()
    {
        var teams = await _db.Teams.Include(t => t.Captain).Include(t => t.Members)
            .OrderByDescending(t => t.CreatedAt).ToListAsync();
        
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User)!;
            ViewBag.HasTeam = await _teamService.IsUserInAnyTeamAsync(userId);
            ViewBag.UserTeamId = await _teamService.GetUserTeamIdAsync(userId);
        }

        return View(teams);
    }

    public async Task<IActionResult> Details(int id)
    {
        var team = await _db.Teams
            .Include(t => t.Captain)
            .Include(t => t.Members).ThenInclude(m => m.Player).ThenInclude(p => p.PlayerProfile)
            .Include(t => t.Registrations).ThenInclude(r => r.Tournament)
            .FirstOrDefaultAsync(t => t.Id == id);
            
        if (team == null) return NotFound();

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User)!;
            ViewBag.CurrentUserId = userId;
            ViewBag.IsMember = team.Members.Any(m => m.PlayerId == userId);
            
            // Fetch vote data
            ViewBag.Votes = await _db.TeamDeleteVotes.Where(v => v.TeamId == id).ToListAsync();
            // Did a delete request initiate? (i.e. are there any votes?)
            ViewBag.DeleteInitiated = await _db.TeamDeleteVotes.AnyAsync(v => v.TeamId == id);
            
            int totalMembers = team.Members.Count;
            int req = totalMembers <= 3 ? (totalMembers == 1 ? 1 : 2) : 3;
            ViewBag.RequiredApprovals = req;
            ViewBag.CurrentApprovals = await _db.TeamDeleteVotes.CountAsync(v => v.TeamId == id && v.Approved);
        }

        return View(team);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User)!;
        if (await _teamService.IsUserInAnyTeamAsync(userId))
        {
            TempData["Error"] = "You already belong to a team. A player can only be on one team.";
            var existingId = await _teamService.GetUserTeamIdAsync(userId);
            return existingId.HasValue ? RedirectToAction("Details", new { id = existingId.Value }) : RedirectToAction("Index");
        }
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Create(CreateTeamViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();
        var userId = user.Id;

        if (await _teamService.IsUserInAnyTeamAsync(userId))
        {
            TempData["Error"] = "You already belong to a team.";
            return RedirectToAction("Index");
        }

        if (await _db.Teams.AnyAsync(t => t.Name == model.Name))
        {
            ModelState.AddModelError("Name", "Team name already taken");
            return View(model);
        }

        var team = new Team
        {
            Name = model.Name,
            Tag = model.Tag.ToUpper(),
            CaptainId = userId,
            AvatarUrl = string.IsNullOrWhiteSpace(model.AvatarUrl) ? "/images/team-avatars/1.svg" : model.AvatarUrl
        };
        _db.Teams.Add(team);
        await _db.SaveChangesAsync(); // Generates team.Id

        _db.TeamMembers.Add(new TeamMember { TeamId = team.Id, PlayerId = userId });
        await _db.SaveChangesAsync();

        if (!await _userManager.IsInRoleAsync(user, "Captain"))
        {
            await _userManager.AddToRoleAsync(user, "Captain");
            await _signInManager.RefreshSignInAsync(user);
        }

        TempData["Success"] = "Team created!";
        return RedirectToAction("Details", new { id = team.Id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Captain")]
    public async Task<IActionResult> UpdateAvatar(int teamId, string avatarUrl)
    {
        var team = await _db.Teams.FindAsync(teamId);
        if (team == null) return NotFound();

        var userId = _userManager.GetUserId(User)!;
        if (team.CaptainId != userId) return Forbid();

        team.AvatarUrl = avatarUrl;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Team avatar updated!";
        return RedirectToAction("Details", new { id = teamId });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> LeaveTeam(int teamId)
    {
        var userId = _userManager.GetUserId(User)!;
        var team = await _db.Teams.FindAsync(teamId);
        if (team == null) return NotFound();

        if (team.CaptainId == userId)
        {
            TempData["Error"] = "Captains cannot leave the team. You must initiate a team deletion.";
            return RedirectToAction("Details", new { id = teamId });
        }

        var membership = await _db.TeamMembers.FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.PlayerId == userId);
        if (membership == null)
        {
            TempData["Error"] = "You are not a member of this team.";
            return RedirectToAction("Index");
        }

        _db.TeamMembers.Remove(membership);
        
        var existingVote = await _db.TeamDeleteVotes.FirstOrDefaultAsync(v => v.TeamId == teamId && v.UserId == userId);
        if (existingVote != null) {
            _db.TeamDeleteVotes.Remove(existingVote);
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "You have left the team.";
        return RedirectToAction("Index");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Captain")]
    public async Task<IActionResult> InitiateDeleteTeam(int teamId)
    {
        var userId = _userManager.GetUserId(User)!;
        var team = await _db.Teams.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == teamId);
        if (team == null) return NotFound();
        if (team.CaptainId != userId) return Forbid();

        var existingVote = await _db.TeamDeleteVotes.FirstOrDefaultAsync(v => v.TeamId == teamId && v.UserId == userId);
        if (existingVote == null)
        {
            _db.TeamDeleteVotes.Add(new TeamDeleteVote { TeamId = teamId, UserId = userId, Approved = true });
            await _db.SaveChangesAsync();
        }

        if (await CheckDeleteThreshold(teamId))
        {
            TempData["Success"] = "Team has been deleted.";
            return RedirectToAction("Index");
        }

        TempData["Success"] = "Delete request initiated. Waiting for other members to approve.";
        return RedirectToAction("Details", new { id = teamId });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> VoteDeleteTeam(int teamId, bool approve)
    {
        var userId = _userManager.GetUserId(User)!;
        var membership = await _db.TeamMembers.FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.PlayerId == userId);
        if (membership == null) return Forbid();

        var existingVote = await _db.TeamDeleteVotes.FirstOrDefaultAsync(v => v.TeamId == teamId && v.UserId == userId);
        if (existingVote == null)
        {
            _db.TeamDeleteVotes.Add(new TeamDeleteVote { TeamId = teamId, UserId = userId, Approved = approve });
        }
        else
        {
            existingVote.Approved = approve;
        }
        await _db.SaveChangesAsync();

        if (await CheckDeleteThreshold(teamId))
        {
            TempData["Success"] = "Team has been deleted.";
            return RedirectToAction("Index");
        }

        TempData["Success"] = "Your vote has been recorded.";
        return RedirectToAction("Details", new { id = teamId });
    }

    private async Task<bool> CheckDeleteThreshold(int teamId)
    {
        var team = await _db.Teams.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == teamId);
        if (team == null) return false;

        int totalMembers = team.Members.Count;
        int requiredApprovals = totalMembers <= 3 ? (totalMembers == 1 ? 1 : 2) : 3;

        int approvals = await _db.TeamDeleteVotes.CountAsync(v => v.TeamId == teamId && v.Approved);

        if (approvals >= requiredApprovals)
        {
            var votes = await _db.TeamDeleteVotes.Where(v => v.TeamId == teamId).ToListAsync();
            _db.TeamDeleteVotes.RemoveRange(votes);
            _db.Teams.Remove(team);
            await _db.SaveChangesAsync();
            return true;
        }

        return false;
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Captain")]
    public async Task<IActionResult> AddMember(AddMemberViewModel model)
    {
        var team = await _db.Teams.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == model.TeamId);
        if (team == null) return NotFound();

        var userId = _userManager.GetUserId(User)!;
        if (team.CaptainId != userId) return Forbid();

        if (await _teamService.IsTeamLockedForTournamentAsync(model.TeamId))
        {
            TempData["Error"] = "Team roster is locked. Your team has an approved tournament registration.";
            return RedirectToAction("Details", new { id = model.TeamId });
        }

        if (team.Members.Count >= 5)
        {
            TempData["Error"] = "Team is full (max 5 members).";
            return RedirectToAction("Details", new { id = model.TeamId });
        }

        if (string.IsNullOrWhiteSpace(model.PlayerEmail))
        {
            TempData["Error"] = "Please enter a valid email address.";
            return RedirectToAction("Details", new { id = model.TeamId });
        }

        var player = await _userManager.FindByEmailAsync(model.PlayerEmail);
        if (player == null)
        {
            TempData["Error"] = "Player not found with that email.";
            return RedirectToAction("Details", new { id = model.TeamId });
        }

        if (await _db.TeamMembers.AnyAsync(tm => tm.PlayerId == player.Id))
        {
            TempData["Error"] = "That player is already on a team. Players can only be on one team.";
            return RedirectToAction("Details", new { id = model.TeamId });
        }

        _db.TeamMembers.Add(new TeamMember { TeamId = model.TeamId, PlayerId = player.Id });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{player.DisplayName} added to the team!";
        return RedirectToAction("Details", new { id = model.TeamId });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Captain")]
    public async Task<IActionResult> RemoveMember(int teamId, string playerId)
    {
        var team = await _db.Teams.FindAsync(teamId);
        if (team == null) return NotFound();

        var userId = _userManager.GetUserId(User)!;
        if (team.CaptainId != userId) return Forbid();

        if (await _teamService.IsTeamLockedForTournamentAsync(teamId))
        {
            TempData["Error"] = "Team roster is locked. Your team has an approved tournament registration.";
            return RedirectToAction("Details", new { id = teamId });
        }

        if (playerId == team.CaptainId)
        {
            TempData["Error"] = "Cannot remove the captain from the team.";
            return RedirectToAction("Details", new { id = teamId });
        }

        var membership = await _db.TeamMembers
            .FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.PlayerId == playerId);
        if (membership == null)
        {
            TempData["Error"] = "Player is not on this team.";
            return RedirectToAction("Details", new { id = teamId });
        }

        _db.TeamMembers.Remove(membership);
        
        var existingVote = await _db.TeamDeleteVotes.FirstOrDefaultAsync(v => v.TeamId == teamId && v.UserId == playerId);
        if (existingVote != null) {
            _db.TeamDeleteVotes.Remove(existingVote);
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Player removed from the team.";
        return RedirectToAction("Details", new { id = teamId });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Captain")]
    public async Task<IActionResult> RegisterToTournament(int teamId, int tournamentId)
    {
        var team = await _db.Teams.FindAsync(teamId);
        if (team == null) return NotFound();
        var userId = _userManager.GetUserId(User)!;
        if (team.CaptainId != userId) return Forbid();

        var (success, message) = await _tournamentService.RegisterTeamAsync(tournamentId, teamId, userId);
        TempData[success ? "Success" : "Error"] = message;

        return RedirectToAction("Details", "Tournament", new { id = tournamentId });
    }
}
