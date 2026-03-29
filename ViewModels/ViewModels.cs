using System.ComponentModel.DataAnnotations;

namespace Clashcore.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string DisplayName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password), Compare("Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CreateTournamentViewModel
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(2, 64)]
    public int MaxTeams { get; set; } = 16;
}

public class CreateTeamViewModel
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(5, MinimumLength = 2)]
    public string Tag { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = "/images/team-avatars/1.svg";
}

public class AddMemberViewModel
{
    public int TeamId { get; set; }

    [Required, EmailAddress]
    public string PlayerEmail { get; set; } = string.Empty;
}

public class EnterResultViewModel
{
    public int MatchId { get; set; }
    public int WinnerTeamId { get; set; }
    public int WinnerScore { get; set; }
    public int LoserScore { get; set; }
    public string? Team1Name { get; set; }
    public string? Team2Name { get; set; }
    public int Team1Id { get; set; }
    public int Team2Id { get; set; }
}
