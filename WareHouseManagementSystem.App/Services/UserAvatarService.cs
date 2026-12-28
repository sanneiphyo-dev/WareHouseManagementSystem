using Microsoft.AspNetCore.Components.Forms;

namespace WareHouseManagementSystem.App.Services;

public sealed class UserAvatarService(IWebHostEnvironment env)
{
    private const long MaxFileBytes = 2 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private string AvatarsRoot => Path.Combine(env.WebRootPath, "images", "avatars");

    public string? GetAvatarUrl(int userId)
    {
        if (userId <= 0) return null;
        var folder = Path.Combine(AvatarsRoot, userId.ToString());
        if (!Directory.Exists(folder)) return null;

        var file = Directory.EnumerateFiles(folder)
            .Where(p => AllowedExtensions.Contains(Path.GetExtension(p)))
            .OrderByDescending(File.GetCreationTimeUtc)
            .FirstOrDefault();

        return file is null ? null : $"/images/avatars/{userId}/{Path.GetFileName(file)}";
    }

    public async Task<string?> SaveAvatarAsync(int userId, IBrowserFile file, CancellationToken ct = default)
    {
        if (userId <= 0 || file.Size <= 0 || file.Size > MaxFileBytes) return null;
        var ext = Path.GetExtension(file.Name);
        if (!AllowedExtensions.Contains(ext)) return null;

        var folder = Path.Combine(AvatarsRoot, userId.ToString());
        Directory.CreateDirectory(folder);

        foreach (var existing in Directory.EnumerateFiles(folder))
        {
            File.Delete(existing);
        }

        var safeName = $"avatar_{DateTime.UtcNow:yyyyMMddHHmmssfff}{ext.ToLowerInvariant()}";
        var normalizedFolder = Path.GetFullPath(folder);
        var fullPath = Path.GetFullPath(Path.Combine(normalizedFolder, safeName));
        if (!fullPath.StartsWith(normalizedFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        await using var stream = file.OpenReadStream(MaxFileBytes, ct);
        await using var fs = File.Create(fullPath);
        await stream.CopyToAsync(fs, ct);

        return $"/images/avatars/{userId}/{safeName}";
    }
}
