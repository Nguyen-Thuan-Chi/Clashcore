namespace Clashcore.Models;

public class PlayerProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int MMR { get; set; } = 1000;

    public ApplicationUser User { get; set; } = null!;
}
