namespace CB_Skool.Data;

/// <summary>An uploaded file. OwnerType is post, lesson, work or submission; OwnerId is that row's Id. The file itself lives in App_Data/uploads.</summary>
public class Attachment
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string OwnerType { get; set; } = "";
    public int OwnerId { get; set; }
    public string UploaderId { get; set; } = "";
    public string FileName { get; set; } = "";
    public string StoredName { get; set; } = "";
    public string ContentType { get; set; } = "application/octet-stream";
    public long SizeBytes { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public enum PostPermission
{
    Everyone = 1,
    StaffOnly = 2
}
