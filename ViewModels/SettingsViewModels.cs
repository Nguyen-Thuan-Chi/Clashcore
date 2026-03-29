using System.ComponentModel.DataAnnotations;

namespace Clashcore.ViewModels;

public class ProfileSettingsViewModel
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string DisplayName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }
    public IFormFile? Avatar { get; set; }
}

public class SecuritySettingsViewModel
{
    [Required, DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password), Compare("NewPassword")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class LinkRiotIdViewModel
{
    [StringLength(50)]
    [Display(Name = "Game Name")]
    public string? RiotGameName { get; set; }

    [StringLength(10)]
    [Display(Name = "Tag Line")]
    public string? RiotTagLine { get; set; }

    [Display(Name = "Region")]
    public string RiotRegion { get; set; } = "VN2";

    // Display helper
    public string? CurrentRiotId { get; set; }
}
