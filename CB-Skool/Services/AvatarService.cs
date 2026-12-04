using CB_Skool.Data;
using Microsoft.EntityFrameworkCore;

namespace CB_Skool.Services;

/// <summary>Profile pictures. Files live in App_Data/avatars and are served by /avatar/{userId}.</summary>
public class AvatarService(IWebHostEnvironment env)
{
    public const long MaxBytes = 2 * 1024 * 1024;
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".webp", ".gif" };

    public string Root => Path.Combine(env.ContentRootPath, "App_Data", "avatars");

    /// <summary>Sets or removes the picture on the user (the caller saves the user). Returns an error key, or null.</summary>
    public async Task<string?> ApplyAsync(AppUser user, IFormFile? file, bool remove)
    {
        if (file is { Length: > 0 })
        {
            var ext = Path.GetExtension(file.FileName);
            if (!Allowed.Contains(ext)) return "err.avatar_type";
            if (file.Length > MaxBytes) return "err.avatar_size";
            Directory.CreateDirectory(Root);
            var name = $"{user.Id}-{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
            await using (var fs = File.Create(Path.Combine(Root, name))) await file.CopyToAsync(fs);
            Delete(user.AvatarFile);
            user.AvatarFile = name;
        }
        else if (remove && user.AvatarFile is not null)
        {
            Delete(user.AvatarFile);
            user.AvatarFile = null;
        }
        return null;
    }

    private void Delete(string? file)
    {
        if (string.IsNullOrEmpty(file)) return;
        var path = Path.Combine(Root, Path.GetFileName(file));
        if (File.Exists(path)) File.Delete(path);
    }
}

public static class AvatarEndpoints
{
    public static void MapAvatars(this WebApplication app)
    {
        app.MapGet("/avatar/{id}", async (string id, AppDbContext db, AvatarService avatars, HttpContext http) =>
        {
            var file = await db.Users.Where(u => u.Id == id).Select(u => u.AvatarFile).FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(file)) return Results.NotFound();
            var path = Path.Combine(avatars.Root, Path.GetFileName(file));
            if (!File.Exists(path)) return Results.NotFound();
            var type = Path.GetExtension(file).ToLowerInvariant() switch
            {
                ".png" => "image/png", ".webp" => "image/webp", ".gif" => "image/gif", _ => "image/jpeg"
            };
            http.Response.Headers["X-Content-Type-Options"] = "nosniff";
            http.Response.Headers.CacheControl = "private, max-age=86400"; // the URL changes with the file name (?v=)
            return Results.File(path, type);
        }).RequireAuthorization();
    }
}
