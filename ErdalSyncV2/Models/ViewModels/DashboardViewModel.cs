namespace ErdalSyncV2.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string FullName { get; set; } = null!;
        public string? ProjectName { get; set; }
        public string RoleName { get; set; } = null!;

        public int TotalUsers { get; set; }
        public int TotalDestekUsers { get; set; }
        public int TotalYazilimciUsers { get; set; }

        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }

        public int MyAssignedTickets { get; set; }
        public int PendingCloseTickets { get; set; }
        public int TotalLogs { get; set; }
    }
}