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

    public async Task EnsureLoadedAsync(bool forceRefresh = false, CancellationToken ct = default)
    {
        if (IsLoaded && !forceRefresh) return;
        if (!authSession.IsAuthenticated) return;

        await _lock.WaitAsync(ct);
        try
        {
            if (IsLoaded && !forceRefresh) return;

            var tasks = new List<Task<bool>>();

            if (authSession.HasPermission("warehouse:view"))
            {
                tasks.Add(LoadWarehousesAndTopologyAsync(ct));
            }
            if (authSession.HasPermission("product:view"))
            {
                tasks.Add(LoadCatalogAsync(ct));
            }
            if (authSession.HasPermission("supplier:view"))
            {
                tasks.Add(LoadSuppliersAsync(ct));
            }
            if (authSession.HasPermission("customer:view"))
            {
                tasks.Add(LoadCustomersAsync(ct));
            }
            if (authSession.HasPermission("role:view"))
            {
                tasks.Add(LoadRbacAsync(ct));
            }

            var results = await Task.WhenAll(tasks);
            IsLoaded = results.All(succeeded => succeeded);
        }
        finally
        {
            _lock.Release();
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
    }

    private async Task<bool> LoadWarehousesAndTopologyAsync(CancellationToken ct)
    {
        var whRes = await api.GetWarehousesAsync(null, ct);
        if (!whRes.IsSuccess || whRes.Data is null) return false;

        Warehouses = whRes.Data;
        var zoneMap = new Dictionary<int, IReadOnlyList<ZoneResponse>>();
        var locMap = new Dictionary<int, IReadOnlyList<LocationResponse>>();

        var canViewLocations = authSession.HasPermission("location:view");
        var perWhTasks = Warehouses.Select(async wh =>
        {
            var zTask = api.GetZonesAsync(wh.Id, ct);
            var lTask = canViewLocations ? api.GetLocationsAsync(wh.Id, null, ct) : Task.FromResult<WareHouseManagementSystem.Database.Shared.Result<IReadOnlyList<LocationResponse>>>(null!);
            await Task.WhenAll(zTask, lTask);
            return (wh.Id, zTask.Result, canViewLocations ? lTask.Result : null);
        });

        var allSucceeded = true;
        foreach (var (whId, zRes, lRes) in await Task.WhenAll(perWhTasks))
        {
            if (zRes.IsSuccess && zRes.Data is not null)
            {
                zoneMap[whId] = zRes.Data;
            }
            else
            {
                allSucceeded = false;
            }

            if (lRes is not null)
            {
                if (lRes.IsSuccess && lRes.Data is not null)
                {
                    locMap[whId] = lRes.Data;
                }
                else
                {
                    allSucceeded = false;
                }
            }
        }

        ZonesByWarehouse = zoneMap;
        LocationsByWarehouse = locMap;
        return allSucceeded;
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
