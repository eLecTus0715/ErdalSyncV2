using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.ViewModels
{
    public class AssignDeveloperViewModel
    {
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Yazılımcı seçimi zorunludur.")]
        [Display(Name = "Yazılımcı")]
        public string AssignedToUserId { get; set; } = null!;
    }
}