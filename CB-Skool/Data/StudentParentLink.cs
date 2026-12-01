namespace CB_Skool.Data;

public enum ParentRole
{
    Father = 1,
    Mother = 2,
    Other = 3
}

/// <summary>Links one student to one parent account. A student has one active link; a parent may have many.</summary>
public class StudentParentLink
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public AppUser? Student { get; set; }
    public string ParentId { get; set; } = "";
    public AppUser? Parent { get; set; }
    public ParentRole ParentRole { get; set; }

    /// <summary>Filled only when ParentRole is Other.</summary>
    public string? ParentRoleText { get; set; }

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Set when the parent or staff remove the link, or the student changes the parent number.</summary>
    public DateTime? RemovedUtc { get; set; }
}
