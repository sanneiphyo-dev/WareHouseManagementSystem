using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Inventory;

public interface IInventoryService
{
    Task<Result<InventoryBalancePagedResponse>> GetBalancesAsync(
        int? warehouseId,
        int? productId,
        int? locationId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<InventoryBatchResponse>>> GetBatchesAsync(
        int? productId,
        DateOnly? expiringBefore,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<InventorySerialResponse>>> GetSerialsAsync(
        int? warehouseId,
        int? productId,
        int? status,
        CancellationToken cancellationToken = default);

    Task<Result<StockMovementPagedResponse>> GetMovementsAsync(
        int? warehouseId,
        int? productId,
        string? movementType,
        DateTime? fromDate,
        DateTime? toDate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
