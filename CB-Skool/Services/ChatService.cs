using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

public record ConversationItem(string OtherId, string OtherName, string? LastBody, string? LastSenderId, DateTime LastUtc, int Unread);

public record BlockedUser(string UserId, string Name);

/// <summary>
/// One-to-one chat between people who share a group. Rules:
/// a Teacher or Assistant can chat with anyone in their group, and any member can chat with them;
/// two students can chat only if the recipient chose "Everyone" for that group (A5);
/// a blocked person cannot send; parents never chat.
/// Uses short-lived DbContexts so it is safe to call from long-lived interactive components.
/// </summary>
public class ChatService(IDbContextFactory<AppDbContext> factory, LiveEvents live)
{
    public const int MaxLength = 2000;

    private static (string A, string B) Pair(string x, string y) =>
        string.CompareOrdinal(x, y) < 0 ? (x, y) : (y, x);

    public async Task<bool> CanMessageAsync(string me, string other)
    {
        if (me == other) return false;
        await using var db = await factory.CreateDbContextAsync();

        var otherType = await db.Users.Where(u => u.Id == other)
            .Select(u => (AccountType?)u.AccountType).FirstOrDefaultAsync();
        if (otherType is null or AccountType.Parent) return false;

        var blocked = await db.UserBlocks.AnyAsync(b =>
            (b.UserId == other && b.BlockedUserId == me) || (b.UserId == me && b.BlockedUserId == other));
        if (blocked) return false;

        var shared = await (from a in db.GroupMembers
                            join b in db.GroupMembers on a.GroupId equals b.GroupId
                            where a.UserId == me && b.UserId == other
                                  && a.Status == GroupMemberStatus.Active && b.Status == GroupMemberStatus.Active
                            select new { a.GroupId, MyRole = a.Role, TheirRole = b.Role }).ToListAsync();
        if (shared.Count == 0) return false;

        // Staff on either side: allowed.
        if (shared.Any(s => s.MyRole != GroupRole.Student || s.TheirRole != GroupRole.Student)) return true;

        // Student to student: the recipient must allow everyone in one of the shared groups.
        var groupIds = shared.Select(s => s.GroupId).ToList();
        return await db.GroupChatSettings.AnyAsync(c =>
            c.UserId == other && groupIds.Contains(c.GroupId) && c.WhoCanMessage == ChatAudience.Everyone);
    }

    /// <summary>Returns null when sent, or an error key.</summary>
    public async Task<string?> SendAsync(string me, string other, string? body)
    {
        body = body?.Trim() ?? "";
        if (body.Length == 0) return "err.chat_empty";
        if (body.Length > MaxLength) return "err.chat_long";
        if (!await CanMessageAsync(me, other)) return "err.chat_not_allowed";

        await using var db = await factory.CreateDbContextAsync();
        var (a, b) = Pair(me, other);
        var conversation = await db.Conversations.FirstOrDefaultAsync(c => c.UserAId == a && c.UserBId == b);
        if (conversation is null)
        {
            conversation = new Conversation { UserAId = a, UserBId = b };
            db.Conversations.Add(conversation);
        }

        var now = DateTime.UtcNow;
        conversation.LastMessageUtc = now;
        conversation.LastMessageBody = body.Length > 200 ? body[..200] : body;
        conversation.LastSenderId = me;
        conversation.Messages.Add(new ChatMessage { SenderId = me, Body = body, CreatedUtc = now });
        await db.SaveChangesAsync();

        live.Notify(other);
        live.Notify(me);
        return null;
    }

    /// <summary>The newest 200 messages, oldest first. Opening a conversation marks the other person's messages as read.</summary>
    public async Task<List<ChatMessage>> MessagesAsync(string me, string other)
    {
        await using var db = await factory.CreateDbContextAsync();
        var (a, b) = Pair(me, other);
        var conversationId = await db.Conversations.Where(c => c.UserAId == a && c.UserBId == b)
            .Select(c => (int?)c.Id).FirstOrDefaultAsync();
        if (conversationId is null) return [];

        var now = DateTime.UtcNow;
        var marked = await db.ChatMessages
            .Where(m => m.ConversationId == conversationId && m.SenderId != me && m.ReadUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.ReadUtc, now));
        if (marked > 0) live.Notify(me); // the badge changes

        var messages = await db.ChatMessages
            .Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.CreatedUtc).Take(200)
            .ToListAsync();
        messages.Reverse();
        return messages;
    }

    public async Task<List<ConversationItem>> ListAsync(string me)
    {
        await using var db = await factory.CreateDbContextAsync();
        var conversations = await db.Conversations
            .Where(c => c.UserAId == me || c.UserBId == me)
            .OrderByDescending(c => c.LastMessageUtc).Take(100)
            .ToListAsync();
        if (conversations.Count == 0) return [];

        var otherIds = conversations.Select(c => c.UserAId == me ? c.UserBId : c.UserAId).ToList();
        var names = await db.Users.Where(u => otherIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.DisplayName);

        var ids = conversations.Select(c => c.Id).ToList();
        var unread = await db.ChatMessages
            .Where(m => ids.Contains(m.ConversationId) && m.SenderId != me && m.ReadUtc == null)
            .GroupBy(m => m.ConversationId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        return conversations.Select(c =>
        {
            var otherId = c.UserAId == me ? c.UserBId : c.UserAId;
            return new ConversationItem(otherId, names.GetValueOrDefault(otherId, "?"), c.LastMessageBody,
                c.LastSenderId, c.LastMessageUtc, unread.GetValueOrDefault(c.Id));
        }).ToList();
    }

    public async Task<int> UnreadCountAsync(string me)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ChatMessages.CountAsync(m =>
            m.SenderId != me && m.ReadUtc == null
            && (m.Conversation!.UserAId == me || m.Conversation.UserBId == me));
    }

    public async Task BlockAsync(string me, string other)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (await db.UserBlocks.AnyAsync(b => b.UserId == me && b.BlockedUserId == other)) return;
        db.UserBlocks.Add(new UserBlock { UserId = me, BlockedUserId = other });
        await db.SaveChangesAsync();
    }

    public async Task UnblockAsync(string me, string other)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.UserBlocks.Where(b => b.UserId == me && b.BlockedUserId == other).ExecuteDeleteAsync();
    }

    public async Task<bool> IsBlockedByMeAsync(string me, string other)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.UserBlocks.AnyAsync(b => b.UserId == me && b.BlockedUserId == other);
    }

    public async Task<List<BlockedUser>> BlockedAsync(string me)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await (from b in db.UserBlocks
                      join u in db.Users on b.BlockedUserId equals u.Id
                      where b.UserId == me
                      orderby u.DisplayName
                      select new BlockedUser(u.Id, u.DisplayName)).ToListAsync();
    }
}
