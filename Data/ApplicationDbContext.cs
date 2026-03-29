using Clashcore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<PlayerProfile> PlayerProfiles => Set<PlayerProfile>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<TeamDeleteVote> TeamDeleteVotes => Set<TeamDeleteVote>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<TournamentRegistration> TournamentRegistrations => Set<TournamentRegistration>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchParticipant> MatchParticipants => Set<MatchParticipant>();
    public DbSet<ProTeam> ProTeams => Set<ProTeam>();
    public DbSet<ProMatch> ProMatches => Set<ProMatch>();
    public DbSet<PlayerMatchHistory> PlayerMatchHistories => Set<PlayerMatchHistory>();
    public DbSet<ProPlayer> ProPlayers => Set<ProPlayer>();
    public DbSet<LolMatchCache> LolMatchCaches => Set<LolMatchCache>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // PlayerProfile
        builder.Entity<PlayerProfile>(e =>
        {
            e.HasIndex(p => p.UserId).IsUnique();
            e.HasOne(p => p.User).WithOne(u => u.PlayerProfile)
             .HasForeignKey<PlayerProfile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // Team
        builder.Entity<Team>(e =>
        {
            e.HasIndex(t => t.Name).IsUnique();
            e.HasOne(t => t.Captain).WithMany(u => u.CaptainedTeams)
             .HasForeignKey(t => t.CaptainId).OnDelete(DeleteBehavior.Restrict);
        });

        // TeamMember
        builder.Entity<TeamMember>(e =>
        {
            e.HasIndex(tm => new { tm.TeamId, tm.PlayerId }).IsUnique();
            e.HasOne(tm => tm.Team).WithMany(t => t.Members)
             .HasForeignKey(tm => tm.TeamId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(tm => tm.Player).WithMany(u => u.TeamMemberships)
             .HasForeignKey(tm => tm.PlayerId).OnDelete(DeleteBehavior.Restrict);
        });

        // TeamDeleteVote
        builder.Entity<TeamDeleteVote>(e =>
        {
            e.HasIndex(v => new { v.TeamId, v.UserId }).IsUnique();
            e.HasOne(v => v.Team).WithMany()
             .HasForeignKey(v => v.TeamId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(v => v.User).WithMany()
             .HasForeignKey(v => v.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        // Tournament
        builder.Entity<Tournament>(e =>
        {
            e.HasOne(t => t.CreatedBy).WithMany()
             .HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
        });

        // TournamentRegistration
        builder.Entity<TournamentRegistration>(e =>
        {
            e.HasIndex(r => new { r.TeamId, r.TournamentId }).IsUnique();
            e.HasOne(r => r.Team).WithMany(t => t.Registrations)
             .HasForeignKey(r => r.TeamId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Tournament).WithMany(t => t.Registrations)
             .HasForeignKey(r => r.TournamentId).OnDelete(DeleteBehavior.Cascade);
        });

        // Match
        builder.Entity<Match>(e =>
        {
            e.HasOne(m => m.Tournament).WithMany(t => t.Matches)
             .HasForeignKey(m => m.TournamentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.NextMatch).WithMany(m => m.PreviousMatches)
             .HasForeignKey(m => m.NextMatchId).OnDelete(DeleteBehavior.Restrict);
        });

        // MatchParticipant
        builder.Entity<MatchParticipant>(e =>
        {
            e.HasIndex(mp => new { mp.MatchId, mp.TeamId }).IsUnique();
            e.HasOne(mp => mp.Match).WithMany(m => m.Participants)
             .HasForeignKey(mp => mp.MatchId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(mp => mp.Team).WithMany(t => t.MatchParticipations)
             .HasForeignKey(mp => mp.TeamId).OnDelete(DeleteBehavior.Restrict);
        });

        // ProMatch
        builder.Entity<ProMatch>(e =>
        {
            e.HasOne(m => m.TeamA).WithMany()
             .HasForeignKey(m => m.TeamAId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.TeamB).WithMany()
             .HasForeignKey(m => m.TeamBId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Winner).WithMany()
             .HasForeignKey(m => m.WinnerId).OnDelete(DeleteBehavior.Restrict);
        });

        // PlayerMatchHistory
        builder.Entity<PlayerMatchHistory>(e =>
        {
            e.HasOne(h => h.Player).WithMany()
             .HasForeignKey(h => h.PlayerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(h => h.OpponentPlayer).WithMany()
             .HasForeignKey(h => h.OpponentPlayerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(h => h.Match).WithMany()
             .HasForeignKey(h => h.MatchId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(h => h.TeamAtMatchTime).WithMany()
             .HasForeignKey(h => h.TeamIdAtMatchTime).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(h => h.OpponentTeam).WithMany()
             .HasForeignKey(h => h.OpponentTeamId).OnDelete(DeleteBehavior.Restrict);
        });

        // ProPlayer
        builder.Entity<ProPlayer>(e =>
        {
            e.HasOne(p => p.Team).WithMany()
             .HasForeignKey(p => p.TeamId).OnDelete(DeleteBehavior.Restrict);
        });

        // LolMatchCache
        builder.Entity<LolMatchCache>(e =>
        {
            // Ensure no duplicate match entries per user
            e.HasIndex(m => new { m.UserId, m.MatchId }).IsUnique();
            e.HasOne(m => m.User).WithMany(u => u.LolMatches)
             .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
