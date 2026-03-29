using Clashcore.Models;

namespace Clashcore.Services;

public interface ITournamentService
{
    Task<Tournament> CreateAsync(string name, string description, int maxTeams, string createdById);
    Task<List<Tournament>> GetAllAsync();
    Task<Tournament?> GetByIdWithDetailsAsync(int id);
    Task<bool> OpenRegistrationAsync(int id);
    Task<(bool Success, string Message)> RegisterTeamAsync(int tournamentId, int teamId, string captainId);
    Task<(bool Success, string Message)> ApproveRegistrationAsync(int registrationId);
    Task<(bool Success, string Message)> RejectRegistrationAsync(int registrationId);
    Task<RegistrationStats> GetRegistrationStatsAsync(int tournamentId);
}

public class RegistrationStats
{
    public int ApprovedCount { get; set; }
    public int PendingCount { get; set; }
    public int RejectedCount { get; set; }
    public int MaxTeams { get; set; }
    public bool IsFull => ApprovedCount >= MaxTeams;
    public bool IsLocked { get; set; }
}
