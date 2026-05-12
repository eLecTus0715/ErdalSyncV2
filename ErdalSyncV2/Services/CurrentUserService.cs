using ErdalSyncV2.Constants;
using ErdalSyncV2.Data;
using ErdalSyncV2.Models.ViewModels;
using ErdalSyncV2.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ErdalSyncV2.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly ApplicationDbContext _context;

        public CurrentUserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CurrentUserProjectInfoViewModel?> GetCurrentUserInfoAsync(ClaimsPrincipal principal)
        {
            if (principal.Identity == null || !principal.Identity.IsAuthenticated)
                return null;

            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return null;

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
                return null;

            string? projectName = null;
            string? roleName = null;

            if (user.ProjectId.HasValue)
            {
                var project = await _context.Projects
                    .FirstOrDefaultAsync(x => x.Id == user.ProjectId.Value);

                if (project != null)
                    projectName = project.Name;

                var membership = await _context.ProjectMemberships
                    .FirstOrDefaultAsync(x =>
                        x.ProjectId == user.ProjectId.Value &&
                        x.UserId == user.Id &&
                        x.IsActive &&
                        !x.IsDeleted);

                if (membership != null)
                {
                    roleName = membership.ProjectRoleId switch
                    {
                        RoleIds.Owner => "Proje Sahibi",
                        RoleIds.Destek => "Destek",
                        RoleIds.Yazilimci => "Yazılımcı",
                        _ => "Rol Yok"
                    };
                }
            }

            return new CurrentUserProjectInfoViewModel
            {
                UserId = user.Id,
                FullName = user.FirstName + " " + user.LastName,
                Email = user.Email ?? "",
                ProjectId = user.ProjectId,
                ProjectName = projectName,
                RoleName = roleName,
                IsAuthenticated = true
            };
        }
    }
}