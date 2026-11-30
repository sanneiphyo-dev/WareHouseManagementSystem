using Microsoft.EntityFrameworkCore;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Inventory;

public class InventoryService(
    AppDbContext db,
    ILogger<InventoryService> logger) : IInventoryService
{
    public async Task<Result<InventoryBalancePagedResponse>> GetBalancesAsync(
        int? warehouseId,
        int? productId,
        int? locationId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedPage = pageNumber < 1 ? 1 : pageNumber;
            var normalizedSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var query = db.TblInventoryBalances.AsNoTracking();

            if (warehouseId.HasValue)
            {
                query = query.Where(b => b.WarehouseId == warehouseId.Value);
            }

            if (productId.HasValue)
            {
                query = query.Where(b => b.ProductId == productId.Value);
            }

            if (locationId.HasValue)
            {
                query = query.Where(b => b.LocationId == locationId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(b => b.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .Select(b => new InventoryBalanceResponse
                {
                    Id = b.Id,
                    WarehouseId = b.WarehouseId,
                    LocationId = b.LocationId,
                    ProductId = b.ProductId,
                    BatchId = b.BatchId,
                    QtyOnHand = b.QtyOnHand,
                    QtyReserved = b.QtyReserved,
                    QtyAvailable = b.QtyOnHand - b.QtyReserved
                })
                .ToListAsync(cancellationToken);

            return Result<InventoryBalancePagedResponse>.Success(new InventoryBalancePagedResponse
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = normalizedPage,
                PageSize = normalizedSize
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetBalancesAsync => Unexpected error");
            return Result<InventoryBalancePagedResponse>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<InventoryBatchResponse>>> GetBatchesAsync(
        int? productId,
        DateOnly? expiringBefore,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblInventoryBatches.AsNoTracking();

            if (productId.HasValue)
            {
                query = query.Where(b => b.ProductId == productId.Value);
            }

            if (expiringBefore.HasValue)
            {
                query = query.Where(b => b.ExpiryDate != null && b.ExpiryDate <= expiringBefore.Value);
            }

            var items = await query
                .OrderBy(b => b.ExpiryDate)
                .ThenByDescending(b => b.Id)
                .Select(b => new InventoryBatchResponse
                {
                    Id = b.Id,
                    ProductId = b.ProductId,
                    BatchNumber = b.BatchNumber,
                    ManufactureDate = b.ManufactureDate,
                    ExpiryDate = b.ExpiryDate
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<InventoryBatchResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetBatchesAsync => Unexpected error");
            return Result<IReadOnlyList<InventoryBatchResponse>>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<InventorySerialResponse>>> GetSerialsAsync(
        int? warehouseId,
        int? productId,
        int? status,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblInventorySerials.AsNoTracking();

            if (warehouseId.HasValue)
            {
                query = query.Where(s => s.WarehouseId == warehouseId.Value);
            }

            if (productId.HasValue)
            {
                query = query.Where(s => s.ProductId == productId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            var items = await query
                .OrderByDescending(s => s.Id)
                .Select(s => new InventorySerialResponse
                {
                    Id = s.Id,
                    ProductId = s.ProductId,
                    SerialNumber = s.SerialNumber,
                    WarehouseId = s.WarehouseId,
                    LocationId = s.LocationId,
                    BatchId = s.BatchId,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<InventorySerialResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetSerialsAsync => Unexpected error");
            return Result<IReadOnlyList<InventorySerialResponse>>.SystemError();
        }
    }

    public async Task<Result<StockMovementPagedResponse>> GetMovementsAsync(
        int? warehouseId,
        int? productId,
        string? movementType,
        DateTime? fromDate,
        DateTime? toDate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedPage = pageNumber < 1 ? 1 : pageNumber;
            var normalizedSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var query = db.TblStockMovements.AsNoTracking();

            if (warehouseId.HasValue)
            {
                query = query.Where(m => m.WarehouseId == warehouseId.Value);
            }

            if (productId.HasValue)
            {
                query = query.Where(m => m.ProductId == productId.Value);
            }

            if (!string.IsNullOrWhiteSpace(movementType))
            {
                var type = movementType.Trim().ToUpperInvariant();
                query = query.Where(m => m.MovementType == type);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(m => m.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(m => m.CreatedAt <= toDate.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(m => m.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .Select(m => new StockMovementResponse
                {
                    Id = m.Id,
                    WarehouseId = m.WarehouseId,
                    ProductId = m.ProductId,
                    BatchId = m.BatchId,
                    FromLocationId = m.FromLocationId,
                    ToLocationId = m.ToLocationId,
                    MovementType = m.MovementType,
                    Quantity = m.Quantity,
                    ReferenceType = m.ReferenceType,
                    ReferenceId = m.ReferenceId,
                    CreatedBy = m.CreatedBy,
                    CreatedAt = m.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<StockMovementPagedResponse>.Success(new StockMovementPagedResponse
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = normalizedPage,
                PageSize = normalizedSize
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetMovementsAsync => Unexpected error");
            return Result<StockMovementPagedResponse>.SystemError();
        }
    }
}
