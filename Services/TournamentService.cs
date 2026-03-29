using Clashcore.Data;
using Clashcore.Models;
using Microsoft.EntityFrameworkCore;

namespace Clashcore.Services;

public class TournamentService : ITournamentService
{
    private readonly ApplicationDbContext _db;
    public TournamentService(ApplicationDbContext db) => _db = db;

    public async Task<Tournament> CreateAsync(string name, string description, int maxTeams, string createdById)
    {
        var tournament = new Tournament
        {
            Name = name,
            Description = description,
            MaxTeams = maxTeams,
            CreatedById = createdById,
            Status = TournamentStatus.Draft
        };
        _db.Tournaments.Add(tournament);
        await _db.SaveChangesAsync();
        return tournament;
    }

    public async Task<List<Tournament>> GetAllAsync()
        => await _db.Tournaments.Include(t => t.CreatedBy)
            .Include(t => t.Registrations)
            .OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<Tournament?> GetByIdWithDetailsAsync(int id)
        => await _db.Tournaments
            .Include(t => t.CreatedBy)
            .Include(t => t.Registrations).ThenInclude(r => r.Team).ThenInclude(t => t.Captain)
            .Include(t => t.Registrations).ThenInclude(r => r.Team).ThenInclude(t => t.Members)
            .Include(t => t.Matches).ThenInclude(m => m.Participants).ThenInclude(p => p.Team)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<bool> OpenRegistrationAsync(int id)
    {
        var t = await _db.Tournaments.FindAsync(id);
        if (t == null || t.Status != TournamentStatus.Draft) return false;
        t.Status = TournamentStatus.OpenForRegistration;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> RegisterTeamAsync(int tournamentId, int teamId, string captainId)
    {
        var tournament = await _db.Tournaments.FindAsync(tournamentId);
        if (tournament == null)
            return (false, "Tournament not found.");

        if (tournament.Status != TournamentStatus.OpenForRegistration)
            return (false, "Tournament is not open for registration.");

        if (tournament.IsLocked)
            return (false, "Tournament is locked. Registration is closed.");

        // Verify captain owns the team
        var team = await _db.Teams.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == teamId && t.CaptainId == captainId);
        if (team == null)
            return (false, "You can only register a team you captain.");

        // Check if team has exactly 5 members
        if (team.Members.Count != 5)
            return (false, "Your team must have exactly 5 members to register for a tournament.");

        // Check duplicate
        var exists = await _db.TournamentRegistrations
            .AnyAsync(r => r.TournamentId == tournamentId && r.TeamId == teamId);
        if (exists)
            return (false, "Your team is already registered for this tournament.");

        // Check capacity (Approved count)
        var approvedCount = await _db.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.Status == RegistrationStatus.Approved);
        if (approvedCount >= tournament.MaxTeams)
            return (false, "Tournament is full. Maximum approved teams reached.");

        _db.TournamentRegistrations.Add(new TournamentRegistration
        {
            TournamentId = tournamentId,
            TeamId = teamId,
            Status = RegistrationStatus.Pending
        });
        await _db.SaveChangesAsync();
        return (true, "Registration submitted! Waiting for organizer approval.");
    }

    public async Task<(bool Success, string Message)> ApproveRegistrationAsync(int registrationId)
    {
        var reg = await _db.TournamentRegistrations
            .Include(x => x.Tournament)
            .FirstOrDefaultAsync(x => x.Id == registrationId);

        if (reg == null)
            return (false, "Registration not found.");

        if (reg.Tournament.IsLocked)
            return (false, "Tournament is locked. Cannot modify registrations.");

        if (reg.Status != RegistrationStatus.Pending)
            return (false, "Only pending registrations can be approved.");

        // Check capacity before approving
        var approvedCount = await _db.TournamentRegistrations
            .CountAsync(r => r.TournamentId == reg.TournamentId && r.Status == RegistrationStatus.Approved);
        if (approvedCount >= reg.Tournament.MaxTeams)
            return (false, "Cannot approve. Tournament has reached maximum team capacity.");

        reg.Status = RegistrationStatus.Approved;
        await _db.SaveChangesAsync();
        return (true, "Team approved successfully!");
    }

    public async Task<(bool Success, string Message)> RejectRegistrationAsync(int registrationId)
    {
        var reg = await _db.TournamentRegistrations
            .Include(x => x.Tournament)
            .FirstOrDefaultAsync(x => x.Id == registrationId);

        if (reg == null)
            return (false, "Registration not found.");

        if (reg.Tournament.IsLocked)
            return (false, "Tournament is locked. Cannot modify registrations.");

        if (reg.Status != RegistrationStatus.Pending)
            return (false, "Only pending registrations can be rejected.");

        reg.Status = RegistrationStatus.Rejected;
        await _db.SaveChangesAsync();
        return (true, "Team registration rejected.");
    }

    public async Task<RegistrationStats> GetRegistrationStatsAsync(int tournamentId)
    {
        var tournament = await _db.Tournaments.FindAsync(tournamentId);
        var registrations = await _db.TournamentRegistrations
            .Where(r => r.TournamentId == tournamentId)
            .ToListAsync();

        return new RegistrationStats
        {
            ApprovedCount = registrations.Count(r => r.Status == RegistrationStatus.Approved),
            PendingCount = registrations.Count(r => r.Status == RegistrationStatus.Pending),
            RejectedCount = registrations.Count(r => r.Status == RegistrationStatus.Rejected),
            MaxTeams = tournament?.MaxTeams ?? 0,
            IsLocked = tournament?.IsLocked ?? false
        };
    }
}
