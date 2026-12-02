namespace CB_Skool.Data;

/// <summary>Who may start a chat with me inside a group, when both of us are students. Staff are always reachable.</summary>
public enum ChatAudience
{
    StaffOnly = 1,
    Everyone = 2
}

/// <summary>One row per user and group where the user is a student. No row means StaffOnly.</summary>
public class GroupChatSetting
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string UserId { get; set; } = "";
    public ChatAudience WhoCanMessage { get; set; } = ChatAudience.StaffOnly;
}

public class UserBlock
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";         // the person who blocks
    public string BlockedUserId { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>A one-to-one chat. UserAId is always the smaller id (ordinal), so each pair has one row.</summary>
public class Conversation
{
    public int Id { get; set; }
    public string UserAId { get; set; } = "";
    public string UserBId { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime LastMessageUtc { get; set; } = DateTime.UtcNow;
    public string? LastMessageBody { get; set; }
    public string? LastSenderId { get; set; }
    public List<ChatMessage> Messages { get; set; } = [];
}

public class ChatMessage
{
    public long Id { get; set; }
    public int ConversationId { get; set; }
    public Conversation? Conversation { get; set; }
    public string SenderId { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Set when the other person opens the conversation.</summary>
    public DateTime? ReadUtc { get; set; }
}
