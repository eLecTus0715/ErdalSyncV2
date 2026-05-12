namespace ErdalSyncV2.Models.ViewModels
{
    public class TicketCommentItemViewModel
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = null!;
        public string CommentText { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}