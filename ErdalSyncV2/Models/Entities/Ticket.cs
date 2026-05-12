using ErdalSyncV2.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.Entities
{
    public class Ticket : BaseEntity
    {
        public int ProjectId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        public int PriorityId { get; set; }
        public TicketPriorityEntity Priority { get; set; } = null!;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required]
        public string CreatedByUserId { get; set; } = null!;

        public string? AssignedToUserId { get; set; }

        public DateTime LastActionAt { get; set; } = DateTime.UtcNow;

        public DateTime? ClosedAt { get; set; }

        public string? ClosedByUserId { get; set; }
    }
}