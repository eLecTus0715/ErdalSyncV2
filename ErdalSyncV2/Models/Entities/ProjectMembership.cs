using ErdalSyncV2.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.Entities
{
    public class ProjectMembership : BaseEntity
    {
        public int ProjectId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public int ProjectRoleId { get; set; }
        public ProjectRoleEntity ProjectRole { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public string? CreatedByUserId { get; set; }
    }
}