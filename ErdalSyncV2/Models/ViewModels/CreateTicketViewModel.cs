using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.ViewModels
{
    public class CreateTicketViewModel
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Öncelik seçimi zorunludur.")]
        [Display(Name = "Öncelik")]
        public int PriorityId { get; set; }
    }
}