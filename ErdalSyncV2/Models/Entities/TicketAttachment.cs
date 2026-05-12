using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.Entities
{
    public class TicketAttachment : BaseEntity
    {
        public int TicketId { get; set; }

        [Required]
        public string UploadedByUserId { get; set; } = null!;

        [Required]
        public string OriginalFileName { get; set; } = null!;

        [Required]
        public string StoredFileName { get; set; } = null!;

        [Required]
        public string FilePath { get; set; } = null!;

        public string? ContentType { get; set; }

        public long FileSize { get; set; }
    }
}