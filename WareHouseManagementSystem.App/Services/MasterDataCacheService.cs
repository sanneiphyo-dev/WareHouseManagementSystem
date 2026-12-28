using WarehouseManagementSystem.Api.Features.Admin;
using WarehouseManagementSystem.Api.Features.MasterData;
using WarehouseManagementSystem.Api.Features.Warehouse;

namespace WareHouseManagementSystem.App.Services;

public class MasterDataCacheService(
    WmsApiClient api,
    AuthSessionService authSession)
{
    private readonly SemaphoreSlim _lock = new(1, 1);

    public IReadOnlyList<WarehouseResponse> Warehouses { get; private set; } = [];
    public Dictionary<int, IReadOnlyList<ZoneResponse>> ZonesByWarehouse { get; private set; } = [];
    public Dictionary<int, IReadOnlyList<LocationResponse>> LocationsByWarehouse { get; private set; } = [];
    public IReadOnlyList<CategoryResponse> Categories { get; private set; } = [];
    public IReadOnlyList<UomResponse> Uoms { get; private set; } = [];
    public IReadOnlyList<ProductResponse> Products { get; private set; } = [];
    public int ProductTotalCount { get; private set; }
    public IReadOnlyList<SupplierResponse> Suppliers { get; private set; } = [];
    public IReadOnlyList<CustomerResponse> Customers { get; private set; } = [];
    public IReadOnlyList<RoleResponse> Roles { get; private set; } = [];
    public IReadOnlyList<PermissionResponse> Permissions { get; private set; } = [];

    public IReadOnlyList<ZoneResponse> AllZones => ZonesByWarehouse.Values.SelectMany(z => z).ToList();
    public IReadOnlyList<LocationResponse> AllLocations => LocationsByWarehouse.Values.SelectMany(l => l).ToList();

    public bool IsLoaded { get; private set; }

    private Task? _inFlightEnsureTask;

    public async Task EnsureLoadedAsync(bool forceRefresh = false, CancellationToken ct = default)
    {
        if (IsLoaded && !forceRefresh) return;
        if (!authSession.IsAuthenticated) return;

        Task sharedTask;
        await _lock.WaitAsync(ct);
        try
        {
            if (IsLoaded && !forceRefresh) return;

            if (forceRefresh)
            {
                api.InvalidateReadCache();
            }

            if (_inFlightEnsureTask is null || _inFlightEnsureTask.IsCompleted || forceRefresh)
            {
                _inFlightEnsureTask = LoadAllSectionsAsync();
            }

            sharedTask = _inFlightEnsureTask;
        }
        finally
        {
            _lock.Release();
        }

        await sharedTask.WaitAsync(ct);
    }

    private async Task LoadAllSectionsAsync()
    {
        try
        {
            var tasks = new List<Task<bool>>();

            if (authSession.HasPermission("warehouse:view"))
            {
                tasks.Add(LoadWarehousesAndTopologyAsync(CancellationToken.None));
            }
            if (authSession.HasPermission("product:view"))
            {
                tasks.Add(LoadCatalogAsync(CancellationToken.None));
            }
            if (authSession.HasPermission("supplier:view"))
            {
                tasks.Add(LoadSuppliersAsync(CancellationToken.None));
            }
            if (authSession.HasPermission("customer:view"))
            {
                tasks.Add(LoadCustomersAsync(CancellationToken.None));
            }
            if (authSession.HasPermission("role:view"))
            {
                tasks.Add(LoadRbacAsync(CancellationToken.None));
            }

            var results = await Task.WhenAll(tasks);
            IsLoaded = results.Length == 0 || results.Any(succeeded => succeeded);
        }
        finally
        {
            _inFlightEnsureTask = null;
        }
    }

    public async Task RefreshWarehousesAsync(CancellationToken ct = default)
    {
        if (!authSession.HasPermission("warehouse:view")) return;
        await LoadWarehousesAndTopologyAsync(ct);
    }

    public async Task RefreshCatalogAsync(CancellationToken ct = default)
    {
        if (!authSession.HasPermission("product:view")) return;
        await LoadCatalogAsync(ct);
    }

    public async Task RefreshPartnersAsync(CancellationToken ct = default)
    {
        var tasks = new List<Task>();
        if (authSession.HasPermission("supplier:view")) tasks.Add(LoadSuppliersAsync(ct));
        if (authSession.HasPermission("customer:view")) tasks.Add(LoadCustomersAsync(ct));
        await Task.WhenAll(tasks);
    }

    public async Task RefreshRbacAsync(CancellationToken ct = default)
    {
        if (!authSession.HasPermission("role:view")) return;
        await LoadRbacAsync(ct);
    }

    public void Clear()
    {
        Warehouses = [];
        ZonesByWarehouse = [];
        LocationsByWarehouse = [];
        Categories = [];
        Uoms = [];
        Products = [];
        ProductTotalCount = 0;
        Suppliers = [];
        Customers = [];
        Roles = [];
        Permissions = [];
        IsLoaded = false;
        _inFlightEnsureTask = null;
        api.InvalidateReadCache();
    }

    private async Task<bool> LoadWarehousesAndTopologyAsync(CancellationToken ct)
    {
        var canViewLocations = authSession.HasPermission("location:view");
        var whTask = api.GetWarehousesAsync(null, ct);
        var zTask = api.GetZonesAsync(null, ct);
        var lTask = canViewLocations
            ? api.GetLocationsAsync(null, null, ct)
            : Task.FromResult<WareHouseManagementSystem.Database.Shared.Result<IReadOnlyList<LocationResponse>>>(null!);

        await Task.WhenAll(whTask, zTask, lTask);

        var whRes = whTask.Result;
        if (!whRes.IsSuccess || whRes.Data is null) return false;

        Warehouses = whRes.Data;

        var zoneMap = zTask.Result.IsSuccess && zTask.Result.Data is not null
            ? zTask.Result.Data.GroupBy(z => z.WarehouseId).ToDictionary(g => g.Key, g => (IReadOnlyList<ZoneResponse>)g.ToList())
            : new Dictionary<int, IReadOnlyList<ZoneResponse>>();

        var locMap = lTask.Result is { IsSuccess: true, Data: not null }
            ? lTask.Result.Data.GroupBy(l => l.WarehouseId).ToDictionary(g => g.Key, g => (IReadOnlyList<LocationResponse>)g.ToList())
            : new Dictionary<int, IReadOnlyList<LocationResponse>>();

        foreach (var wh in Warehouses)
        {
            zoneMap.TryAdd(wh.Id, []);
            locMap.TryAdd(wh.Id, []);
        }

        ZonesByWarehouse = zoneMap;
        LocationsByWarehouse = locMap;
        return zTask.Result.IsSuccess && (!canViewLocations || (lTask.Result?.IsSuccess ?? false));
    }

    private async Task<bool> LoadCatalogAsync(CancellationToken ct)
    {
        var catTask = api.GetCategoriesAsync(ct);
        var uomTask = api.GetUomsAsync(ct);
        var prodTask = api.GetProductsAsync(200, null, ct);
        await Task.WhenAll(catTask, uomTask, prodTask);

        var ok = true;
        if (catTask.Result.IsSuccess && catTask.Result.Data is not null) Categories = catTask.Result.Data;
        else ok = false;

        if (uomTask.Result.IsSuccess && uomTask.Result.Data is not null) Uoms = uomTask.Result.Data;
        else ok = false;

        if (prodTask.Result.IsSuccess && prodTask.Result.Data is not null)
        {
            Products = prodTask.Result.Data.Items;
            ProductTotalCount = prodTask.Result.Data.TotalCount;
        }
        else ok = false;

        return ok;
    }

    private async Task<bool> LoadSuppliersAsync(CancellationToken ct)
    {
        var supRes = await api.GetSuppliersAsync(null, ct);
        if (!supRes.IsSuccess || supRes.Data is null) return false;
        Suppliers = supRes.Data;
        return true;
    }

    private async Task<bool> LoadCustomersAsync(CancellationToken ct)
    {
        var cusRes = await api.GetCustomersAsync(null, ct);
        if (!cusRes.IsSuccess || cusRes.Data is null) return false;
        Customers = cusRes.Data;
        return true;
    }

    private async Task<bool> LoadRbacAsync(CancellationToken ct)
    {
        var roleTask = api.GetRolesAsync(ct);
        var permTask = api.GetPermissionsAsync(ct);
        await Task.WhenAll(roleTask, permTask);

        var ok = true;
        if (roleTask.Result.IsSuccess && roleTask.Result.Data is not null) Roles = roleTask.Result.Data;
        else ok = false;

        if (permTask.Result.IsSuccess && permTask.Result.Data is not null) Permissions = permTask.Result.Data;
        else ok = false;

        return ok;
    }
}
