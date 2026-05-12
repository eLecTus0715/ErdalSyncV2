using ErdalSyncV2.Constants;
using ErdalSyncV2.Data;
using ErdalSyncV2.Models.Entities;
using ErdalSyncV2.Models.Enums;
using ErdalSyncV2.Models.Identity;
using ErdalSyncV2.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErdalSyncV2.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TicketsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<AppUser?> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }

        private async Task<ProjectMembership?> GetCurrentMembershipAsync(AppUser user)
        {
            if (!user.ProjectId.HasValue)
                return null;

            return await _context.ProjectMemberships
                .Include(x => x.ProjectRole)
                .FirstOrDefaultAsync(x =>
                    x.ProjectId == user.ProjectId.Value &&
                    x.UserId == user.Id &&
                    x.IsActive &&
                    !x.IsDeleted);
        }

        private async Task<bool> CanViewTicketAsync(AppUser user, Ticket ticket)
        {
            if (!user.ProjectId.HasValue || user.ProjectId.Value != ticket.ProjectId)
                return false;

            var membership = await GetCurrentMembershipAsync(user);
            return membership != null;
        }

        private async Task<bool> CanCreateOrManageBySupportOrOwnerAsync(AppUser user)
        {
            var membership = await GetCurrentMembershipAsync(user);
            if (membership == null)
                return false;

            return membership.ProjectRoleId == RoleIds.Owner || membership.ProjectRoleId == RoleIds.Destek;
        }

        private async Task<bool> CanResolveAsync(AppUser user, Ticket ticket)
        {
            var membership = await GetCurrentMembershipAsync(user);
            if (membership == null)
                return false;

            if (membership.ProjectRoleId == RoleIds.Owner)
                return true;

            if (membership.ProjectRoleId == RoleIds.Yazilimci && ticket.AssignedToUserId == user.Id)
                return true;

            return false;
        }

        private async Task<string?> GetCurrentRoleNameAsync(AppUser user)
        {
            var membership = await GetCurrentMembershipAsync(user);
            return membership?.ProjectRole?.Name;
        }

        private async Task AddTicketLogAsync(int projectId, int? ticketId, string userId, LogType logType, string message, string? oldValue = null, string? newValue = null)
        {
            var log = new TicketLog
            {
                ProjectId = projectId,
                TicketId = ticketId,
                UserId = userId,
                LogType = logType,
                Message = message,
                OldValue = oldValue,
                NewValue = newValue,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Index(TicketFilterViewModel filter)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var membership = await GetCurrentMembershipAsync(currentUser);
            if (membership == null)
                return Forbid();

            var query = _context.Tickets
                .Include(x => x.Priority)
                .Where(x => x.ProjectId == currentUser.ProjectId.Value)
                .AsQueryable();

            if (membership.ProjectRoleId == RoleIds.Owner)
            {
                // Proje sahibi tümünü görür
            }
            else if (membership.ProjectRoleId == RoleIds.Destek)
            {
                query = query.Where(x => x.Status != TicketStatus.Closed);
            }
            else if (membership.ProjectRoleId == RoleIds.Yazilimci)
            {
                query = query.Where(x =>
                    x.AssignedToUserId == currentUser.Id &&
                    x.Status != TicketStatus.Closed);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                var search = filter.SearchText.Trim().ToLower();
                query = query.Where(x =>
                    x.Title.ToLower().Contains(search) ||
                    x.Description.ToLower().Contains(search));
            }

            if (filter.PriorityId.HasValue)
            {
                query = query.Where(x => x.PriorityId == filter.PriorityId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(x => x.Status == filter.Status.Value);
            }

            var tickets = await query
                .OrderByDescending(x => x.LastActionAt)
                .Select(x => new TicketListItemViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    PriorityId = x.PriorityId,
                    PriorityName = x.Priority.Name,
                    Status = x.Status,
                    CreatedByUserEmail = _context.Users
                        .Where(u => u.Id == x.CreatedByUserId)
                        .Select(u => u.Email!)
                        .FirstOrDefault() ?? "-",
                    AssignedToUserEmail = _context.Users
                        .Where(u => u.Id == x.AssignedToUserId)
                        .Select(u => u.Email!)
                        .FirstOrDefault(),
                    CreatedAt = x.CreatedAt,
                    LastActionAt = x.LastActionAt
                })
                .ToListAsync();

            var model = new TicketIndexViewModel
            {
                Filter = filter,
                Tickets = tickets,
                CurrentUserRole = membership.ProjectRole?.Name ?? "Rol Yok"
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var membership = await GetCurrentMembershipAsync(currentUser);
            if (membership == null)
                return Forbid();

            if (membership.ProjectRoleId == RoleIds.Yazilimci)
                return Forbid();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketViewModel model)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var membership = await GetCurrentMembershipAsync(currentUser);
            if (membership == null)
                return Forbid();

            if (membership.ProjectRoleId == RoleIds.Yazilimci)
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            var ticket = new Ticket
            {
                ProjectId = currentUser.ProjectId.Value,
                Title = model.Title,
                Description = model.Description,
                PriorityId = model.PriorityId,
                Status = TicketStatus.Open,
                CreatedByUserId = currentUser.Id,
                LastActionAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                currentUser.ProjectId.Value,
                ticket.Id,
                currentUser.Id,
                LogType.Create,
                $"Talep oluşturuldu: {ticket.Title}"
            );

            TempData["SuccessMessage"] = "Talep başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets
                .Include(x => x.Priority)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (ticket == null)
                return NotFound();

            var canView = await CanViewTicketAsync(currentUser, ticket);
            if (!canView)
                return Forbid();

            var currentMembership = await GetCurrentMembershipAsync(currentUser);
            if (currentMembership == null)
                return Forbid();

            if (ticket.Status == TicketStatus.Closed && currentMembership.ProjectRoleId != RoleIds.Owner)
                return Forbid();

            if (currentMembership.ProjectRoleId == RoleIds.Yazilimci && ticket.AssignedToUserId != currentUser.Id)
                return Forbid();

            var createdByEmail = await _context.Users
                .Where(x => x.Id == ticket.CreatedByUserId)
                .Select(x => x.Email)
                .FirstOrDefaultAsync();

            var assignedToEmail = string.IsNullOrEmpty(ticket.AssignedToUserId)
                ? null
                : await _context.Users
                    .Where(x => x.Id == ticket.AssignedToUserId)
                    .Select(x => x.Email)
                    .FirstOrDefaultAsync();

            var comments = await _context.TicketComments
                .Where(x => x.TicketId == ticket.Id && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new TicketCommentItemViewModel
                {
                    Id = x.Id,
                    UserEmail = _context.Users
                        .Where(u => u.Id == x.UserId)
                        .Select(u => u.Email!)
                        .FirstOrDefault() ?? "-",
                    CommentText = x.CommentText,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            var attachments = await _context.TicketAttachments
                .Where(x => x.TicketId == ticket.Id && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new TicketAttachmentItemViewModel
                {
                    Id = x.Id,
                    OriginalFileName = x.OriginalFileName,
                    FilePath = x.FilePath,
                    UploadedByUserEmail = _context.Users
                        .Where(u => u.Id == x.UploadedByUserId)
                        .Select(u => u.Email!)
                        .FirstOrDefault() ?? "-",
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            var logs = await _context.TicketLogs
                .Where(x => x.TicketId == ticket.Id && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new TicketLogItemViewModel
                {
                    Id = x.Id,
                    UserEmail = _context.Users
                        .Where(u => u.Id == x.UserId)
                        .Select(u => u.Email!)
                        .FirstOrDefault() ?? "-",
                    LogType = x.LogType,
                    Message = x.Message,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            var developerOptions = new List<AssignDeveloperOptionViewModel>();

            var currentRole = await GetCurrentRoleNameAsync(currentUser);
            if (currentRole == "Proje Sahibi" || currentRole == "Destek")
            {
                developerOptions = await _context.ProjectMemberships
                    .Where(x => x.ProjectId == ticket.ProjectId && x.IsActive && !x.IsDeleted && x.ProjectRoleId == RoleIds.Yazilimci)
                    .Join(_context.Users,
                        membership => membership.UserId,
                        user => user.Id,
                        (membership, user) => new AssignDeveloperOptionViewModel
                        {
                            UserId = user.Id,
                            FullName = user.FirstName + " " + user.LastName,
                            Email = user.Email!
                        })
                    .OrderBy(x => x.FullName)
                    .ToListAsync();
            }

            var model = new TicketDetailViewModel
            {
                Id = ticket.Id,
                ProjectId = ticket.ProjectId,
                Title = ticket.Title,
                Description = ticket.Description,
                PriorityId = ticket.PriorityId,
                PriorityName = ticket.Priority.Name,
                Status = ticket.Status,
                CreatedByUserId = ticket.CreatedByUserId,
                CreatedByUserEmail = createdByEmail ?? "-",
                AssignedToUserId = ticket.AssignedToUserId,
                AssignedToUserEmail = assignedToEmail,
                CreatedAt = ticket.CreatedAt,
                LastActionAt = ticket.LastActionAt,
                ClosedAt = ticket.ClosedAt,
                CurrentUserRole = currentRole ?? "Rol Yok",
                Comments = comments,
                DeveloperOptions = developerOptions,
                Attachments = attachments,
                Logs = logs
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(AddTicketCommentViewModel model)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == model.TicketId);
            if (ticket == null)
                return NotFound();

            var canView = await CanViewTicketAsync(currentUser, ticket);
            if (!canView)
                return Forbid();

            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Details), new { id = model.TicketId });

            var comment = new TicketComment
            {
                TicketId = model.TicketId,
                UserId = currentUser.Id,
                CommentText = model.CommentText,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketComments.Add(comment);

            ticket.LastActionAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                ticket.ProjectId,
                ticket.Id,
                currentUser.Id,
                LogType.Comment,
                "Talebe not eklendi."
            );

            TempData["SuccessMessage"] = "Not eklendi.";
            return RedirectToAction(nameof(Details), new { id = model.TicketId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignDeveloper(AssignDeveloperViewModel model)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == model.TicketId);
            if (ticket == null)
                return NotFound();

            var canManage = await CanCreateOrManageBySupportOrOwnerAsync(currentUser);
            if (!canManage)
                return Forbid();

            var developerMembership = await _context.ProjectMemberships
                .FirstOrDefaultAsync(x =>
                    x.ProjectId == ticket.ProjectId &&
                    x.UserId == model.AssignedToUserId &&
                    x.ProjectRoleId == RoleIds.Yazilimci &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (developerMembership == null)
            {
                TempData["ErrorMessage"] = "Seçilen kullanıcı geçerli bir yazılımcı değil.";
                return RedirectToAction(nameof(Details), new { id = model.TicketId });
            }

            var assignedUserEmail = await _context.Users
                .Where(x => x.Id == model.AssignedToUserId)
                .Select(x => x.Email)
                .FirstOrDefaultAsync();

            ticket.AssignedToUserId = model.AssignedToUserId;
            ticket.LastActionAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (ticket.Status == TicketStatus.Open)
                ticket.Status = TicketStatus.InProgress;

            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                ticket.ProjectId,
                ticket.Id,
                currentUser.Id,
                LogType.Assign,
                $"Talep yazılımcıya atandı: {assignedUserEmail}"
            );

            TempData["SuccessMessage"] = "Yazılımcı atandı.";
            return RedirectToAction(nameof(Details), new { id = model.TicketId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkResolved(int id)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == id);
            if (ticket == null)
                return NotFound();

            var canResolve = await CanResolveAsync(currentUser, ticket);
            if (!canResolve)
                return Forbid();

            ticket.Status = TicketStatus.Resolved;
            ticket.LastActionAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                ticket.ProjectId,
                ticket.Id,
                currentUser.Id,
                LogType.StatusChange,
                "Talep çözüldü durumuna alındı.",
                oldValue: "İşlemde/Açık",
                newValue: "Çözüldü"
            );

            TempData["SuccessMessage"] = "Talep çözüldü olarak işaretlendi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(int id)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == id);
            if (ticket == null)
                return NotFound();

            var canManage = await CanCreateOrManageBySupportOrOwnerAsync(currentUser);
            if (!canManage)
                return Forbid();

            ticket.Status = TicketStatus.Closed;
            ticket.ClosedAt = DateTime.UtcNow;
            ticket.ClosedByUserId = currentUser.Id;
            ticket.LastActionAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                ticket.ProjectId,
                ticket.Id,
                currentUser.Id,
                LogType.Close,
                "Talep kapatıldı.",
                oldValue: "Çözüldü",
                newValue: "Kapatıldı"
            );

            TempData["SuccessMessage"] = "Talep kapatıldı.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reopen(int id)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == id);
            if (ticket == null)
                return NotFound();

            var membership = await GetCurrentMembershipAsync(currentUser);
            if (membership == null || membership.ProjectRoleId != RoleIds.Owner)
                return Forbid();

            ticket.Status = TicketStatus.Open;
            ticket.ClosedAt = null;
            ticket.ClosedByUserId = null;
            ticket.LastActionAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                ticket.ProjectId,
                ticket.Id,
                currentUser.Id,
                LogType.Reopen,
                "Talep yeniden açıldı.",
                oldValue: "Kapatıldı",
                newValue: "Açık"
            );

            TempData["SuccessMessage"] = "Talep yeniden açıldı.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAttachment(UploadTicketAttachmentViewModel model, [FromServices] IWebHostEnvironment environment)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == model.TicketId);
            if (ticket == null)
                return NotFound();

            var canView = await CanViewTicketAsync(currentUser, ticket);
            if (!canView)
                return Forbid();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Geçerli bir dosya seçmelisiniz.";
                return RedirectToAction(nameof(Details), new { id = model.TicketId });
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(model.File.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                TempData["ErrorMessage"] = "Sadece jpg, jpeg, png veya webp yükleyebilirsiniz.";
                return RedirectToAction(nameof(Details), new { id = model.TicketId });
            }

            if (model.File.Length > 5 * 1024 * 1024)
            {
                TempData["ErrorMessage"] = "Dosya boyutu en fazla 5 MB olabilir.";
                return RedirectToAction(nameof(Details), new { id = model.TicketId });
            }

            var uploadsFolder = Path.Combine(environment.WebRootPath, "uploads", "ticket-attachments");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            var attachment = new TicketAttachment
            {
                TicketId = ticket.Id,
                UploadedByUserId = currentUser.Id,
                OriginalFileName = model.File.FileName,
                StoredFileName = uniqueFileName,
                FilePath = "/uploads/ticket-attachments/" + uniqueFileName,
                ContentType = model.File.ContentType,
                FileSize = model.File.Length,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketAttachments.Add(attachment);

            ticket.LastActionAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await AddTicketLogAsync(
                ticket.ProjectId,
                ticket.Id,
                currentUser.Id,
                LogType.Attachment,
                $"Dosya eklendi: {model.File.FileName}"
            );

            TempData["SuccessMessage"] = "Dosya başarıyla yüklendi.";
            return RedirectToAction(nameof(Details), new { id = model.TicketId });
        }
    }
}