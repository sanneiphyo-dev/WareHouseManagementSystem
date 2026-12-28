using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Product;

public class ProductService(
    AppDbContext db,
    ILogger<ProductService> logger) : IProductService
{
    private static readonly HashSet<string> AllowedTrackingTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "NONE", "BATCH", "SERIAL"
    };

    public async Task<Result<ProductPagedResponse>> GetProductsAsync(
        int pageNumber,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedPage = pageNumber < 1 ? 1 : pageNumber;
            var normalizedSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var query = db.TblProducts.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p =>
                    p.Sku.Contains(term) ||
                    p.Name.Contains(term) ||
                    (p.Barcode != null && p.Barcode.Contains(term)));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(p => p.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Barcode = p.Barcode,
                    Name = p.Name,
                    CategoryId = p.CategoryId,
                    BaseUomId = p.BaseUomId,
                    TrackingType = p.TrackingType,
                    ReorderLevel = p.ReorderLevel,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<ProductPagedResponse>.Success(new ProductPagedResponse
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = normalizedPage,
                PageSize = normalizedSize
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetProductsAsync => Unexpected error");
            return Result<ProductPagedResponse>.SystemError();
        }
    }

    public async Task<Result<ProductResponse>> GetProductByBarcodeAsync(
        string barcode,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return Result<ProductResponse>.ValidationError("Barcode is required.");
            }

            var entity = await db.TblProducts
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == barcode.Trim() && p.IsActive, cancellationToken);

            if (entity is null)
            {
                return Result<ProductResponse>.NotFound("Product not found for this barcode.");
            }

            return Result<ProductResponse>.Success(ToProductResponse(entity));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetProductByBarcodeAsync => Unexpected error");
            return Result<ProductResponse>.SystemError();
        }
    }

    public async Task<Result<ProductResponse>> CreateProductAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Sku) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<ProductResponse>.ValidationError("SKU and product name are required.");
            }

            var trackingType = (request.TrackingType ?? string.Empty).Trim().ToUpperInvariant();
            if (!AllowedTrackingTypes.Contains(trackingType))
            {
                return Result<ProductResponse>.ValidationError("TrackingType must be NONE, BATCH, or SERIAL.");
            }

            var sku = request.Sku.Trim().ToUpperInvariant();
            var skuExists = await db.TblProducts.AsNoTracking().AnyAsync(p => p.Sku == sku, cancellationToken);
            if (skuExists)
            {
                return Result<ProductResponse>.Conflict("Product SKU already exists.");
            }

            var uomExists = await db.TblUnitsOfMeasures.AsNoTracking().AnyAsync(u => u.Id == request.BaseUomId, cancellationToken);
            if (!uomExists)
            {
                return Result<ProductResponse>.NotFound("Base UOM not found.");
            }

            var categoryError = await ValidateCategoryAsync(request.CategoryId, cancellationToken);
            if (categoryError is not null)
            {
                return categoryError;
            }

            var entity = new TblProduct
            {
                Sku = sku,
                Barcode = request.Barcode?.Trim(),
                Name = request.Name.Trim(),
                CategoryId = request.CategoryId,
                BaseUomId = request.BaseUomId,
                TrackingType = trackingType,
                ReorderLevel = request.ReorderLevel < 0 ? 0 : request.ReorderLevel,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.TblProducts.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<ProductResponse>.Success(ToProductResponse(entity), "Product created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateProductAsync => Unexpected error");
            return Result<ProductResponse>.SystemError();
        }
    }

    public async Task<Result<ProductResponse>> UpdateProductAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<ProductResponse>.ValidationError("Product name is required.");
            }

            var trackingType = (request.TrackingType ?? string.Empty).Trim().ToUpperInvariant();
            if (!AllowedTrackingTypes.Contains(trackingType))
            {
                return Result<ProductResponse>.ValidationError("TrackingType must be NONE, BATCH, or SERIAL.");
            }

            var categoryError = await ValidateCategoryAsync(request.CategoryId, cancellationToken);
            if (categoryError is not null)
            {
                return categoryError;
            }

            var entity = await db.TblProducts.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<ProductResponse>.NotFound("Product not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.Sku))
            {
                var sku = request.Sku.Trim().ToUpperInvariant();
                if (!string.Equals(sku, entity.Sku, StringComparison.OrdinalIgnoreCase))
                {
                    var skuExists = await db.TblProducts.AsNoTracking().AnyAsync(p => p.Id != id && p.Sku == sku, cancellationToken);
                    if (skuExists)
                    {
                        return Result<ProductResponse>.Conflict("Product SKU already exists.");
                    }

                    entity.Sku = sku;
                }
            }

            if (request.BaseUomId is > 0 && request.BaseUomId.Value != entity.BaseUomId)
            {
                var uomExists = await db.TblUnitsOfMeasures.AsNoTracking().AnyAsync(u => u.Id == request.BaseUomId.Value, cancellationToken);
                if (!uomExists)
                {
                    return Result<ProductResponse>.NotFound("Base UOM not found.");
                }

                entity.BaseUomId = request.BaseUomId.Value;
            }

            entity.Barcode = request.Barcode?.Trim();
            entity.Name = request.Name.Trim();
            entity.CategoryId = request.CategoryId;
            entity.TrackingType = trackingType;
            entity.ReorderLevel = request.ReorderLevel < 0 ? 0 : request.ReorderLevel;
            entity.IsActive = request.IsActive;

            await db.SaveChangesAsync(cancellationToken);
            return Result<ProductResponse>.Success(ToProductResponse(entity), "Product updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateProductAsync => Unexpected error for Id {Id}", id);
            return Result<ProductResponse>.SystemError();
        }
    }

    public async Task<Result<UomConversionResponse>> AddUomConversionAsync(
        int productId,
        CreateUomConversionRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (request.ConversionFactor <= 0)
            {
                return Result<UomConversionResponse>.ValidationError("ConversionFactor must be greater than zero.");
            }

            var productExists = await db.TblProducts.AsNoTracking().AnyAsync(p => p.Id == productId, cancellationToken);
            if (!productExists)
            {
                return Result<UomConversionResponse>.NotFound("Product not found.");
            }

            var fromExists = await db.TblUnitsOfMeasures.AsNoTracking().AnyAsync(u => u.Id == request.FromUomId, cancellationToken);
            var toExists = await db.TblUnitsOfMeasures.AsNoTracking().AnyAsync(u => u.Id == request.ToUomId, cancellationToken);
            if (!fromExists || !toExists)
            {
                return Result<UomConversionResponse>.NotFound("Source or target UOM not found.");
            }

            var entity = new TblUomConversion
            {
                ProductId = productId,
                FromUomId = request.FromUomId,
                ToUomId = request.ToUomId,
                ConversionFactor = request.ConversionFactor
            };

            db.TblUomConversions.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<UomConversionResponse>.Success(new UomConversionResponse
            {
                Id = entity.Id,
                ProductId = entity.ProductId,
                FromUomId = entity.FromUomId,
                ToUomId = entity.ToUomId,
                ConversionFactor = entity.ConversionFactor
            }, "UOM conversion added.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] AddUomConversionAsync => Unexpected error for ProductId {ProductId}", productId);
            return Result<UomConversionResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await db.TblProducts.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<bool>.NotFound("Product not found.");
            }

            var hasStock = await db.TblInventoryBalances.AsNoTracking()
                .AnyAsync(b => b.ProductId == id && b.QtyOnHand > 0, cancellationToken);
            if (hasStock)
            {
                return Result<bool>.Conflict("Cannot delete product with active inventory balances.");
            }

            var inPo = await db.TblPurchaseOrderItems.AsNoTracking()
                .AnyAsync(i => i.ProductId == id, cancellationToken);
            if (inPo)
            {
                return Result<bool>.Conflict("Cannot delete product referenced in purchase orders.");
            }

            db.TblProducts.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true, "Product deleted.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] DeleteProductAsync => Unexpected error for Id {Id}", id);
            return Result<bool>.SystemError();
        }
    }

    private async Task<Result<ProductResponse>?> ValidateCategoryAsync(int? categoryId, CancellationToken cancellationToken)
    {
        if (!categoryId.HasValue || categoryId.Value <= 0)
        {
            return Result<ProductResponse>.ValidationError("Product category is required.");
        }

        var exists = await db.TblCategories.AsNoTracking()
            .AnyAsync(c => c.Id == categoryId.Value, cancellationToken);
        return exists ? null : Result<ProductResponse>.NotFound("Category not found.");
    }

    private static ProductResponse ToProductResponse(TblProduct p) => new()
    {
        Id = p.Id,
        Sku = p.Sku,
        Barcode = p.Barcode,
        Name = p.Name,
        CategoryId = p.CategoryId,
        BaseUomId = p.BaseUomId,
        TrackingType = p.TrackingType,
        ReorderLevel = p.ReorderLevel,
        IsActive = p.IsActive,
        CreatedAt = p.CreatedAt
    };
}
