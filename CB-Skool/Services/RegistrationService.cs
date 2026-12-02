using System.Net.Mail;
using CB_Skool.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public record RegisterRequest(
    AccountType Type,
    string? Name,
    string? Email,
    string? Phone,
    string? Password,
    string? ConfirmPassword,
    string? ParentName,
    string? ParentPhone,
    ParentRole ParentRole,
    string? ParentRoleText,
    string Language);

public record ClaimRequest(string? Phone, string? Name, string? Email, string? Password, string? ConfirmPassword, string Language);

/// <summary>Errors are Loc keys (start with "err.") or raw Identity messages.</summary>
public record ServiceResult(AppUser? User, List<string> Errors)
{
    public bool Succeeded => Errors.Count == 0 && User is not null;
}

public class RegistrationService(UserManager<AppUser> users, AppDbContext db)
{
    public async Task<ServiceResult> RegisterAsync(RegisterRequest r)
    {
        var errors = new List<string>();
        var name = r.Name?.Trim() ?? "";
        var email = r.Email?.Trim() ?? "";
        var phone = PhoneNumbers.Normalize(r.Phone);
        string? parentPhone = null;
        var parentName = r.ParentName?.Trim() ?? "";

        if (r.Type == AccountType.Parent) return new(null, ["err.generic"]); // parents use ClaimParentAsync

        if (name.Length == 0) errors.Add("err.name");
        if (!IsValidEmail(email)) errors.Add("err.email");
        if (phone is null) errors.Add("err.phone");
        ValidatePassword(r.Password, r.ConfirmPassword, errors);

        if (r.Type == AccountType.Student)
        {
            if (parentName.Length == 0) errors.Add("err.parent_name");
            parentPhone = PhoneNumbers.Normalize(r.ParentPhone);
            if (parentPhone is null) errors.Add("err.parent_phone");
            else if (parentPhone == phone) errors.Add("err.parent_same");
            if (r.ParentRole == ParentRole.Other && string.IsNullOrWhiteSpace(r.ParentRoleText))
                errors.Add("err.parent_roletext");
        }

        if (errors.Count == 0 && await EmailTakenAsync(email)) errors.Add("err.email_taken");
        if (errors.Count > 0) return new(null, errors);

        await using var tx = await db.Database.BeginTransactionAsync();

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            PhoneNumber = phone,
            DisplayName = name,
            AccountType = r.Type,
            Language = r.Language,
            IsClaimed = true
        };
        var created = await users.CreateAsync(user, r.Password!);
        if (!created.Succeeded) return new(null, created.Errors.Select(e => e.Description).ToList());

        if (r.Type == AccountType.Student)
        {
            var parent = await FindOrCreateParentAsync(parentPhone!, parentName, r.Language);
            if (!parent.Succeeded) return new(null, parent.Errors);

            await LinkAsync(user, parent.User!, r.ParentRole, r.ParentRoleText);
        }

        await tx.CommitAsync();
        return new(user, []);
    }

    /// <summary>
    /// Parent first visit. Claims the account waiting for this phone number (set password and email),
    /// or creates one when no student has used the number yet.
    /// </summary>
    public async Task<ServiceResult> ClaimParentAsync(ClaimRequest r)
    {
        var errors = new List<string>();
        var phone = PhoneNumbers.Normalize(r.Phone);
        var email = r.Email?.Trim() ?? "";

        if (phone is null) errors.Add("err.phone");
        if (!IsValidEmail(email)) errors.Add("err.email");
        ValidatePassword(r.Password, r.ConfirmPassword, errors);
        if (errors.Count > 0) return new(null, errors);

        var parent = await FindParentAsync(phone!);

        if (parent is not null && parent.IsClaimed) return new(null, ["err.claimed"]);
        if (await EmailTakenAsync(email, exceptUserId: parent?.Id)) return new(null, ["err.email_taken"]);

        if (parent is null)
        {
            var name = r.Name?.Trim() ?? "";
            if (name.Length == 0) return new(null, ["err.name"]);

            parent = new AppUser
            {
                UserName = ParentUserName(phone!),
                Email = email,
                PhoneNumber = phone,
                DisplayName = name,
                AccountType = AccountType.Parent,
                Language = r.Language,
                IsClaimed = true
            };
            var created = await users.CreateAsync(parent, r.Password!);
            return created.Succeeded ? new(parent, []) : new(null, created.Errors.Select(e => e.Description).ToList());
        }

        // Unclaimed account created from a student's form.
        var setEmail = await users.SetEmailAsync(parent, email);
        if (!setEmail.Succeeded) return new(null, setEmail.Errors.Select(e => e.Description).ToList());

        var addPassword = await users.AddPasswordAsync(parent, r.Password!);
        if (!addPassword.Succeeded) return new(null, addPassword.Errors.Select(e => e.Description).ToList());

        parent.IsClaimed = true;
        parent.Language = r.Language;
        var updated = await users.UpdateAsync(parent);
        return updated.Succeeded ? new(parent, []) : new(null, updated.Errors.Select(e => e.Description).ToList());
    }

    /// <summary>
    /// Student changes the parent details (A3). Same phone: update the role only. New phone: the old link is
    /// removed and the new number goes through the same find-or-create step as registration.
    /// </summary>
    public async Task<List<string>> ChangeParentAsync(AppUser student, string? parentName, string? parentPhone, ParentRole role, string? roleText)
    {
        var errors = new List<string>();
        var name = parentName?.Trim() ?? "";
        var phone = PhoneNumbers.Normalize(parentPhone);

        if (name.Length == 0) errors.Add("err.parent_name");
        if (phone is null) errors.Add("err.parent_phone");
        else if (phone == student.PhoneNumber) errors.Add("err.parent_same");
        if (role == ParentRole.Other && string.IsNullOrWhiteSpace(roleText)) errors.Add("err.parent_roletext");
        if (errors.Count > 0) return errors;

        var current = await db.StudentParentLinks.Include(l => l.Parent)
            .FirstOrDefaultAsync(l => l.StudentId == student.Id && l.RemovedUtc == null);

        if (current?.Parent?.PhoneNumber == phone)
        {
            current.ParentRole = role;
            current.ParentRoleText = role == ParentRole.Other ? roleText?.Trim() : null;
            if (!current.Parent.IsClaimed) current.Parent.DisplayName = name;
            await db.SaveChangesAsync();
            return [];
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        if (current is not null)
        {
            current.RemovedUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(); // before the new link: only one active link per student
        }
        var parent = await FindOrCreateParentAsync(phone!, name, student.Language);
        if (!parent.Succeeded) return parent.Errors;
        await LinkAsync(student, parent.User!, role, roleText);
        await tx.CommitAsync();
        return [];
    }

    /// <summary>Deletes a Teacher or Student account and its memberships. A group owner must delete or hand over the groups first.</summary>
    public async Task<List<string>> DeleteAccountAsync(AppUser user)
    {
        if (await db.Groups.AnyAsync(g => g.OwnerId == user.Id)) return ["err.delete_owner"];

        await using var tx = await db.Database.BeginTransactionAsync();
        db.GroupMembers.RemoveRange(db.GroupMembers.Where(m => m.UserId == user.Id));
        db.StudentParentLinks.RemoveRange(db.StudentParentLinks.Where(l => l.StudentId == user.Id));
        db.Notifications.RemoveRange(db.Notifications.Where(n => n.RecipientId == user.Id || n.StudentId == user.Id));
        db.NotificationSettings.RemoveRange(db.NotificationSettings.Where(x => x.UserId == user.Id));
        db.GroupChatSettings.RemoveRange(db.GroupChatSettings.Where(x => x.UserId == user.Id));
        db.UserBlocks.RemoveRange(db.UserBlocks.Where(x => x.UserId == user.Id || x.BlockedUserId == user.Id));
        db.Conversations.RemoveRange(db.Conversations.Where(c => c.UserAId == user.Id || c.UserBId == user.Id)); // messages cascade
        await db.SaveChangesAsync();

        var result = await users.DeleteAsync(user);
        if (!result.Succeeded) return result.Errors.Select(e => e.Description).ToList();
        await tx.CommitAsync();
        return [];
    }

    private async Task<ServiceResult> FindOrCreateParentAsync(string phone, string name, string language)
    {
        var parent = await FindParentAsync(phone);
        if (parent is not null) return new(parent, []);

        parent = new AppUser
        {
            UserName = ParentUserName(phone),
            PhoneNumber = phone,
            DisplayName = name,
            AccountType = AccountType.Parent,
            Language = language,
            IsClaimed = false
        };
        var created = await users.CreateAsync(parent); // no password until the parent's first visit
        return created.Succeeded ? new(parent, []) : new(null, created.Errors.Select(e => e.Description).ToList());
    }

    private async Task LinkAsync(AppUser student, AppUser parent, ParentRole role, string? roleText)
    {
        db.StudentParentLinks.Add(new StudentParentLink
        {
            StudentId = student.Id,
            ParentId = parent.Id,
            ParentRole = role,
            ParentRoleText = role == ParentRole.Other ? roleText?.Trim() : null
        });
        db.Notifications.Add(new Notification
        {
            RecipientId = parent.Id,
            Type = NotificationTypes.ChildLinked,
            StudentId = student.Id,
            DataJson = System.Text.Json.JsonSerializer.Serialize(new { studentName = student.DisplayName }),
            Url = "/parent"
        });
        await db.SaveChangesAsync();
    }

    private Task<AppUser?> FindParentAsync(string phone) =>
        db.Users.FirstOrDefaultAsync(u => u.AccountType == AccountType.Parent && u.PhoneNumber == phone);

    public async Task<bool> EmailTakenAsync(string email, string? exceptUserId = null)
    {
        var normalized = users.NormalizeEmail(email);
        return await db.Users.AnyAsync(u => u.NormalizedEmail == normalized && u.Id != exceptUserId);
    }

    private static string ParentUserName(string phone) => "p" + phone; // for example p+201012345678

    public static bool IsValidEmail(string email) =>
        email.Length is > 0 and <= 254 && MailAddress.TryCreate(email, out var a) && a.Address == email;

    private static void ValidatePassword(string? password, string? confirm, List<string> errors)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8) errors.Add("err.pass_short");
        else if (password != confirm) errors.Add("err.pass_mismatch");
    }
}
