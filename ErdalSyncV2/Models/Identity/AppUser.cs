using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using ErdalSyncV2.Models.Entities;

namespace ErdalSyncV2.Models.Identity
{
    public class AppUser : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public string? CreatedByUserId { get; set; }
    }
}