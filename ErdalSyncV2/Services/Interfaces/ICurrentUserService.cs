using System.Security.Claims;
using ErdalSyncV2.Models.ViewModels;

namespace ErdalSyncV2.Services.Interfaces
{
    public interface ICurrentUserService
    {
        Task<CurrentUserProjectInfoViewModel?> GetCurrentUserInfoAsync(ClaimsPrincipal principal);
    }
}