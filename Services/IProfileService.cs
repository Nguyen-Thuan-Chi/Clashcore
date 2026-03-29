using Clashcore.ViewModels;

namespace Clashcore.Services;

public interface IProfileService
{
    Task<UserProfileViewModel?> GetUserProfileAsync(string username);
    Task<ProPlayerViewModel?> GetProPlayerAsync(int id);
}
