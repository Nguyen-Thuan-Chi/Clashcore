namespace Clashcore.Models;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public string CaptainId { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = "/images/team-avatars/1.svg";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser Captain { get; set; } = null!;
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    public ICollection<TournamentRegistration> Registrations { get; set; } = new List<TournamentRegistration>();
    public ICollection<MatchParticipant> MatchParticipations { get; set; } = new List<MatchParticipant>();
}
