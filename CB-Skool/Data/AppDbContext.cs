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
    public DbSet<PostCategory> PostCategories => Set<PostCategory>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<PostLike> PostLikes => Set<PostLike>();
    public DbSet<PostComment> PostComments => Set<PostComment>();
    public DbSet<PostReport> PostReports => Set<PostReport>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseModule> CourseModules => Set<CourseModule>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonCompletion> LessonCompletions => Set<LessonCompletion>();
    public DbSet<LessonComment> LessonComments => Set<LessonComment>();
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
    public DbSet<WorkSubmission> WorkSubmissions => Set<WorkSubmission>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<AttemptAnswer> AttemptAnswers => Set<AttemptAnswer>();
    public DbSet<WeeklyReport> WeeklyReports => Set<WeeklyReport>();
    public DbSet<CoursePurchase> CoursePurchases => Set<CoursePurchase>();
    public DbSet<PayoutRequest> PayoutRequests => Set<PayoutRequest>();
    public DbSet<ProviderSetting> ProviderSettings => Set<ProviderSetting>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<WebhookFailure> WebhookFailures => Set<WebhookFailure>();
    public DbSet<CourseReportSetting> CourseReportSettings => Set<CourseReportSetting>();
    public DbSet<EventAttendance> EventAttendances => Set<EventAttendance>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<EventRsvp> EventRsvps => Set<EventRsvp>();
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

        b.Entity<Group>().Property(x => x.Rules).HasMaxLength(2000);
        b.Entity<Group>().Property(x => x.CoverUrl).HasMaxLength(500);
        b.Entity<Group>().Property(x => x.VideoUrl).HasMaxLength(500);

        b.Entity<PostCategory>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(40);
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Post>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200);
            e.Property(x => x.Body).HasMaxLength(5000);
            e.Property(x => x.LinkUrl).HasMaxLength(500);
            e.HasIndex(x => new { x.GroupId, x.CreatedUtc });
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.NoAction);
        });

        b.Entity<PostLike>(e =>
        {
            e.Property(x => x.UserId).HasMaxLength(450);
            e.HasIndex(x => new { x.PostId, x.UserId }).IsUnique();
            e.HasOne(x => x.Post).WithMany(p => p.Likes).HasForeignKey(x => x.PostId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<PostComment>(e =>
        {
            e.Property(x => x.Body).HasMaxLength(2000);
            e.HasOne(x => x.Post).WithMany(p => p.Comments).HasForeignKey(x => x.PostId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.NoAction);
        });

        b.Entity<PostReport>(e =>
        {
            e.Property(x => x.ReporterId).HasMaxLength(450);
            e.Property(x => x.Reason).HasMaxLength(300);
            e.HasOne(x => x.Post).WithMany().HasForeignKey(x => x.PostId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Course>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.CoverUrl).HasMaxLength(500);
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<CourseModule>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Lesson>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.Property(x => x.VideoUrl).HasMaxLength(500);
            e.Property(x => x.Body).HasMaxLength(10000);
            e.Property(x => x.FilesText).HasMaxLength(2000);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Module).WithMany().HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.NoAction);
        });

        b.Entity<LessonCompletion>(e =>
        {
            e.Property(x => x.UserId).HasMaxLength(450);
            e.HasIndex(x => new { x.LessonId, x.UserId }).IsUnique();
            e.HasOne(x => x.Lesson).WithMany().HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<LessonComment>(e =>
        {
            e.Property(x => x.Body).HasMaxLength(2000);
            e.HasOne(x => x.Lesson).WithMany().HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.NoAction);
        });

        b.Entity<WorkItem>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.Property(x => x.Instructions).HasMaxLength(5000);
            e.Property(x => x.FilesText).HasMaxLength(2000);
            e.Property(x => x.ExternalUrl).HasMaxLength(500);
            e.Property(x => x.MaxScore).HasPrecision(8, 2);
            e.Property(x => x.PassMark).HasPrecision(8, 2);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<WorkSubmission>(e =>
        {
            e.Property(x => x.StudentId).HasMaxLength(450);
            e.Property(x => x.Text).HasMaxLength(5000);
            e.Property(x => x.LinkUrl).HasMaxLength(500);
            e.Property(x => x.Feedback).HasMaxLength(2000);
            e.Property(x => x.Score).HasPrecision(8, 2);
            e.HasIndex(x => new { x.WorkItemId, x.StudentId }).IsUnique();
            e.HasOne(x => x.WorkItem).WithMany().HasForeignKey(x => x.WorkItemId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<QuizQuestion>(e =>
        {
            e.Property(x => x.Text).HasMaxLength(1000);
            e.Property(x => x.OptionsJson).HasMaxLength(2000);
            e.Property(x => x.CorrectAnswer).HasMaxLength(100);
            e.Property(x => x.Points).HasPrecision(8, 2);
            e.HasOne(x => x.WorkItem).WithMany().HasForeignKey(x => x.WorkItemId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<QuizAttempt>(e =>
        {
            e.Property(x => x.StudentId).HasMaxLength(450);
            e.Property(x => x.Score).HasPrecision(8, 2);
            e.HasIndex(x => new { x.WorkItemId, x.StudentId });
            e.HasOne(x => x.WorkItem).WithMany().HasForeignKey(x => x.WorkItemId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<AttemptAnswer>(e =>
        {
            e.Property(x => x.Answer).HasMaxLength(5000);
            e.Property(x => x.Points).HasPrecision(8, 2);
            e.HasIndex(x => new { x.AttemptId, x.QuestionId }).IsUnique();
            e.HasOne(x => x.Attempt).WithMany().HasForeignKey(x => x.AttemptId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<WeeklyReport>(e =>
        {
            e.Property(x => x.StudentId).HasMaxLength(450);
            e.Property(x => x.Summary).HasMaxLength(5000);
            e.Property(x => x.TeacherNote).HasMaxLength(2000);
            e.HasIndex(x => new { x.CourseId, x.StudentId, x.WeekStart }).IsUnique();
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<PayoutRequest>(e =>
        {
            e.Property(x => x.Currency).HasMaxLength(3);
            e.Property(x => x.AccountDetails).HasMaxLength(500);
            e.Property(x => x.Reference).HasMaxLength(100);
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.NoAction);
        });

        b.Entity<ProviderSetting>(e =>
        {
            e.Property(x => x.MethodId).HasMaxLength(20);
            e.Property(x => x.MerchantIdProtected).HasMaxLength(1000);
            e.Property(x => x.ApiKeyProtected).HasMaxLength(1000);
            e.Property(x => x.SecretKeyProtected).HasMaxLength(1000);
            e.HasIndex(x => x.MethodId).IsUnique();
        });

        b.Entity<Attachment>(e =>
        {
            e.Property(x => x.OwnerType).HasMaxLength(20);
            e.Property(x => x.UploaderId).HasMaxLength(450);
            e.Property(x => x.FileName).HasMaxLength(255);
            e.Property(x => x.StoredName).HasMaxLength(80);
            e.Property(x => x.ContentType).HasMaxLength(100);
            e.HasIndex(x => new { x.OwnerType, x.OwnerId });
        });

        b.Entity<WebhookFailure>(e =>
        {
            e.Property(x => x.MethodId).HasMaxLength(20);
            e.Property(x => x.Reason).HasMaxLength(300);
            e.Property(x => x.PayloadExcerpt).HasMaxLength(500);
            e.HasIndex(x => x.CreatedUtc);
        });

        b.Entity<CourseReportSetting>(e =>
        {
            e.HasIndex(x => x.CourseId).IsUnique();
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<EventAttendance>(e =>
        {
            e.Property(x => x.UserId).HasMaxLength(450);
            e.HasIndex(x => new { x.EventId, x.UserId, x.OccurrenceUtc }).IsUnique();
            e.HasOne(x => x.Event).WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<CoursePurchase>(e =>
        {
            e.Property(x => x.StudentId).HasMaxLength(450);
            e.HasIndex(x => new { x.CourseId, x.StudentId }).IsUnique();
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<CalendarEvent>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.MeetingUrl).HasMaxLength(500);
            e.Property(x => x.CreatedById).HasMaxLength(450);
            e.HasIndex(x => new { x.GroupId, x.StartUtc });
            e.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<EventRsvp>(e =>
        {
            e.Property(x => x.UserId).HasMaxLength(450);
            e.HasIndex(x => new { x.EventId, x.UserId }).IsUnique();
            e.HasOne(x => x.Event).WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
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
