using ErdalSyncV2.Models.Enums;

namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketLogItemViewModel
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = null!;
        public LogType LogType { get; set; }
        public string Message { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}