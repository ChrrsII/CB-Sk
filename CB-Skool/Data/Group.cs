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
    public List<GroupMember> Members { get; set; } = [];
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
}
