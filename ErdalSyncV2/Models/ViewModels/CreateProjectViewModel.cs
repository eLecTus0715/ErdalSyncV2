using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ErdalSyncV2.Models.ViewModels
{
    public class CreateProjectViewModel
    {
        [Required(ErrorMessage = "Proje adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Proje Adı")]
        public string Name { get; set; } = null!;

        [Display(Name = "Proje Resmi")]
        public IFormFile? ImageFile { get; set; }
    }
}