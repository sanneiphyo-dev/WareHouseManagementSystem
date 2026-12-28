using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using WarehouseManagementSystem.Api.Features.Auth;

namespace WareHouseManagementSystem.App.Services;

public class StoredAuthSession
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserSummaryResponse User { get; set; } = new();
    public IReadOnlyList<MenuTreeResponse> Menus { get; set; } = [];
    public IReadOnlyList<string> Permissions { get; set; } = [];
}

public class AuthSessionService(ProtectedSessionStorage sessionStorage)
{
    private const string StorageKey = "wms_auth_session";

    public event Action? OnChange;

    public bool IsInitialized { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken) && ExpiresAt > DateTime.UtcNow;
    public string AccessToken { get; private set; } = string.Empty;
    public string RefreshToken { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public UserSummaryResponse? User { get; private set; }
    public IReadOnlyList<MenuTreeResponse> Menus { get; private set; } = [];
    public HashSet<string> Permissions { get; private set; } = new(StringComparer.OrdinalIgnoreCase);

    public bool HasPermission(string permissionCode) => Permissions.Contains(permissionCode);

    public async Task SetSessionAsync(LoginResponse login, MyMenusResponse myMenus)
    {
        AccessToken = login.AccessToken;
        RefreshToken = login.RefreshToken;
        ExpiresAt = login.ExpiresAt;
        User = login.User;
        Menus = myMenus.Menus;
        Permissions = new HashSet<string>(myMenus.Permissions, StringComparer.OrdinalIgnoreCase);
        IsInitialized = true;

        await sessionStorage.SetAsync(StorageKey, new StoredAuthSession
        {
            AccessToken = login.AccessToken,
            RefreshToken = login.RefreshToken,
            ExpiresAt = login.ExpiresAt,
            User = login.User,
            Menus = myMenus.Menus,
            Permissions = myMenus.Permissions
        });

        NotifyStateChanged();
    }

    public async Task<bool> TryRestoreAsync()
    {
        if (IsInitialized)
        {
            return IsAuthenticated;
        }

        try
        {
            var result = await sessionStorage.GetAsync<StoredAuthSession>(StorageKey);
            IsInitialized = true;

            if (result.Success && result.Value is not null && result.Value.ExpiresAt > DateTime.UtcNow)
            {
                AccessToken = result.Value.AccessToken;
                RefreshToken = result.Value.RefreshToken;
                ExpiresAt = result.Value.ExpiresAt;
                User = result.Value.User;
                Menus = result.Value.Menus;
                Permissions = new HashSet<string>(result.Value.Permissions, StringComparer.OrdinalIgnoreCase);
                NotifyStateChanged();
                return true;
            }
        }
        catch
        {
            IsInitialized = true;
        }

        return false;
    }

    public async Task UpdateUserAsync(UserSummaryResponse updatedUser)
    {
        User = updatedUser;
        await sessionStorage.SetAsync(StorageKey, new StoredAuthSession
        {
            AccessToken = AccessToken,
            RefreshToken = RefreshToken,
            ExpiresAt = ExpiresAt,
            User = updatedUser,
            Menus = Menus,
            Permissions = Permissions.ToList()
        });

        NotifyStateChanged();
    }

    public async Task ClearSessionAsync()
    {
        AccessToken = string.Empty;
        RefreshToken = string.Empty;
        ExpiresAt = DateTime.MinValue;
        User = null;
        Menus = [];
        Permissions.Clear();
        IsInitialized = true;

        try
        {
            await sessionStorage.DeleteAsync(StorageKey);
        }
        catch
        {
        }

        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
