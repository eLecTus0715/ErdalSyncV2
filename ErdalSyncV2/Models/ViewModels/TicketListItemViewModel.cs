using ErdalSyncV2.Models.Enums;

namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int PriorityId { get; set; }
        public string PriorityName { get; set; } = null!;
        public TicketStatus Status { get; set; }

        public string CreatedByUserEmail { get; set; } = null!;
        public string? AssignedToUserEmail { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastActionAt { get; set; }
    }
}