using Microsoft.AspNetCore.Identity;

namespace CB_Skool.Data;

public enum AccountType
{
    Teacher = 1,
    Student = 2,
    Parent = 3
}

/// <summary>
/// One account per person. The group role (Teacher, Assistant, Student) is stored per group later;
/// AccountType is only what the person chose at registration.
/// Phone is kept in IdentityUser.PhoneNumber in +20 format.
/// </summary>
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public AccountType AccountType { get; set; }
    public string Language { get; set; } = "ar";
    public string TimeZone { get; set; } = "Africa/Cairo";
    public string? Bio { get; set; }

    /// <summary>File name of the profile picture in App_Data/avatars. Empty means the initial letter is shown.</summary>
    public string? AvatarFile { get; set; }
    public string? City { get; set; }

    /// <summary>When true, the city shows on the group Map (G7).</summary>
    public bool ShareCity { get; set; }

    /// <summary>Play a sound when a chat message arrives while the chat page is open.</summary>
    public bool ChatSoundAlert { get; set; } = true;

    /// <summary>
    /// False for a parent account created automatically from a student's form, until the parent
    /// sets a password and an email on the first visit.
    /// </summary>
    public bool IsClaimed { get; set; } = true;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>ClassBridge staff. Set in SQL only (see the README); opens the /admin area.</summary>
    public bool IsPlatformAdmin { get; set; }

    /// <summary>Set by a platform admin (X2). A disabled account cannot sign in.</summary>
    public bool IsDisabled { get; set; }
}
