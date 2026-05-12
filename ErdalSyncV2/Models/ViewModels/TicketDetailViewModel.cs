using ErdalSyncV2.Models.Enums;

namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketDetailViewModel
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }

        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int PriorityId { get; set; }
        public string PriorityName { get; set; } = null!;

        public TicketStatus Status { get; set; }

        public string CreatedByUserId { get; set; } = null!;
        public string CreatedByUserEmail { get; set; } = null!;

        public string? AssignedToUserId { get; set; }
        public string? AssignedToUserEmail { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastActionAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public string CurrentUserRole { get; set; } = null!;

        public List<TicketCommentItemViewModel> Comments { get; set; } = new();
        public List<AssignDeveloperOptionViewModel> DeveloperOptions { get; set; } = new();
        public List<TicketAttachmentItemViewModel> Attachments { get; set; } = new();
        public List<TicketLogItemViewModel> Logs { get; set; } = new();
    }
}