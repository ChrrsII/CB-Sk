using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<StudentParentLink> StudentParentLinks => Set<StudentParentLink>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<JoinQuestion> JoinQuestions => Set<JoinQuestion>();
    public DbSet<NotificationSetting> NotificationSettings => Set<NotificationSetting>();
    public DbSet<GroupChatSetting> GroupChatSettings => Set<GroupChatSetting>();
    public DbSet<UserBlock> UserBlocks => Set<UserBlock>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<AppUser>(e =>
        {
            e.Property(x => x.DisplayName).HasMaxLength(100);
            e.Property(x => x.Language).HasMaxLength(5);
            e.Property(x => x.TimeZone).HasMaxLength(64);
            e.Property(x => x.PhoneNumber).HasMaxLength(20); // needed for the unique index below
            e.Property(x => x.Bio).HasMaxLength(500);
            e.Property(x => x.City).HasMaxLength(100);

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

        b.Entity<Group>(e =>
        {
            e.Property(x => x.Slug).HasMaxLength(60);
            e.Property(x => x.Name).HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.Currency).HasMaxLength(3);
            e.HasIndex(x => x.Slug).IsUnique();
            e.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.NoAction);
        });

        b.Entity<JoinQuestion>(e =>
        {
            e.Property(x => x.Text).HasMaxLength(200);
            e.HasOne(x => x.Group).WithMany(g => g.JoinQuestions).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<GroupMember>(e =>
        {
            e.HasOne(x => x.Group).WithMany(g => g.Members).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
            e.HasIndex(x => new { x.GroupId, x.UserId }).IsUnique();
            e.HasIndex(x => new { x.UserId, x.Status });
        });

        b.Entity<Notification>(e =>
        {
            e.Property(x => x.Type).HasMaxLength(50);
            e.HasIndex(x => new { x.RecipientId, x.ReadUtc });
            e.HasIndex(x => new { x.RecipientId, x.GroupId });
        });

        b.Entity<NotificationSetting>(e =>
        {
            e.Property(x => x.Type).HasMaxLength(50);
            e.HasIndex(x => new { x.UserId, x.Type, x.StudentId }).IsUnique();
        });

        b.Entity<GroupChatSetting>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.GroupId }).IsUnique();
        });

        b.Entity<UserBlock>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.BlockedUserId }).IsUnique();
        });

        b.Entity<Conversation>(e =>
        {
            e.Property(x => x.LastMessageBody).HasMaxLength(200);
            e.HasIndex(x => new { x.UserAId, x.UserBId }).IsUnique();
            e.HasIndex(x => x.UserBId);
        });

        b.Entity<ChatMessage>(e =>
        {
            e.Property(x => x.Body).HasMaxLength(2000);
            e.HasOne(x => x.Conversation).WithMany(c => c.Messages).HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.ConversationId, x.CreatedUtc });
        });

        b.Entity<Payment>(e =>
        {
            e.Property(x => x.Provider).HasMaxLength(30);
            e.Property(x => x.Method).HasMaxLength(20);
            e.Property(x => x.ProviderRef).HasMaxLength(100);
            e.Property(x => x.Currency).HasMaxLength(3);
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.NoAction);
            e.HasIndex(x => new { x.StudentId, x.CreatedUtc });
        });

        b.Entity<Subscription>(e =>
        {
            e.Property(x => x.Currency).HasMaxLength(3);
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.NoAction);
            e.HasIndex(x => new { x.StudentId, x.Status });
        });
    }
}
