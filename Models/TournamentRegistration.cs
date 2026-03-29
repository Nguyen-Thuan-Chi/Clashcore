namespace Clashcore.Models;

public class TournamentRegistration
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public int TournamentId { get; set; }
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Pending;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public Team Team { get; set; } = null!;
    public Tournament Tournament { get; set; } = null!;
}
