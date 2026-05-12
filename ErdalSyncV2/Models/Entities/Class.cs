using ErdalSyncV2.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.Entities
{
    public class TicketLog : BaseEntity
    {
        public int ProjectId { get; set; }

        public int? TicketId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public LogType LogType { get; set; }

        [Required]
        public string Message { get; set; } = null!;

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }
    }
}