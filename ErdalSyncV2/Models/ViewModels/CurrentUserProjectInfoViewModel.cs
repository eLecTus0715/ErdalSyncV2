namespace ErdalSyncV2.Models.ViewModels
{
    public class CurrentUserProjectInfoViewModel
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }

        public string? RoleName { get; set; }

        public bool IsAuthenticated { get; set; }
        public bool IsOwner => RoleName == "Proje Sahibi";
        public bool IsDestek => RoleName == "Destek";
        public bool IsYazilimci => RoleName == "Yazılımcı";
    }
}