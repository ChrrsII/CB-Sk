using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Rules for who may manage whom inside a group, and the actions themselves.</summary>
public class GroupService(AppDbContext db)
{
    public static bool IsStaff(GroupRole? role) => role is GroupRole.Teacher or GroupRole.Assistant;

    /// <summary>The Teacher can act on anyone else. An Assistant can act on Students only. Nobody acts on themselves.</summary>
    public static bool CanManage(GroupRole actor, string actorId, GroupRole target, string targetId) =>
        actorId != targetId && target != GroupRole.Teacher &&
        (actor == GroupRole.Teacher || (actor == GroupRole.Assistant && target == GroupRole.Student));

    public async Task<bool> SetAssistantAsync(int groupId, string actorId, string targetId, bool makeAssistant)
    {
        var actor = await db.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == actorId);
        if (actor?.Role != GroupRole.Teacher) return false;
        var target = await db.GroupMembers.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == targetId);
        if (target is null || target.Role == GroupRole.Teacher || target.Status != GroupMemberStatus.Active) return false;
        target.Role = makeAssistant ? GroupRole.Assistant : GroupRole.Student;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveAsync(int groupId, string actorId, string targetId)
    {
        var (actor, target) = await LoadPairAsync(groupId, actorId, targetId);
        if (actor is null || target is null || !CanManage(actor.Role, actorId, target.Role, targetId)) return false;
        target.Status = GroupMemberStatus.Removed;
        await db.SaveChangesAsync();
        return true;
    }

    /// <summary>Bans the member and deletes the posts and comments they wrote in this group during the last 7 days.</summary>
    public async Task<bool> BanAsync(int groupId, string actorId, string targetId)
    {
        var (actor, target) = await LoadPairAsync(groupId, actorId, targetId);
        if (actor is null || target is null || !CanManage(actor.Role, actorId, target.Role, targetId)) return false;

        var since = DateTime.UtcNow.AddDays(-7);
        db.Posts.RemoveRange(await db.Posts.Where(p => p.GroupId == groupId && p.AuthorId == targetId && p.CreatedUtc >= since).ToListAsync());
        var comments = await db.PostComments
            .Where(c => c.Post!.GroupId == groupId && c.AuthorId == targetId && c.CreatedUtc >= since).ToListAsync();
        // Delete replies first so no reply is left pointing at a removed comment.
        db.PostComments.RemoveRange(comments.Where(c => c.ParentId != null));
        await db.SaveChangesAsync();
        db.PostComments.RemoveRange(comments.Where(c => c.ParentId == null));
        await db.SaveChangesAsync();

        target.Status = GroupMemberStatus.Banned;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnbanAsync(int groupId, string actorId, string targetId)
    {
        var (actor, target) = await LoadPairAsync(groupId, actorId, targetId);
        if (actor is null || target is null || !IsStaff(actor.Role) || target.Status != GroupMemberStatus.Banned) return false;
        target.Status = GroupMemberStatus.Active;
        await db.SaveChangesAsync();
        return true;
    }

    private async Task<(GroupMember? Actor, GroupMember? Target)> LoadPairAsync(int groupId, string actorId, string targetId)
    {
        var rows = await db.GroupMembers.Where(m => m.GroupId == groupId && (m.UserId == actorId || m.UserId == targetId)).ToListAsync();
        var actor = rows.FirstOrDefault(m => m.UserId == actorId && m.Status == GroupMemberStatus.Active);
        return (actor, rows.FirstOrDefault(m => m.UserId == targetId));
    }
}
