using ErdalSyncV2.Constants;
using ErdalSyncV2.Data;
using ErdalSyncV2.Models;
using ErdalSyncV2.Models.Enums;
using ErdalSyncV2.Models.Identity;
using ErdalSyncV2.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ErdalSyncV2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(ILogger<HomeController> logger, UserManager<AppUser> userManager, ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null && !user.ProjectId.HasValue)
                {
                    return RedirectToAction("Create", "Projects");
                }

                if (user != null && user.ProjectId.HasValue)
                {
                    var project = await _context.Projects
                        .FirstOrDefaultAsync(x => x.Id == user.ProjectId.Value);

                    var membership = await _context.ProjectMemberships
                        .Include(x => x.ProjectRole)
                        .FirstOrDefaultAsync(x =>
                            x.ProjectId == user.ProjectId.Value &&
                            x.UserId == user.Id &&
                            x.IsActive &&
                            !x.IsDeleted);

                    var totalUsers = await _context.ProjectMemberships
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value && x.IsActive && !x.IsDeleted);

                    var totalDestek = await _context.ProjectMemberships
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value &&
                                         x.IsActive &&
                                         !x.IsDeleted &&
                                         x.ProjectRoleId == RoleIds.Destek);

                    var totalYazilimci = await _context.ProjectMemberships
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value &&
                                         x.IsActive &&
                                         !x.IsDeleted &&
                                         x.ProjectRoleId == RoleIds.Yazilimci);

                    var totalTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value);

                    var openTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value && x.Status == TicketStatus.Open);

                    var inProgressTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value && x.Status == TicketStatus.InProgress);

                    var resolvedTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value && x.Status == TicketStatus.Resolved);

                    var closedTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value && x.Status == TicketStatus.Closed);

                    var myAssignedTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value &&
                                         x.AssignedToUserId == user.Id &&
                                         x.Status != TicketStatus.Closed);

                    var pendingCloseTickets = await _context.Tickets
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value && x.Status == TicketStatus.Resolved);

                    var totalLogs = await _context.TicketLogs
                        .CountAsync(x => x.ProjectId == user.ProjectId.Value);

                    var model = new DashboardViewModel
                    {
                        FullName = user.FirstName + " " + user.LastName,
                        ProjectName = project?.Name ?? "Proje Yok",
                        RoleName = membership?.ProjectRole?.Name ?? "Rol Yok",
                        TotalUsers = totalUsers,
                        TotalDestekUsers = totalDestek,
                        TotalYazilimciUsers = totalYazilimci,
                        TotalTickets = totalTickets,
                        OpenTickets = openTickets,
                        InProgressTickets = inProgressTickets,
                        ResolvedTickets = resolvedTickets,
                        ClosedTickets = closedTickets,
                        MyAssignedTickets = myAssignedTickets,
                        PendingCloseTickets = pendingCloseTickets,
                        TotalLogs = totalLogs
                    };

                    return View(model);
                }
            }

            return View(null);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}