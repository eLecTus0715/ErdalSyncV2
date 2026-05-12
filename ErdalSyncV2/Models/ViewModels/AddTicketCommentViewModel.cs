using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.ViewModels
{
    public class AddTicketCommentViewModel
    {
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Not alanı zorunludur.")]
        [Display(Name = "Not")]
        public string CommentText { get; set; } = null!;
    }
}