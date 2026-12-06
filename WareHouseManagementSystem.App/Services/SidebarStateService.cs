using Microsoft.JSInterop;

namespace WareHouseManagementSystem.App.Services;

public class SidebarStateService(IJSRuntime js)
{
    private const string CollapsedStorageKey = "wms_sidebar_collapsed";
    private const string ThemeStorageKey = "wms_theme";

    public event Action? OnChange;

    public bool IsInitialized { get; private set; }
    public bool IsCollapsed { get; private set; }
    public bool IsMobileOpen { get; private set; }
    public bool IsDarkMode { get; private set; }
    public int? SelectedWarehouseId { get; private set; }
    public string? ActivePopover { get; private set; }
    public IReadOnlyList<(string Label, Action? OnClick)>? CustomBreadcrumbs { get; private set; }

    public void SetCustomBreadcrumbs(IReadOnlyList<(string Label, Action? OnClick)>? crumbs)
    {
        CustomBreadcrumbs = crumbs;
        NotifyStateChanged();
    }

    public async Task InitializeAsync()
    {
        if (IsInitialized) return;

        try
        {
            var collapsedRaw = await js.InvokeAsync<string?>("wmsSidebar.getStorage", CollapsedStorageKey);
            IsCollapsed = string.Equals(collapsedRaw, "true", StringComparison.OrdinalIgnoreCase);

            var themeRaw = await js.InvokeAsync<string?>("wmsSidebar.getStorage", ThemeStorageKey);
            IsDarkMode = string.Equals(themeRaw, "dark", StringComparison.OrdinalIgnoreCase);
            await js.InvokeVoidAsync("wmsSidebar.setTheme", IsDarkMode);
        }
        catch
        {
        }

        IsInitialized = true;
        NotifyStateChanged();
    }

    public async Task ToggleCollapsedAsync()
    {
        IsCollapsed = !IsCollapsed;
        ActivePopover = null;
        try
        {
            await js.InvokeVoidAsync("wmsSidebar.setStorage", CollapsedStorageKey, IsCollapsed ? "true" : "false");
        }
        catch
        {
        }
        NotifyStateChanged();
    }

    public async Task ToggleMobileAsync()
    {
        IsMobileOpen = !IsMobileOpen;
        ActivePopover = null;
        await SyncBodyScrollLockAsync();
        NotifyStateChanged();
    }

    public async Task CloseMobileAsync()
    {
        if (!IsMobileOpen) return;
        IsMobileOpen = false;
        await SyncBodyScrollLockAsync();
        NotifyStateChanged();
    }

    public Task ToggleThemeAsync() => SetDarkModeAsync(!IsDarkMode);

    public async Task SetDarkModeAsync(bool dark)
    {
        if (IsDarkMode == dark) return;
        IsDarkMode = dark;
        try
        {
            await js.InvokeVoidAsync("wmsSidebar.setTheme", IsDarkMode);
            await js.InvokeVoidAsync("wmsSidebar.setStorage", ThemeStorageKey, IsDarkMode ? "dark" : "light");
        }
        catch
        {
        }
        NotifyStateChanged();
    }

    public void SetSelectedWarehouse(int? warehouseId)
    {
        SelectedWarehouseId = warehouseId;
        ActivePopover = null;
        NotifyStateChanged();
    }

    public void TogglePopover(string popoverName)
    {
        ActivePopover = string.Equals(ActivePopover, popoverName, StringComparison.Ordinal) ? null : popoverName;
        NotifyStateChanged();
    }

    public void CloseAllPopovers()
    {
        if (ActivePopover is null) return;
        ActivePopover = null;
        NotifyStateChanged();
    }

    private async Task SyncBodyScrollLockAsync()
    {
        try
        {
            await js.InvokeVoidAsync("wmsSidebar.setBodyScrollLock", IsMobileOpen);
        }
        catch
        {
        }
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
