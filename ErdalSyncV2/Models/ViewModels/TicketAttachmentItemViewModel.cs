namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketAttachmentItemViewModel
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string UploadedByUserEmail { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}