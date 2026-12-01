using System.Net.Http.Headers;
using System.Net.Http.Json;
using WarehouseManagementSystem.Api.Features.Inbound;
using WarehouseManagementSystem.Api.Features.Inventory;
using WarehouseManagementSystem.Api.Features.MasterData;
using WarehouseManagementSystem.Api.Features.Warehouse;
using WareHouseManagementSystem.Database.Shared;

namespace WarehosueManagemenySystem.App.Services;

public class WmsApiClient(
    IHttpClientFactory httpClientFactory,
    AuthSessionService authSession)
{
    public async Task<Result<IReadOnlyList<WarehouseResponse>>> GetWarehousesAsync(CancellationToken cancellationToken = default)
        => await GetAsync<IReadOnlyList<WarehouseResponse>>("api/warehouses?isActive=true", cancellationToken);

    public async Task<Result<InventoryBalancePagedResponse>> GetBalancesAsync(int? warehouseId, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var url = warehouseId.HasValue
            ? $"api/inventory/balances?warehouseId={warehouseId.Value}&pageNumber=1&pageSize={pageSize}"
            : $"api/inventory/balances?pageNumber=1&pageSize={pageSize}";
        return await GetAsync<InventoryBalancePagedResponse>(url, cancellationToken);
    }

    public async Task<Result<IReadOnlyList<InventoryBatchResponse>>> GetExpiringBatchesAsync(DateOnly expiringBefore, CancellationToken cancellationToken = default)
        => await GetAsync<IReadOnlyList<InventoryBatchResponse>>($"api/inventory/batches?expiringBefore={expiringBefore:yyyy-MM-dd}", cancellationToken);

    public async Task<Result<StockMovementPagedResponse>> GetRecentMovementsAsync(int? warehouseId, int pageSize = 8, CancellationToken cancellationToken = default)
    {
        var url = warehouseId.HasValue
            ? $"api/inventory/movements?warehouseId={warehouseId.Value}&pageNumber=1&pageSize={pageSize}"
            : $"api/inventory/movements?pageNumber=1&pageSize={pageSize}";
        return await GetAsync<StockMovementPagedResponse>(url, cancellationToken);
    }

    public async Task<Result<PurchaseOrderPagedResponse>> GetPurchaseOrdersAsync(int? warehouseId, int? status = null, CancellationToken cancellationToken = default)
    {
        var url = $"api/purchase-orders?pageNumber=1&pageSize=20";
        if (warehouseId.HasValue)
        {
            url += $"&warehouseId={warehouseId.Value}";
        }
        if (status.HasValue)
        {
            url += $"&status={status.Value}";
        }
        return await GetAsync<PurchaseOrderPagedResponse>(url, cancellationToken);
    }

    public async Task<Result<GoodsReceiptPagedResponse>> GetGoodsReceiptsAsync(int? warehouseId, int? status = null, CancellationToken cancellationToken = default)
    {
        var url = $"api/goods-receipts?pageNumber=1&pageSize=20";
        if (warehouseId.HasValue)
        {
            url += $"&warehouseId={warehouseId.Value}";
        }
        if (status.HasValue)
        {
            url += $"&status={status.Value}";
        }
        return await GetAsync<GoodsReceiptPagedResponse>(url, cancellationToken);
    }

    public async Task<Result<ProductPagedResponse>> GetProductsAsync(int pageSize = 100, CancellationToken cancellationToken = default)
        => await GetAsync<ProductPagedResponse>($"api/products?pageNumber=1&pageSize={pageSize}", cancellationToken);

    public async Task<Result<ProductResponse>> LookupBarcodeAsync(string barcode, CancellationToken cancellationToken = default)
        => await GetAsync<ProductResponse>($"api/products/barcode/{Uri.EscapeDataString(barcode.Trim())}", cancellationToken);

    private async Task<Result<T>> GetAsync<T>(string url, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(authSession.AccessToken))
            {
                return Result<T>.Unauthorized();
            }

            var client = httpClientFactory.CreateClient(AuthApiClient.ClientName);
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authSession.AccessToken);

            var response = await client.SendAsync(req, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return response.StatusCode == System.Net.HttpStatusCode.Forbidden
                    ? Result<T>.Forbidden()
                    : Result<T>.SystemError($"Request failed ({(int)response.StatusCode}).");
            }

            var result = await response.Content.ReadFromJsonAsync<Result<T>>(cancellationToken);
            return result ?? Result<T>.SystemError("Empty response.");
        }
        catch (Exception ex)
        {
            return Result<T>.SystemError(ex.Message);
        }
    }
}
