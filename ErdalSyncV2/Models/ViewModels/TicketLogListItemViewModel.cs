namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketLogListItemViewModel
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string TicketTitle { get; set; } = null!;
        public string UserName { get; set; } = "-";
        public string LogType { get; set; } = "-";
        public string Message { get; set; } = "-";
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}