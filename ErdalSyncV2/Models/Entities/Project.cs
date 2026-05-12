using System.ComponentModel.DataAnnotations;
using ErdalSyncV2.Models.Identity;

namespace ErdalSyncV2.Models.Entities
{
    public class Project : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public string? ImagePath { get; set; }

        [Required]
        public string OwnerUserId { get; set; } = null!;

        public AppUser? OwnerUser { get; set; }
    }
}