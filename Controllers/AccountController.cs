using Clashcore.Data;
using Clashcore.Models;
using Clashcore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AccountController(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, ApplicationDbContext db, IWebHostEnvironment env)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _env = env;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
        if (result.Succeeded)
            return LocalRedirect(model.ReturnUrl ?? "/");

        ModelState.AddModelError("", "Invalid email or password");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.DisplayName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Player");
            _db.PlayerProfiles.Add(new PlayerProfile { UserId = user.Id, MMR = 1000 });
            await _db.SaveChangesAsync();

            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // ── Settings ──

    [Authorize, HttpGet]
    public async Task<IActionResult> Settings(string? tab)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        ViewBag.ActiveTab = tab ?? "profile";

        ViewBag.ProfileModel = new ProfileSettingsViewModel
        {
            DisplayName = user.DisplayName,
            Email = user.Email!,
            AvatarUrl = user.AvatarUrl
        };

        ViewBag.SecurityModel = new SecuritySettingsViewModel();

        var region = user.RiotRegion ?? "VN2";

        ViewBag.RiotModel = new LinkRiotIdViewModel
        {
            RiotGameName = user.RiotGameName,
            RiotTagLine = user.RiotTagLine,
            RiotRegion = region,
            CurrentRiotId = string.IsNullOrEmpty(user.RiotGameName) ? null : $"{user.RiotGameName}#{user.RiotTagLine} ({region})"
        };

        return View();
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfileSettingsViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        if (!ModelState.IsValid)
        {
            ViewBag.ActiveTab = "profile";
            ViewBag.ProfileModel = model;
            ViewBag.SecurityModel = new SecuritySettingsViewModel();
            return View("Settings");
        }

        // Check duplicate email
        if (model.Email != user.Email)
        {
            var existing = await _userManager.FindByEmailAsync(model.Email);
            if (existing != null && existing.Id != user.Id)
            {
                TempData["Error"] = "This email is already in use.";
                return RedirectToAction("Settings", new { tab = "profile" });
            }
            user.Email = model.Email;
            user.UserName = model.Email;
        }

        user.DisplayName = model.DisplayName;

        // Handle avatar upload
        if (model.Avatar != null && model.Avatar.Length > 0)
        {
            var ext = Path.GetExtension(model.Avatar.FileName).ToLower();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                TempData["Error"] = "Only JPG and PNG files are allowed.";
                return RedirectToAction("Settings", new { tab = "profile" });
            }
            if (model.Avatar.Length > 2 * 1024 * 1024)
            {
                TempData["Error"] = "File size must be under 2MB.";
                return RedirectToAction("Settings", new { tab = "profile" });
            }

            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "avatars");
            Directory.CreateDirectory(uploadsDir);

            // Delete old avatar if exists
            if (!string.IsNullOrEmpty(user.AvatarUrl))
            {
                var oldPath = Path.Combine(_env.WebRootPath, user.AvatarUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
            }

            var fileName = $"{user.Id}_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await model.Avatar.CopyToAsync(stream);

            user.AvatarUrl = $"/uploads/avatars/{fileName}";
        }

        await _userManager.UpdateAsync(user);
        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction("Settings", new { tab = "profile" });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(SecuritySettingsViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        if (!ModelState.IsValid)
        {
            ViewBag.ActiveTab = "security";
            ViewBag.ProfileModel = new ProfileSettingsViewModel
            {
                DisplayName = user.DisplayName,
                Email = user.Email!,
                AvatarUrl = user.AvatarUrl
            };
            ViewBag.SecurityModel = model;
            return View("Settings");
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded)
        {
            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Password changed successfully.";
            return RedirectToAction("Settings", new { tab = "security" });
        }

        TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
        return RedirectToAction("Settings", new { tab = "security" });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LinkRiotId(LinkRiotIdViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        if (string.IsNullOrWhiteSpace(model.RiotGameName))
        {
            user.RiotGameName = null;
            user.RiotTagLine = null;
            user.RiotRegion = null;
            user.LolStatsLastUpdated = null;
            await _userManager.UpdateAsync(user);
            TempData["Success"] = "Riot account unlinked.";
            return RedirectToAction("Settings", new { tab = "riot" });
        }

        // Validate format: "GameName#TAG" or two separate fields
        var gameName = model.RiotGameName.Trim();
        var tagLine = model.RiotTagLine?.Trim() ?? "";

        // Support pasting full "GameName#TAG" into GameName field
        if (gameName.Contains('#') && string.IsNullOrEmpty(tagLine))
        {
            var parts = gameName.Split('#', 2);
            gameName = parts[0].Trim();
            tagLine = parts[1].Trim();
        }

        if (string.IsNullOrEmpty(gameName) || string.IsNullOrEmpty(tagLine))
        {
            TempData["Error"] = "Please enter a valid Riot ID (GameName#TAG).";
            return RedirectToAction("Settings", new { tab = "riot" });
        }

        user.RiotGameName = gameName;
        user.RiotTagLine = tagLine;
        user.RiotRegion = string.IsNullOrEmpty(model.RiotRegion) ? "VN2" : model.RiotRegion;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = $"Riot account linked: {gameName}#{tagLine} ({user.RiotRegion}). Go to your profile and click Update Stats.";
        return RedirectToAction("Settings", new { tab = "riot" });
    }

    public IActionResult AccessDenied() => View();
}
