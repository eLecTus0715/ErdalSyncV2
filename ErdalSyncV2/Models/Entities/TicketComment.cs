using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.Entities
{
    public class TicketComment : BaseEntity
    {
        public int TicketId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public string CommentText { get; set; } = null!;

        public bool IsInternalNote { get; set; } = false;
    }
}