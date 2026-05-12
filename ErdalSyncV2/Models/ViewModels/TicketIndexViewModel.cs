namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketIndexViewModel
    {
        public TicketFilterViewModel Filter { get; set; } = new();
        public List<TicketListItemViewModel> Tickets { get; set; } = new();
        public string CurrentUserRole { get; set; } = null!;
    }
}