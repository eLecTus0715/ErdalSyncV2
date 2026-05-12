using ErdalSyncV2.Models.Enums;

namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketFilterViewModel
    {
        public string? SearchText { get; set; }
        public int? PriorityId { get; set; }
        public TicketStatus? Status { get; set; }
    }
}