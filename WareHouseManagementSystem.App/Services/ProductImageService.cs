using Microsoft.AspNetCore.Components.Forms;

namespace WareHouseManagementSystem.App.Services;

public sealed record ProductGalleryItem(string Url, string FileName);

public sealed class ProductImageService(IWebHostEnvironment env)
{
    private const long MaxFileBytes = 2 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private string UploadsRoot => Path.Combine(env.WebRootPath, "images", "products", "uploads");

    public IReadOnlyList<ProductGalleryItem> GetCustomImages(int productId)
    {
        if (productId <= 0) return [];
        var folder = Path.Combine(UploadsRoot, productId.ToString());
        if (!Directory.Exists(folder)) return [];

        return Directory.EnumerateFiles(folder)
            .Where(path => AllowedExtensions.Contains(Path.GetExtension(path)))
            .OrderBy(File.GetCreationTimeUtc)
            .Select(path =>
            {
                var fileName = Path.GetFileName(path);
                return new ProductGalleryItem($"/images/products/uploads/{productId}/{fileName}", fileName);
            })
            .ToList();
    }

    public static bool IsAllowedImage(IBrowserFile file)
    {
        if (file.Size <= 0 || file.Size > MaxFileBytes) return false;
        var ext = Path.GetExtension(file.Name);
        return AllowedExtensions.Contains(ext);
    }

    public async Task<ProductGalleryItem?> SaveUploadAsync(int productId, IBrowserFile file, CancellationToken ct = default)
    {
        if (productId <= 0 || !IsAllowedImage(file)) return null;

        var ext = Path.GetExtension(file.Name);
        await using var stream = file.OpenReadStream(MaxFileBytes, ct);
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, ct);
        return await SaveBytesAsync(productId, ext, ms.ToArray(), ct);
    }

    public async Task<ProductGalleryItem?> SaveBytesAsync(int productId, string extension, byte[] bytes, CancellationToken ct = default)
    {
        if (productId <= 0 || bytes.Length == 0 || bytes.Length > MaxFileBytes) return null;
        if (!AllowedExtensions.Contains(extension)) return null;

        var folder = Path.Combine(UploadsRoot, productId.ToString());
        Directory.CreateDirectory(folder);

        var safeName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.GetFullPath(Path.Combine(folder, safeName));
        var normalizedFolder = Path.GetFullPath(folder);
        if (!fullPath.StartsWith(normalizedFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        await File.WriteAllBytesAsync(fullPath, bytes, ct);
        return new ProductGalleryItem($"/images/products/uploads/{productId}/{safeName}", safeName);
    }

    public bool DeleteCustomImage(int productId, string fileName)
    {
        if (productId <= 0 || string.IsNullOrWhiteSpace(fileName)) return false;

        var safeFileName = Path.GetFileName(fileName);
        var folder = Path.GetFullPath(Path.Combine(UploadsRoot, productId.ToString()));
        var fullPath = Path.GetFullPath(Path.Combine(folder, safeFileName));
        if (!fullPath.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!File.Exists(fullPath)) return false;
        File.Delete(fullPath);
        return true;
    }

    public void DeleteAllForProduct(int productId)
    {
        if (productId <= 0) return;
        var folder = Path.Combine(UploadsRoot, productId.ToString());
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
