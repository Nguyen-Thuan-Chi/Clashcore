using Clashcore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Clashcore.Models;
using Microsoft.AspNetCore.Mvc;

namespace Clashcore.Controllers;

public class ProfileController : Controller
{
    private readonly IProfileService _profileService;
    private readonly IRiotApiService _riotApiService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(IProfileService profileService,
        IRiotApiService riotApiService,
        UserManager<ApplicationUser> userManager)
    {
        _profileService = profileService;
        _riotApiService = riotApiService;
        _userManager = userManager;
    }

    [Route("Profile/{username}")]
    public async Task<IActionResult> Index(string username)
    {
        var model = await _profileService.GetUserProfileAsync(username);

        if (model == null)
            return View("NotFound");

        return View(model);
    }

    /// <summary>
    /// Fetches fresh LoL data from Riot API and caches it in DB.
    /// Only the profile owner (or an admin) can trigger this.
    /// </summary>
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    [Route("Profile/{username}/UpdateStats")]
    public async Task<IActionResult> UpdateStats(string username)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null) return RedirectToAction("Login", "Account");

        // Security: only allow own profile update
        var isOwner = string.Equals(currentUser.DisplayName, username, StringComparison.OrdinalIgnoreCase)
                   || string.Equals(currentUser.UserName, username, StringComparison.OrdinalIgnoreCase);

        if (!isOwner && !User.IsInRole("Admin"))
        {
            TempData["Error"] = "You can only update your own stats.";
            return RedirectToAction("Index", new { username });
        }

        if (string.IsNullOrWhiteSpace(currentUser.RiotGameName))
        {
            TempData["Error"] = "No Riot account linked. Go to Settings to link your Riot ID.";
            return RedirectToAction("Index", new { username });
        }

        var result = await _riotApiService.FetchAndCacheMatchesAsync(
            currentUser.Id,
            currentUser.RiotGameName,
            currentUser.RiotTagLine ?? "VN1",
            currentUser.RiotRegion ?? "VN2",
            count: 20);

        if (result.Success)
        {
            // Update timestamp
            currentUser.LolStatsLastUpdated = DateTime.UtcNow;
            await _userManager.UpdateAsync(currentUser);

            TempData["Success"] = result.MatchesFetched > 0
                ? $"Stats updated! {result.MatchesFetched} new matches fetched."
                : "Stats are already up to date.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to fetch stats.";
        }

        return RedirectToAction("Index", new { username });
    }
}
