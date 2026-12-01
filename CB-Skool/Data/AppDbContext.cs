using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<StudentParentLink> StudentParentLinks => Set<StudentParentLink>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<AppUser>(e =>
        {
            e.Property(x => x.DisplayName).HasMaxLength(100);
            e.Property(x => x.Language).HasMaxLength(5);
            e.Property(x => x.TimeZone).HasMaxLength(64);
            e.Property(x => x.PhoneNumber).HasMaxLength(20); // needed for the unique index below

            // Email is unique when present. Unclaimed parent accounts have no email yet.
            e.HasIndex(x => x.NormalizedEmail)
                .HasDatabaseName("UX_AppUser_Email")
                .IsUnique()
                .HasFilter("[NormalizedEmail] IS NOT NULL");

            // At most one parent account per phone number.
            e.HasIndex(x => x.PhoneNumber)
                .HasDatabaseName("UX_AppUser_ParentPhone")
                .IsUnique()
                .HasFilter("[AccountType] = 3 AND [PhoneNumber] IS NOT NULL");
        });

        b.Entity<StudentParentLink>(e =>
        {
            e.Property(x => x.ParentRoleText).HasMaxLength(50);
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.NoAction);

            // A student has one active parent link.
            e.HasIndex(x => x.StudentId)
                .HasDatabaseName("UX_StudentParentLink_ActiveStudent")
                .IsUnique()
                .HasFilter("[RemovedUtc] IS NULL");
            e.HasIndex(x => x.ParentId);
        });

        b.Entity<Notification>(e =>
        {
            e.Property(x => x.Type).HasMaxLength(50);
            e.HasIndex(x => new { x.RecipientId, x.ReadUtc });
        });
    }
}
