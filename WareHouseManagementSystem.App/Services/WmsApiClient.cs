using System.Net.Http.Headers;
using System.Net.Http.Json;
using WarehouseManagementSystem.Api.Features.Admin;
using WarehouseManagementSystem.Api.Features.Inbound;
using WarehouseManagementSystem.Api.Features.Inventory;
using WarehouseManagementSystem.Api.Features.MasterData;
using WarehouseManagementSystem.Api.Features.Warehouse;
using WareHouseManagementSystem.Database.Shared;

namespace WareHouseManagementSystem.App.Services;

public class WmsApiClient(
    IHttpClientFactory httpClientFactory,
    AuthSessionService authSession)
{
    public Task<Result<UserPagedResponse>> GetUsersAsync(int pageNumber = 1, int pageSize = 20, string? search = null, CancellationToken ct = default)
        => GetAsync<UserPagedResponse>($"api/Admin/users?pageNumber={pageNumber}&pageSize={pageSize}&search={Uri.EscapeDataString(search ?? "")}", ct);

    public Task<Result<UserListItemResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default)
        => PostAsync<CreateUserRequest, UserListItemResponse>("api/Admin/users", request, ct);

    public Task<Result<UserListItemResponse>> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken ct = default)
        => PutAsync<UpdateUserRequest, UserListItemResponse>($"api/Admin/users/{userId}", request, ct);

    public Task<Result<bool>> DeleteUserAsync(int userId, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/Admin/users/{userId}", ct);

    public Task<Result<bool>> UpdateUserStatusAsync(int userId, bool isActive, CancellationToken ct = default)
        => PutAsync<UpdateUserStatusRequest, bool>($"api/Admin/users/{userId}/status", new UpdateUserStatusRequest { IsActive = isActive }, ct);

    public Task<Result<bool>> AssignUserRoleAsync(int userId, AssignUserRoleRequest request, CancellationToken ct = default)
        => PutAsync<AssignUserRoleRequest, bool>($"api/Admin/users/{userId}/roles", request, ct);

    public Task<Result<IReadOnlyList<RoleResponse>>> GetRolesAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<RoleResponse>>("api/Admin/roles", ct);

    public Task<Result<RoleResponse>> CreateRoleAsync(CreateRoleRequest request, CancellationToken ct = default)
        => PostAsync<CreateRoleRequest, RoleResponse>("api/Admin/roles", request, ct);

    public Task<Result<RoleResponse>> UpdateRoleAsync(int roleId, UpdateRoleRequest request, CancellationToken ct = default)
        => PutAsync<UpdateRoleRequest, RoleResponse>($"api/Admin/roles/{roleId}", request, ct);

    public Task<Result<bool>> DeleteRoleAsync(int roleId, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/Admin/roles/{roleId}", ct);

    public Task<Result<IReadOnlyList<int>>> GetRolePermissionsAsync(int roleId, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<int>>($"api/Admin/roles/{roleId}/permissions", ct);

    public Task<Result<bool>> AssignRolePermissionsAsync(int roleId, IReadOnlyList<int> permissionIds, CancellationToken ct = default)
        => PutAsync<AssignRolePermissionsRequest, bool>($"api/Admin/roles/{roleId}/permissions", new AssignRolePermissionsRequest { PermissionIds = permissionIds }, ct);

    public Task<Result<ProfileResponse>> GetProfileAsync(CancellationToken ct = default)
        => GetAsync<ProfileResponse>("api/Auth/profile", ct);

    public Task<Result<ProfileResponse>> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken ct = default)
        => PutAsync<UpdateProfileRequest, ProfileResponse>("api/Auth/profile", request, ct);

    public Task<Result<bool>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
        => PostAsync<ChangePasswordRequest, bool>("api/Auth/change-password", request, ct);

    public Task<Result<IReadOnlyList<PermissionResponse>>> GetPermissionsAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<PermissionResponse>>("api/Admin/permissions", ct);

    public Task<Result<IReadOnlyList<MenuItemResponse>>> GetAdminMenusAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<MenuItemResponse>>("api/Admin/menus", ct);

    public Task<Result<IReadOnlyList<WarehouseResponse>>> GetWarehousesAsync(bool? isActive = null, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<WarehouseResponse>>(isActive.HasValue ? $"api/warehouses?isActive={isActive.Value}" : "api/warehouses", ct);

    public Task<Result<WarehouseResponse>> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken ct = default)
        => PostAsync<CreateWarehouseRequest, WarehouseResponse>("api/warehouses", request, ct);

    public Task<Result<WarehouseResponse>> UpdateWarehouseAsync(int id, UpdateWarehouseRequest request, CancellationToken ct = default)
        => PutAsync<UpdateWarehouseRequest, WarehouseResponse>($"api/warehouses/{id}", request, ct);

    public Task<Result<bool>> DeleteWarehouseAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/warehouses/{id}", ct);

    public Task<Result<IReadOnlyList<ZoneResponse>>> GetZonesAsync(int? warehouseId = null, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<ZoneResponse>>(warehouseId is > 0 ? $"api/zones?warehouseId={warehouseId}" : "api/zones", ct);

    public Task<Result<ZoneResponse>> CreateZoneAsync(CreateZoneRequest request, CancellationToken ct = default)
        => PostAsync<CreateZoneRequest, ZoneResponse>("api/zones", request, ct);

    public Task<Result<ZoneResponse>> UpdateZoneAsync(int id, UpdateZoneRequest request, CancellationToken ct = default)
        => PutAsync<UpdateZoneRequest, ZoneResponse>($"api/zones/{id}", request, ct);

    public Task<Result<bool>> DeleteZoneAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/zones/{id}", ct);

    public Task<Result<IReadOnlyList<LocationResponse>>> GetLocationsAsync(int? warehouseId = null, int? zoneId = null, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (warehouseId is > 0) qs.Add($"warehouseId={warehouseId.Value}");
        if (zoneId.HasValue) qs.Add($"zoneId={zoneId.Value}");
        var url = qs.Count > 0 ? $"api/locations?{string.Join("&", qs)}" : "api/locations";
        return GetAsync<IReadOnlyList<LocationResponse>>(url, ct);
    }

    public Task<Result<LocationResponse>> CreateLocationAsync(CreateLocationRequest request, CancellationToken ct = default)
        => PostAsync<CreateLocationRequest, LocationResponse>("api/locations", request, ct);

    public Task<Result<LocationResponse>> UpdateLocationAsync(int id, UpdateLocationRequest request, CancellationToken ct = default)
        => PutAsync<UpdateLocationRequest, LocationResponse>($"api/locations/{id}", request, ct);

    public Task<Result<bool>> DeleteLocationAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/locations/{id}", ct);

    public async Task<(bool Healthy, long LatencyMs)> CheckHealthAsync(CancellationToken ct = default)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var client = httpClientFactory.CreateClient(AuthApiClient.ClientName);
            using var res = await client.GetAsync("health", ct);
            sw.Stop();
            return (res.IsSuccessStatusCode, Math.Max(1, sw.ElapsedMilliseconds));
        }
        catch
        {
            sw.Stop();
            return (false, sw.ElapsedMilliseconds);
        }
    }

    public Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<CategoryResponse>>("api/categories", ct);

    public Task<Result<CategoryResponse>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
        => PostAsync<CreateCategoryRequest, CategoryResponse>("api/categories", request, ct);

    public Task<Result<CategoryResponse>> UpdateCategoryAsync(int id, CreateCategoryRequest request, CancellationToken ct = default)
        => PutAsync<CreateCategoryRequest, CategoryResponse>($"api/categories/{id}", request, ct);

    public Task<Result<bool>> DeleteCategoryAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/categories/{id}", ct);

    public Task<Result<IReadOnlyList<UomResponse>>> GetUomsAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<UomResponse>>("api/uoms", ct);

    public Task<Result<UomResponse>> CreateUomAsync(CreateUomRequest request, CancellationToken ct = default)
        => PostAsync<CreateUomRequest, UomResponse>("api/uoms", request, ct);

    public Task<Result<UomResponse>> UpdateUomAsync(int id, CreateUomRequest request, CancellationToken ct = default)
        => PutAsync<CreateUomRequest, UomResponse>($"api/uoms/{id}", request, ct);

    public Task<Result<bool>> DeleteUomAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/uoms/{id}", ct);

    public Task<Result<ProductPagedResponse>> GetProductsAsync(int pageSize = 100, string? search = null, CancellationToken ct = default)
        => GetAsync<ProductPagedResponse>($"api/products?pageNumber=1&pageSize={pageSize}&search={Uri.EscapeDataString(search ?? "")}", ct);

    public Task<Result<ProductResponse>> LookupBarcodeAsync(string barcode, CancellationToken ct = default)
        => GetAsync<ProductResponse>($"api/products/barcode/{Uri.EscapeDataString(barcode.Trim())}", ct);

    public Task<Result<ProductResponse>> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default)
        => PostAsync<CreateProductRequest, ProductResponse>("api/products", request, ct);

    public Task<Result<ProductResponse>> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
        => PutAsync<UpdateProductRequest, ProductResponse>($"api/products/{id}", request, ct);

    public Task<Result<bool>> DeleteProductAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/products/{id}", ct);

    public Task<Result<IReadOnlyList<SupplierResponse>>> GetSuppliersAsync(bool? isActive = null, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<SupplierResponse>>(isActive.HasValue ? $"api/suppliers?isActive={isActive.Value}" : "api/suppliers", ct);

    public Task<Result<SupplierResponse>> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken ct = default)
        => PostAsync<CreateSupplierRequest, SupplierResponse>("api/suppliers", request, ct);

    public Task<Result<SupplierResponse>> UpdateSupplierAsync(int id, UpdateSupplierRequest request, CancellationToken ct = default)
        => PutAsync<UpdateSupplierRequest, SupplierResponse>($"api/suppliers/{id}", request, ct);

    public Task<Result<bool>> DeleteSupplierAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/suppliers/{id}", ct);

    public Task<Result<IReadOnlyList<CustomerResponse>>> GetCustomersAsync(bool? isActive = null, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<CustomerResponse>>(isActive.HasValue ? $"api/customers?isActive={isActive.Value}" : "api/customers", ct);

    public Task<Result<CustomerResponse>> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default)
        => PostAsync<CreateCustomerRequest, CustomerResponse>("api/customers", request, ct);

    public Task<Result<CustomerResponse>> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken ct = default)
        => PutAsync<UpdateCustomerRequest, CustomerResponse>($"api/customers/{id}", request, ct);

    public Task<Result<bool>> DeleteCustomerAsync(int id, CancellationToken ct = default)
        => DeleteAsync<bool>($"api/customers/{id}", ct);

    public Task<Result<PurchaseOrderPagedResponse>> GetPurchaseOrdersAsync(int? warehouseId, int? status = null, CancellationToken ct = default)
    {
        var url = "api/purchase-orders?pageNumber=1&pageSize=50";
        if (warehouseId.HasValue) url += $"&warehouseId={warehouseId.Value}";
        if (status.HasValue) url += $"&status={status.Value}";
        return GetAsync<PurchaseOrderPagedResponse>(url, ct);
    }

    public Task<Result<PurchaseOrderResponse>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, CancellationToken ct = default)
        => PostAsync<CreatePurchaseOrderRequest, PurchaseOrderResponse>("api/purchase-orders", request, ct);

    public Task<Result<PurchaseOrderResponse>> UpdatePurchaseOrderAsync(int id, UpdatePurchaseOrderRequest request, CancellationToken ct = default)
        => PutAsync<UpdatePurchaseOrderRequest, PurchaseOrderResponse>($"api/purchase-orders/{id}", request, ct);

    public Task<Result<bool>> ApprovePurchaseOrderAsync(int id, CancellationToken ct = default)
        => PostEmptyAsync<bool>($"api/purchase-orders/{id}/approve", ct);

    public Task<Result<bool>> CancelPurchaseOrderAsync(int id, CancellationToken ct = default)
        => PostEmptyAsync<bool>($"api/purchase-orders/{id}/cancel", ct);

    public Task<Result<GoodsReceiptPagedResponse>> GetGoodsReceiptsAsync(int? warehouseId, int? status = null, CancellationToken ct = default)
    {
        var url = "api/goods-receipts?pageNumber=1&pageSize=50";
        if (warehouseId.HasValue) url += $"&warehouseId={warehouseId.Value}";
        if (status.HasValue) url += $"&status={status.Value}";
        return GetAsync<GoodsReceiptPagedResponse>(url, ct);
    }

    public Task<Result<GoodsReceiptResponse>> CreateGoodsReceiptAsync(CreateGoodsReceiptRequest request, CancellationToken ct = default)
        => PostAsync<CreateGoodsReceiptRequest, GoodsReceiptResponse>("api/goods-receipts", request, ct);

    public Task<Result<GoodsReceiptResponse>> UpdateGoodsReceiptAsync(int id, UpdateGoodsReceiptRequest request, CancellationToken ct = default)
        => PutAsync<UpdateGoodsReceiptRequest, GoodsReceiptResponse>($"api/goods-receipts/{id}", request, ct);

    public Task<Result<bool>> CompleteGoodsReceiptAsync(int id, CancellationToken ct = default)
        => PostEmptyAsync<bool>($"api/goods-receipts/{id}/complete", ct);

    public Task<Result<InventoryBalancePagedResponse>> GetBalancesAsync(int? warehouseId, int pageSize = 50, CancellationToken ct = default)
    {
        var url = warehouseId.HasValue
            ? $"api/inventory/balances?warehouseId={warehouseId.Value}&pageNumber=1&pageSize={pageSize}"
            : $"api/inventory/balances?pageNumber=1&pageSize={pageSize}";
        return GetAsync<InventoryBalancePagedResponse>(url, ct);
    }

    public Task<Result<IReadOnlyList<InventoryBatchResponse>>> GetExpiringBatchesAsync(DateOnly? expiringBefore = null, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<InventoryBatchResponse>>(expiringBefore.HasValue ? $"api/inventory/batches?expiringBefore={expiringBefore.Value:yyyy-MM-dd}" : "api/inventory/batches", ct);

    public Task<Result<IReadOnlyList<InventorySerialResponse>>> GetSerialsAsync(int? warehouseId = null, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<InventorySerialResponse>>(warehouseId.HasValue ? $"api/inventory/serials?warehouseId={warehouseId.Value}" : "api/inventory/serials", ct);

    public Task<Result<StockMovementPagedResponse>> GetRecentMovementsAsync(int? warehouseId, int pageSize = 20, string? movementType = null, CancellationToken ct = default)
    {
        var url = $"api/inventory/movements?pageNumber=1&pageSize={pageSize}";
        if (warehouseId.HasValue) url += $"&warehouseId={warehouseId.Value}";
        if (!string.IsNullOrWhiteSpace(movementType)) url += $"&movementType={Uri.EscapeDataString(movementType)}";
        return GetAsync<StockMovementPagedResponse>(url, ct);
    }

    private static readonly TimeSpan ReadCacheTtl = TimeSpan.FromSeconds(20);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, (DateTime ExpiresUtc, object Result)> _readCache = new();
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, object> _inFlightGets = new();
    private long _cacheEpoch;

    public void InvalidateReadCache()
    {
        Interlocked.Increment(ref _cacheEpoch);
        _readCache.Clear();
    }

    private Task<Result<T>> GetAsync<T>(string url, CancellationToken ct)
    {
        if (url.Contains("health", StringComparison.OrdinalIgnoreCase))
        {
            return SendAsync<T>(HttpMethod.Get, url, null, ct);
        }

        if (_readCache.TryGetValue(url, out var cached) &&
            cached.ExpiresUtc > DateTime.UtcNow &&
            cached.Result is Result<T> typedCached)
        {
            return Task.FromResult(typedCached);
        }

        var inFlight = (Task<Result<T>>)_inFlightGets.GetOrAdd(
            url,
            key => FetchAndCacheGetAsync<T>(key));

        return ct.CanBeCanceled ? inFlight.WaitAsync(ct) : inFlight;
    }

    private async Task<Result<T>> FetchAndCacheGetAsync<T>(string url)
    {
        var epoch = Interlocked.Read(ref _cacheEpoch);
        try
        {
            var res = await SendAsync<T>(HttpMethod.Get, url, null, CancellationToken.None);
            if (res.IsSuccess && Interlocked.Read(ref _cacheEpoch) == epoch)
            {
                _readCache[url] = (DateTime.UtcNow.Add(ReadCacheTtl), res);
            }
            return res;
        }
        finally
        {
            _inFlightGets.TryRemove(url, out _);
        }
    }

    private async Task<Result<T>> MutateAndInvalidateAsync<T>(HttpMethod method, string url, HttpContent? content, CancellationToken ct)
    {
        var res = await SendAsync<T>(method, url, content, ct);
        InvalidateReadCache();
        return res;
    }

    private Task<Result<TRes>> PostAsync<TReq, TRes>(string url, TReq body, CancellationToken ct)
        => MutateAndInvalidateAsync<TRes>(HttpMethod.Post, url, JsonContent.Create(body), ct);

    private Task<Result<TRes>> PutAsync<TReq, TRes>(string url, TReq body, CancellationToken ct)
        => MutateAndInvalidateAsync<TRes>(HttpMethod.Put, url, JsonContent.Create(body), ct);

    private Task<Result<T>> DeleteAsync<T>(string url, CancellationToken ct)
        => MutateAndInvalidateAsync<T>(HttpMethod.Delete, url, null, ct);

    private Task<Result<TRes>> PostEmptyAsync<TRes>(string url, CancellationToken ct)
        => MutateAndInvalidateAsync<TRes>(HttpMethod.Post, url, null, ct);

    private async Task<Result<T>> SendAsync<T>(HttpMethod method, string url, HttpContent? content, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(authSession.AccessToken))
            {
                return Result<T>.Unauthorized();
            }

            var client = httpClientFactory.CreateClient(AuthApiClient.ClientName);
            using var req = new HttpRequestMessage(method, url) { Content = content };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authSession.AccessToken);

            using var response = await client.SendAsync(req, ct);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return Result<T>.Unauthorized();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                return Result<T>.Forbidden();
            }

            if (response.Content.Headers.ContentLength == 0)
            {
                return Result<T>.SystemError($"Request failed ({(int)response.StatusCode}).");
            }

            try
            {
                var result = await response.Content.ReadFromJsonAsync<Result<T>>(ct);
                return result ?? Result<T>.SystemError($"Request failed ({(int)response.StatusCode}).");
            }
            catch (System.Text.Json.JsonException)
            {
                return Result<T>.SystemError($"Unexpected response from server ({(int)response.StatusCode}).");
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return Result<T>.SystemError("Unable to reach the server. Please try again.");
        }
    }
}
