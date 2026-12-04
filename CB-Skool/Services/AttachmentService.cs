using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Stores uploaded files on disk (App_Data/uploads) and their rows in the database.</summary>
public class AttachmentService(AppDbContext db, IWebHostEnvironment env)
{
    public const long MaxBytes = 10 * 1024 * 1024;
    public const int MaxFilesPerUpload = 5;
    public const int MaxFilesPerOwner = 20;

    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".csv", ".zip",
        ".png", ".jpg", ".jpeg", ".gif", ".webp", ".mp3", ".mp4"
    };

    private static readonly HashSet<string> Images = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".webp" };

    public static bool IsImage(string fileName) => Images.Contains(Path.GetExtension(fileName));

    public string Root => Path.Combine(env.ContentRootPath, "App_Data", "uploads");

    /// <summary>Saves the chosen files. Returns the error keys (empty when all went well). Empty file boxes are ignored.</summary>
    public async Task<List<string>> SaveAsync(IFormFileCollection? files, int groupId, string ownerType, int ownerId, string uploaderId)
    {
        var errors = new List<string>();
        var chosen = files?.Where(f => f.Length > 0).ToList() ?? [];
        if (chosen.Count == 0) return errors;
        if (chosen.Count > MaxFilesPerUpload) { errors.Add("err.file_count"); return errors; }
        var existing = await db.Attachments.CountAsync(a => a.OwnerType == ownerType && a.OwnerId == ownerId);
        if (existing + chosen.Count > MaxFilesPerOwner) { errors.Add("err.file_count"); return errors; }

        Directory.CreateDirectory(Root);
        foreach (var f in chosen)
        {
            var ext = Path.GetExtension(f.FileName);
            if (!Allowed.Contains(ext)) { errors.Add("err.file_type"); continue; }
            if (f.Length > MaxBytes) { errors.Add("err.file_size"); continue; }

            var stored = Guid.NewGuid().ToString("N") + ext.ToLowerInvariant();
            await using (var fs = File.Create(Path.Combine(Root, stored)))
                await f.CopyToAsync(fs);

            var name = Path.GetFileName(f.FileName);
            db.Attachments.Add(new Attachment
            {
                GroupId = groupId, OwnerType = ownerType, OwnerId = ownerId, UploaderId = uploaderId,
                FileName = name.Length > 255 ? name[^255..] : name, StoredName = stored,
                ContentType = ContentTypeFor(ext), SizeBytes = f.Length
            });
        }
        await db.SaveChangesAsync();
        return errors.Distinct().ToList();
    }

    public Task<List<Attachment>> ListAsync(string ownerType, int ownerId) =>
        db.Attachments.Where(a => a.OwnerType == ownerType && a.OwnerId == ownerId).OrderBy(a => a.Id).ToListAsync();

    public async Task DeleteAsync(Attachment a)
    {
        db.Attachments.Remove(a);
        await db.SaveChangesAsync();
        var path = Path.Combine(Root, a.StoredName);
        if (File.Exists(path)) File.Delete(path);
    }

    /// <summary>Removes every file of an owner (used when a post, lesson or assignment is deleted).</summary>
    public async Task DeleteAllAsync(string ownerType, int ownerId)
    {
        foreach (var a in await ListAsync(ownerType, ownerId)) await DeleteAsync(a);
    }

    private static string ContentTypeFor(string ext) => ext.ToLowerInvariant() switch
    {
        ".pdf" => "application/pdf",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".webp" => "image/webp",
        ".mp3" => "audio/mpeg",
        ".mp4" => "video/mp4",
        ".txt" or ".csv" => "text/plain",
        ".zip" => "application/zip",
        _ => "application/octet-stream"
    };
}
