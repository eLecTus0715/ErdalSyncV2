using ErdalSyncV2.Models.Entities;
using ErdalSyncV2.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ErdalSyncV2.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMembership> ProjectMemberships { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<TicketAttachment> TicketAttachments { get; set; }
        public DbSet<TicketLog> TicketLogs { get; set; }
        public DbSet<TicketPriorityEntity> TicketPriorities { get; set; }
        public DbSet<ProjectRoleEntity> ProjectRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<TicketPriorityEntity>().HasData(
            new TicketPriorityEntity { Id = 1, Name = "Düşük", IsActive = true },
            new TicketPriorityEntity { Id = 2, Name = "Orta", IsActive = true },
            new TicketPriorityEntity { Id = 3, Name = "Yüksek", IsActive = true },
            new TicketPriorityEntity { Id = 4, Name = "Kritik", IsActive = true }
             );

            builder.Entity<ProjectRoleEntity>().HasData(
            new ProjectRoleEntity { Id = 1, Name = "Proje Sahibi", IsActive = true },
            new ProjectRoleEntity { Id = 2, Name = "Destek", IsActive = true },
            new ProjectRoleEntity { Id = 3, Name = "Yazılımcı", IsActive = true }
            );

            builder.Entity<AppUser>()
                .HasOne(x => x.Project)
                .WithMany()
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Project>()
                .HasOne(x => x.OwnerUser)
                .WithMany()
                .HasForeignKey(x => x.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Project>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<ProjectMembership>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Ticket>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<TicketComment>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<TicketAttachment>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<TicketLog>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<AppUser>().HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<ProjectMembership>()
                .HasIndex(x => new { x.ProjectId, x.UserId })
                .IsUnique();

            builder.Entity<Project>()
                .HasIndex(x => x.OwnerUserId)
                .IsUnique();
        }
    }
}