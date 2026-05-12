namespace ErdalSyncV2.Models.Entities
{
    public class TicketPriorityEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}