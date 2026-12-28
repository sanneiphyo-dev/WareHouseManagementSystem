using Microsoft.EntityFrameworkCore;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Inbound;

public class InboundService(
    AppDbContext db,
    ILogger<InboundService> logger) : IInboundService
{
    public async Task<Result<PurchaseOrderPagedResponse>> GetPurchaseOrdersAsync(
        int? warehouseId,
        int? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedPage = pageNumber < 1 ? 1 : pageNumber;
            var normalizedSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var query = db.TblPurchaseOrders.AsNoTracking();
            if (warehouseId.HasValue)
            {
                query = query.Where(po => po.WarehouseId == warehouseId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(po => po.Status == status.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var orders = await query
                .OrderByDescending(po => po.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .Select(po => new PurchaseOrderResponse
                {
                    Id = po.Id,
                    PoNumber = po.PoNumber,
                    SupplierId = po.SupplierId,
                    WarehouseId = po.WarehouseId,
                    Status = po.Status,
                    ExpectedDate = po.ExpectedDate,
                    CreatedBy = po.CreatedBy,
                    CreatedAt = po.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<PurchaseOrderPagedResponse>.Success(new PurchaseOrderPagedResponse
            {
                Items = orders,
                TotalCount = totalCount,
                PageNumber = normalizedPage,
                PageSize = normalizedSize
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetPurchaseOrdersAsync => Unexpected error");
            return Result<PurchaseOrderPagedResponse>.SystemError();
        }
    }

    public async Task<Result<PurchaseOrderResponse>> GetPurchaseOrderByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var po = await db.TblPurchaseOrders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (po is null)
            {
                return Result<PurchaseOrderResponse>.NotFound("Purchase order not found.");
            }

            var items = await db.TblPurchaseOrderItems
                .AsNoTracking()
                .Where(i => i.PoId == id)
                .Select(i => new PurchaseOrderItemResponse
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    OrderedQty = i.OrderedQty,
                    ReceivedQty = i.ReceivedQty
                })
                .ToListAsync(cancellationToken);

            return Result<PurchaseOrderResponse>.Success(new PurchaseOrderResponse
            {
                Id = po.Id,
                PoNumber = po.PoNumber,
                SupplierId = po.SupplierId,
                WarehouseId = po.WarehouseId,
                Status = po.Status,
                ExpectedDate = po.ExpectedDate,
                CreatedBy = po.CreatedBy,
                CreatedAt = po.CreatedAt,
                Items = items
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetPurchaseOrderByIdAsync => Unexpected error for Id {Id}", id);
            return Result<PurchaseOrderResponse>.SystemError();
        }
    }

    public async Task<Result<PurchaseOrderResponse>> CreatePurchaseOrderAsync(
        int userId,
        CreatePurchaseOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (request.Items.Count == 0 || request.Items.Any(i => i.OrderedQty <= 0))
            {
                return Result<PurchaseOrderResponse>.ValidationError("At least one item with positive OrderedQty is required.");
            }

            var supplierExists = await db.TblSuppliers.AsNoTracking().AnyAsync(s => s.Id == request.SupplierId && s.IsActive, cancellationToken);
            if (!supplierExists)
            {
                return Result<PurchaseOrderResponse>.NotFound("Active supplier not found.");
            }

            var warehouseExists = await db.TblWarehouses.AsNoTracking().AnyAsync(w => w.Id == request.WarehouseId && w.IsActive, cancellationToken);
            if (!warehouseExists)
            {
                return Result<PurchaseOrderResponse>.NotFound("Active warehouse not found.");
            }

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var validProductCount = await db.TblProducts.AsNoTracking()
                .CountAsync(p => productIds.Contains(p.Id) && p.IsActive, cancellationToken);
            if (validProductCount != productIds.Count)
            {
                return Result<PurchaseOrderResponse>.ValidationError("One or more products are invalid or inactive.");
            }

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            var po = new TblPurchaseOrder
            {
                PoNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                SupplierId = request.SupplierId,
                WarehouseId = request.WarehouseId,
                Status = (int)EnumPurchaseOrderStatus.Draft,
                ExpectedDate = request.ExpectedDate,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            db.TblPurchaseOrders.Add(po);
            await db.SaveChangesAsync(cancellationToken);

            var poItems = request.Items.Select(i => new TblPurchaseOrderItem
            {
                PoId = po.Id,
                ProductId = i.ProductId,
                OrderedQty = i.OrderedQty,
                ReceivedQty = 0
            }).ToList();

            db.TblPurchaseOrderItems.AddRange(poItems);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetPurchaseOrderByIdAsync(po.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreatePurchaseOrderAsync => Unexpected error");
            return Result<PurchaseOrderResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> ApprovePurchaseOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var po = await db.TblPurchaseOrders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (po is null)
            {
                return Result<bool>.NotFound("Purchase order not found.");
            }

            if (po.Status != (int)EnumPurchaseOrderStatus.Draft)
            {
                return Result<bool>.ValidationError("Only DRAFT purchase orders can be approved.");
            }

            po.Status = (int)EnumPurchaseOrderStatus.Approved;
            await db.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Purchase order approved.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] ApprovePurchaseOrderAsync => Unexpected error for Id {Id}", id);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<bool>> CancelPurchaseOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var po = await db.TblPurchaseOrders.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (po is null)
            {
                return Result<bool>.NotFound("Purchase order not found.");
            }

            if (po.Status is not ((int)EnumPurchaseOrderStatus.Draft or (int)EnumPurchaseOrderStatus.Approved))
            {
                return Result<bool>.ValidationError("Only DRAFT or APPROVED purchase orders can be cancelled.");
            }

            po.Status = (int)EnumPurchaseOrderStatus.Cancelled;
            await db.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Purchase order cancelled.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CancelPurchaseOrderAsync => Unexpected error for Id {Id}", id);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<GoodsReceiptPagedResponse>> GetGoodsReceiptsAsync(
        int? warehouseId,
        int? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedPage = pageNumber < 1 ? 1 : pageNumber;
            var normalizedSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var query = db.TblGoodsReceipts.AsNoTracking();
            if (warehouseId.HasValue)
            {
                query = query.Where(g => g.WarehouseId == warehouseId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(g => g.Status == status.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(g => g.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .Select(g => new GoodsReceiptResponse
                {
                    Id = g.Id,
                    GrnNumber = g.GrnNumber,
                    PoId = g.PoId,
                    WarehouseId = g.WarehouseId,
                    Status = g.Status,
                    ReceivedBy = g.ReceivedBy,
                    ReceivedAt = g.ReceivedAt
                })
                .ToListAsync(cancellationToken);

            return Result<GoodsReceiptPagedResponse>.Success(new GoodsReceiptPagedResponse
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = normalizedPage,
                PageSize = normalizedSize
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetGoodsReceiptsAsync => Unexpected error");
            return Result<GoodsReceiptPagedResponse>.SystemError();
        }
    }

    public async Task<Result<GoodsReceiptResponse>> GetGoodsReceiptByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var grn = await db.TblGoodsReceipts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (grn is null)
            {
                return Result<GoodsReceiptResponse>.NotFound("Goods receipt not found.");
            }

            var items = await db.TblGoodsReceiptItems
                .AsNoTracking()
                .Where(i => i.GrnId == id)
                .Select(i => new GoodsReceiptItemResponse
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    BatchId = i.BatchId,
                    ReceivedQty = i.ReceivedQty,
                    DamagedQty = i.DamagedQty,
                    DestinationLocationId = i.DestinationLocationId
                })
                .ToListAsync(cancellationToken);

            return Result<GoodsReceiptResponse>.Success(new GoodsReceiptResponse
            {
                Id = grn.Id,
                GrnNumber = grn.GrnNumber,
                PoId = grn.PoId,
                WarehouseId = grn.WarehouseId,
                Status = grn.Status,
                ReceivedBy = grn.ReceivedBy,
                ReceivedAt = grn.ReceivedAt,
                Items = items
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetGoodsReceiptByIdAsync => Unexpected error for Id {Id}", id);
            return Result<GoodsReceiptResponse>.SystemError();
        }
    }

    public async Task<Result<GoodsReceiptResponse>> CreateGoodsReceiptAsync(
        int userId,
        CreateGoodsReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (request.Items.Count == 0 || request.Items.Any(i => i.ReceivedQty < 0 || i.DamagedQty < 0 || (i.ReceivedQty == 0 && i.DamagedQty == 0)))
            {
                return Result<GoodsReceiptResponse>.ValidationError("At least one item with valid ReceivedQty/DamagedQty is required.");
            }

            var warehouseExists = await db.TblWarehouses.AsNoTracking()
                .AnyAsync(w => w.Id == request.WarehouseId && w.IsActive, cancellationToken);
            if (!warehouseExists)
            {
                return Result<GoodsReceiptResponse>.NotFound("Active warehouse not found.");
            }

            if (request.PoId.HasValue)
            {
                var po = await db.TblPurchaseOrders.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == request.PoId.Value, cancellationToken);
                if (po is null)
                {
                    return Result<GoodsReceiptResponse>.NotFound("Purchase order not found.");
                }

                if (po.Status is not ((int)EnumPurchaseOrderStatus.Approved or (int)EnumPurchaseOrderStatus.Partial))
                {
                    return Result<GoodsReceiptResponse>.ValidationError("Purchase order must be APPROVED or PARTIAL to receive goods.");
                }
            }

            var locationIds = request.Items.Select(i => i.DestinationLocationId).Distinct().ToList();
            var validLocCount = await db.TblLocations.AsNoTracking()
                .CountAsync(l => locationIds.Contains(l.Id) && l.WarehouseId == request.WarehouseId && l.IsActive, cancellationToken);
            if (validLocCount != locationIds.Count)
            {
                return Result<GoodsReceiptResponse>.ValidationError("One or more destination locations are invalid or inactive for this warehouse.");
            }

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await db.TblProducts.AsNoTracking()
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            if (products.Count != productIds.Count)
            {
                return Result<GoodsReceiptResponse>.ValidationError("One or more products are invalid or inactive.");
            }

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            var grn = new TblGoodsReceipt
            {
                GrnNumber = $"GRN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                PoId = request.PoId,
                WarehouseId = request.WarehouseId,
                Status = (int)EnumGoodsReceiptStatus.Draft,
                ReceivedBy = userId,
                ReceivedAt = DateTime.UtcNow
            };

            db.TblGoodsReceipts.Add(grn);
            await db.SaveChangesAsync(cancellationToken);

            foreach (var item in request.Items)
            {
                var product = products[item.ProductId];
                int? batchId = null;

                if (string.Equals(product.TrackingType, "BATCH", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(item.BatchNumber))
                    {
                        return Result<GoodsReceiptResponse>.ValidationError($"BatchNumber is required for batch-tracked product {product.Sku}.");
                    }

                    var batchNumber = item.BatchNumber.Trim().ToUpperInvariant();
                    var existingBatch = await db.TblInventoryBatches
                        .FirstOrDefaultAsync(b => b.ProductId == item.ProductId && b.BatchNumber == batchNumber, cancellationToken);

                    if (existingBatch is null)
                    {
                        existingBatch = new TblInventoryBatch
                        {
                            ProductId = item.ProductId,
                            BatchNumber = batchNumber,
                            ManufactureDate = item.ManufactureDate,
                            ExpiryDate = item.ExpiryDate
                        };
                        db.TblInventoryBatches.Add(existingBatch);
                        await db.SaveChangesAsync(cancellationToken);
                    }

                    batchId = existingBatch.Id;
                }

                db.TblGoodsReceiptItems.Add(new TblGoodsReceiptItem
                {
                    GrnId = grn.Id,
                    ProductId = item.ProductId,
                    BatchId = batchId,
                    ReceivedQty = item.ReceivedQty,
                    DamagedQty = item.DamagedQty,
                    DestinationLocationId = item.DestinationLocationId
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return await GetGoodsReceiptByIdAsync(grn.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateGoodsReceiptAsync => Unexpected error");
            return Result<GoodsReceiptResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> CompleteGoodsReceiptAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            var grn = await db.TblGoodsReceipts.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
            if (grn is null)
            {
                return Result<bool>.NotFound("Goods receipt not found.");
            }

            if (grn.Status != (int)EnumGoodsReceiptStatus.Draft)
            {
                return Result<bool>.ValidationError("Only DRAFT goods receipts can be completed.");
            }

            var grnItems = await db.TblGoodsReceiptItems
                .Where(i => i.GrnId == id)
                .ToListAsync(cancellationToken);

            foreach (var item in grnItems)
            {
                if (item.ReceivedQty <= 0)
                {
                    continue;
                }

                var balance = await db.TblInventoryBalances.FirstOrDefaultAsync(
                    b => b.WarehouseId == grn.WarehouseId &&
                         b.LocationId == item.DestinationLocationId &&
                         b.ProductId == item.ProductId &&
                         b.BatchId == item.BatchId,
                    cancellationToken);

                if (balance is null)
                {
                    db.TblInventoryBalances.Add(new TblInventoryBalance
                    {
                        WarehouseId = grn.WarehouseId,
                        LocationId = item.DestinationLocationId,
                        ProductId = item.ProductId,
                        BatchId = item.BatchId,
                        QtyOnHand = item.ReceivedQty,
                        QtyReserved = 0
                    });
                }
                else
                {
                    balance.QtyOnHand += item.ReceivedQty;
                }

                db.TblStockMovements.Add(new TblStockMovement
                {
                    WarehouseId = grn.WarehouseId,
                    ProductId = item.ProductId,
                    BatchId = item.BatchId,
                    FromLocationId = null,
                    ToLocationId = item.DestinationLocationId,
                    MovementType = "IN",
                    Quantity = item.ReceivedQty,
                    ReferenceType = "GRN",
                    ReferenceId = grn.Id,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (grn.PoId.HasValue)
            {
                var po = await db.TblPurchaseOrders.FirstOrDefaultAsync(p => p.Id == grn.PoId.Value, cancellationToken);
                if (po is not null)
                {
                    var poItems = await db.TblPurchaseOrderItems
                        .Where(i => i.PoId == po.Id)
                        .ToListAsync(cancellationToken);

                    foreach (var grnItem in grnItems)
                    {
                        var poItem = poItems.FirstOrDefault(p => p.ProductId == grnItem.ProductId);
                        if (poItem is not null)
                        {
                            poItem.ReceivedQty += grnItem.ReceivedQty;
                        }
                    }

                    var allReceived = poItems.All(p => p.ReceivedQty >= p.OrderedQty);
                    po.Status = allReceived
                        ? (int)EnumPurchaseOrderStatus.Completed
                        : (int)EnumPurchaseOrderStatus.Partial;
                }
            }

            grn.Status = (int)EnumGoodsReceiptStatus.Completed;
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<bool>.Success(true, "Goods receipt completed and stock updated.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CompleteGoodsReceiptAsync => Unexpected error for Id {Id}", id);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<PurchaseOrderResponse>> UpdatePurchaseOrderAsync(
        int id,
        UpdatePurchaseOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await db.TblPurchaseOrders.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<PurchaseOrderResponse>.NotFound("Purchase order not found.");
            }

            if (request.SupplierId <= 0 || request.WarehouseId <= 0)
            {
                return Result<PurchaseOrderResponse>.ValidationError("Supplier and warehouse are required.");
            }

            if (!string.IsNullOrWhiteSpace(request.PoNumber))
            {
                var poNum = request.PoNumber.Trim().ToUpperInvariant();
                if (!string.Equals(poNum, entity.PoNumber, StringComparison.OrdinalIgnoreCase))
                {
                    var dup = await db.TblPurchaseOrders.AsNoTracking().AnyAsync(p => p.Id != id && p.PoNumber == poNum, cancellationToken);
                    if (dup)
                    {
                        return Result<PurchaseOrderResponse>.Conflict("PO Number already exists.");
                    }

                    entity.PoNumber = poNum;
                }
            }

            entity.SupplierId = request.SupplierId;
            entity.WarehouseId = request.WarehouseId;
            entity.ExpectedDate = request.ExpectedDate;
            if (request.Status is > 0)
            {
                entity.Status = request.Status.Value;
            }

            if (request.Items.Count > 0)
            {
                var existingItems = await db.TblPurchaseOrderItems.Where(i => i.PoId == id).ToListAsync(cancellationToken);
                db.TblPurchaseOrderItems.RemoveRange(existingItems);
                foreach (var item in request.Items.Where(i => i.ProductId > 0 && i.OrderedQty > 0))
                {
                    db.TblPurchaseOrderItems.Add(new TblPurchaseOrderItem
                    {
                        PoId = id,
                        ProductId = item.ProductId,
                        OrderedQty = item.OrderedQty,
                        ReceivedQty = 0
                    });
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            return await GetPurchaseOrderByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdatePurchaseOrderAsync => Unexpected error for Id {Id}", id);
            return Result<PurchaseOrderResponse>.SystemError();
        }
    }

    public async Task<Result<GoodsReceiptResponse>> UpdateGoodsReceiptAsync(
        int id,
        UpdateGoodsReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await db.TblGoodsReceipts.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<GoodsReceiptResponse>.NotFound("Goods receipt not found.");
            }

            if (request.WarehouseId <= 0)
            {
                return Result<GoodsReceiptResponse>.ValidationError("Warehouse is required.");
            }

            if (!string.IsNullOrWhiteSpace(request.GrnNumber))
            {
                var grnNum = request.GrnNumber.Trim().ToUpperInvariant();
                if (!string.Equals(grnNum, entity.GrnNumber, StringComparison.OrdinalIgnoreCase))
                {
                    var dup = await db.TblGoodsReceipts.AsNoTracking().AnyAsync(g => g.Id != id && g.GrnNumber == grnNum, cancellationToken);
                    if (dup)
                    {
                        return Result<GoodsReceiptResponse>.Conflict("GRN Number already exists.");
                    }

                    entity.GrnNumber = grnNum;
                }
            }

            entity.WarehouseId = request.WarehouseId;
            entity.PoId = request.PoId is > 0 ? request.PoId : null;
            if (request.ReceivedAt.HasValue)
            {
                entity.ReceivedAt = request.ReceivedAt.Value;
            }
            if (request.Status is > 0)
            {
                entity.Status = request.Status.Value;
            }

            if (request.Items.Count > 0)
            {
                var existingItems = await db.TblGoodsReceiptItems.Where(i => i.GrnId == id).ToListAsync(cancellationToken);
                db.TblGoodsReceiptItems.RemoveRange(existingItems);
                foreach (var item in request.Items.Where(i => i.ProductId > 0 && i.ReceivedQty > 0))
                {
                    db.TblGoodsReceiptItems.Add(new TblGoodsReceiptItem
                    {
                        GrnId = id,
                        ProductId = item.ProductId,
                        ReceivedQty = item.ReceivedQty,
                        DamagedQty = item.DamagedQty < 0 ? 0 : item.DamagedQty,
                        DestinationLocationId = item.DestinationLocationId
                    });
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            return await GetGoodsReceiptByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateGoodsReceiptAsync => Unexpected error for Id {Id}", id);
            return Result<GoodsReceiptResponse>.SystemError();
        }
    }
}
