namespace CB_Skool.Data;

public enum GroupRole
{
    Teacher = 1,
    Assistant = 2,
    Student = 3
}

public enum GroupMemberStatus
{
    Active = 1,
    Pending = 2,
    Banned = 3,
    Removed = 4
}

public enum GroupPriceType
{
    Free = 1,
    Subscription = 2,
    OneTime = 3
}

public enum BillingPeriod
{
    Monthly = 1,
    Annual = 2
}

/// <summary>A teacher's community. More settings (cover, privacy, pricing) arrive with the group screens.</summary>
public class Group
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string OwnerId { get; set; } = "";
    public AppUser? Owner { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>When true, new members of a free group wait for the Teacher or Assistant to accept them.</summary>
    public bool RequiresApproval { get; set; }
    public GroupPriceType PriceType { get; set; } = GroupPriceType.Free;
    public long PriceMinor { get; set; }
    public BillingPeriod BillingPeriod { get; set; } = BillingPeriod.Monthly;
    public string Currency { get; set; } = "EGP";

    /// <summary>Shown on the About page (G8). Cover and video are links until file storage exists.</summary>
    public string? Rules { get; set; }
    public string? CoverUrl { get; set; }
    public string? VideoUrl { get; set; }

    /// <summary>Set by a platform admin (X3). A suspended group is closed to its members and cannot take new members.</summary>
    public DateTime? SuspendedUtc { get; set; }

    /// <summary>Who may start a new post in the community (set in group settings). Comments stay open to every member.</summary>
    public PostPermission PostPermission { get; set; } = PostPermission.Everyone;

    public List<GroupMember> Members { get; set; } = [];
    public List<JoinQuestion> JoinQuestions { get; set; } = [];
}

/// <summary>A question the student answers before joining (at most 3 per group).</summary>
public class JoinQuestion
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public string Text { get; set; } = "";
    public int SortOrder { get; set; }
}

/// <summary>The group role lives here, not on AppUser.</summary>
public class GroupMember
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public Group? Group { get; set; }
    public string UserId { get; set; } = "";
    public AppUser? User { get; set; }
    public GroupRole Role { get; set; }
    public GroupMemberStatus Status { get; set; } = GroupMemberStatus.Active;
    public DateTime JoinedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>JSON object of question text to answer, filled at joining.</summary>
    public string? AnswersJson { get; set; }
}
