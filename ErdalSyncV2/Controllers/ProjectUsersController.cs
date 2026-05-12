using ErdalSyncV2.Constants;
using ErdalSyncV2.Data;
using ErdalSyncV2.Models.Entities;
using ErdalSyncV2.Models.Identity;
using ErdalSyncV2.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErdalSyncV2.Controllers
{
    [Authorize]
    public class ProjectUsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ProjectUsersController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<AppUser?> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }

        private async Task<bool> IsCurrentUserOwnerAsync(AppUser user)
        {
            if (!user.ProjectId.HasValue)
                return false;

            return await _context.ProjectMemberships.AnyAsync(x =>
                x.ProjectId == user.ProjectId.Value &&
                x.UserId == user.Id &&
                x.ProjectRoleId == RoleIds.Owner &&
                x.IsActive &&
                !x.IsDeleted);
        }

        private async Task LoadRoleDropdownAsync()
        {
            var roles = await _context.ProjectRoles
                .Where(x => x.IsActive && x.Id != RoleIds.Owner)
                .OrderBy(x => x.Id)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();

            ViewBag.ProjectRoles = roles;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var isOwner = await IsCurrentUserOwnerAsync(currentUser);
            if (!isOwner)
                return Forbid();

            await LoadRoleDropdownAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var isOwner = await IsCurrentUserOwnerAsync(currentUser);
            if (!isOwner)
                return Forbid();

            var users = await _context.ProjectMemberships
                .Where(x => x.ProjectId == currentUser.ProjectId.Value && x.IsActive && !x.IsDeleted)
                .Join(_context.Users,
                    membership => membership.UserId,
                    user => user.Id,
                    (membership, user) => new ProjectUserListItemViewModel
                    {
                        UserId = user.Id,
                        FullName = user.FirstName + " " + user.LastName,
                        Email = user.Email!,
                        RoleName = membership.ProjectRole.Name,
                        IsActive = membership.IsActive,
                        CreatedAt = membership.CreatedAt
                    })
                .OrderBy(x => x.RoleName)
                .ThenBy(x => x.FullName)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProjectUserViewModel model)
        {
            var currentUser = await GetCurrentUserAsync();

            if (currentUser == null)
                return Challenge();

            if (!currentUser.ProjectId.HasValue)
                return RedirectToAction("Create", "Projects");

            var isOwner = await IsCurrentUserOwnerAsync(currentUser);
            if (!isOwner)
                return Forbid();

            if (model.ProjectRoleId == RoleIds.Owner)
            {
                ModelState.AddModelError("ProjectRoleId", "Bu ekrandan Proje Sahibi rolü atanamaz.");
            }

            if (!ModelState.IsValid)
            {
                await LoadRoleDropdownAsync();
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
                await LoadRoleDropdownAsync();
                return View(model);
            }

            var newUser = new AppUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.Email,
                Email = model.Email,
                ProjectId = currentUser.ProjectId,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = currentUser.Id
            };

            var result = await _userManager.CreateAsync(newUser, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await LoadRoleDropdownAsync();
                return View(model);
            }

            var membership = new ProjectMembership
            {
                ProjectId = currentUser.ProjectId.Value,
                UserId = newUser.Id,
                ProjectRoleId = model.ProjectRoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = currentUser.Id
            };

            _context.ProjectMemberships.Add(membership);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Create));
        }
    }
}