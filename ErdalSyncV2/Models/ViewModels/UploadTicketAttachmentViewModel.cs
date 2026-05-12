using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.ViewModels
{
    public class UploadTicketAttachmentViewModel
    {
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Dosya seçimi zorunludur.")]
        public IFormFile File { get; set; } = null!;
    }
}