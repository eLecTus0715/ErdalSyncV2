using ErdalSyncV2.Constants;
using ErdalSyncV2.Data;
using ErdalSyncV2.Models.Identity;
using ErdalSyncV2.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErdalSyncV2.Controllers
{
    [Authorize]
    public class TicketLogsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TicketLogsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var membership = await _context.ProjectMemberships
                .FirstOrDefaultAsync(x =>
                    x.UserId == currentUser.Id &&
                    x.ProjectId == currentUser.ProjectId.Value &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (membership == null)
                return RedirectToAction("AccessDenied", "Home");

            if (membership.ProjectRoleId != RoleIds.Owner)
                return RedirectToAction("AccessDenied", "Home");

            var logs = await _context.TicketLogs
                .Where(x => x.ProjectId == currentUser.ProjectId.Value && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new TicketLogListItemViewModel
                {
                    Id = x.Id,
                    TicketId = x.TicketId ?? 0,
                    TicketTitle = _context.Tickets
                        .Where(t => t.Id == x.TicketId)
                        .Select(t => t.Title)
                        .FirstOrDefault() ?? "-",
                    UserName = _context.Users
                        .Where(u => u.Id == x.UserId)
                        .Select(u => u.FirstName + " " + u.LastName)
                        .FirstOrDefault() ?? "-",
                    LogType = x.LogType.ToString(),
                    Message = x.Message,
                    OldValue = x.OldValue,
                    NewValue = x.NewValue,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            return View(logs);
        }
    }
}