using Microsoft.EntityFrameworkCore;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.MasterData;

public class MasterDataService(
    AppDbContext db,
    ILogger<MasterDataService> logger) : IMasterDataService
{
    private static readonly HashSet<string> AllowedTrackingTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "NONE", "BATCH", "SERIAL"
    };

    public async Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await db.TblCategories
                .AsNoTracking()
                .OrderByDescending(c => c.Id)
                .Select(c => new CategoryResponse { Id = c.Id, ParentId = c.ParentId, Name = c.Name })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CategoryResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetCategoriesAsync => Unexpected error");
            return Result<IReadOnlyList<CategoryResponse>>.SystemError();
        }
    }

    public async Task<Result<CategoryResponse>> CreateCategoryAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CategoryResponse>.ValidationError("Category name is required.");
            }

            if (request.ParentId.HasValue)
            {
                var parentExists = await db.TblCategories.AsNoTracking()
                    .AnyAsync(c => c.Id == request.ParentId.Value, cancellationToken);
                if (!parentExists)
                {
                    return Result<CategoryResponse>.NotFound("Parent category not found.");
                }
            }

            var entity = new TblCategory
            {
                ParentId = request.ParentId,
                Name = request.Name.Trim()
            };

            db.TblCategories.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<CategoryResponse>.Success(
                new CategoryResponse { Id = entity.Id, ParentId = entity.ParentId, Name = entity.Name },
                "Category created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateCategoryAsync => Unexpected error");
            return Result<CategoryResponse>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<UomResponse>>> GetUomsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await db.TblUnitsOfMeasures
                .AsNoTracking()
                .OrderBy(u => u.Code)
                .Select(u => new UomResponse { Id = u.Id, Code = u.Code, Name = u.Name })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<UomResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetUomsAsync => Unexpected error");
            return Result<IReadOnlyList<UomResponse>>.SystemError();
        }
    }

    public async Task<Result<UomResponse>> CreateUomAsync(
        CreateUomRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<UomResponse>.ValidationError("UOM code and name are required.");
            }

            var code = request.Code.Trim().ToLowerInvariant();
            var exists = await db.TblUnitsOfMeasures.AsNoTracking().AnyAsync(u => u.Code == code, cancellationToken);
            if (exists)
            {
                return Result<UomResponse>.Conflict("UOM code already exists.");
            }

            var entity = new TblUnitsOfMeasure { Code = code, Name = request.Name.Trim() };
            db.TblUnitsOfMeasures.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<UomResponse>.Success(
                new UomResponse { Id = entity.Id, Code = entity.Code, Name = entity.Name },
                "UOM created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateUomAsync => Unexpected error");
            return Result<UomResponse>.SystemError();
        }
    }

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

            var trackingType = request.TrackingType.Trim().ToUpperInvariant();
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

            if (request.CategoryId.HasValue)
            {
                var catExists = await db.TblCategories.AsNoTracking().AnyAsync(c => c.Id == request.CategoryId.Value, cancellationToken);
                if (!catExists)
                {
                    return Result<ProductResponse>.NotFound("Category not found.");
                }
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

            var trackingType = request.TrackingType.Trim().ToUpperInvariant();
            if (!AllowedTrackingTypes.Contains(trackingType))
            {
                return Result<ProductResponse>.ValidationError("TrackingType must be NONE, BATCH, or SERIAL.");
            }

            var entity = await db.TblProducts.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<ProductResponse>.NotFound("Product not found.");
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

    public async Task<Result<IReadOnlyList<SupplierResponse>>> GetSuppliersAsync(
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblSuppliers.AsNoTracking();
            if (isActive.HasValue)
            {
                query = query.Where(s => s.IsActive == isActive.Value);
            }

            var items = await query
                .OrderByDescending(s => s.Id)
                .Select(s => new SupplierResponse
                {
                    Id = s.Id,
                    Code = s.Code,
                    Name = s.Name,
                    Phone = s.Phone,
                    Email = s.Email,
                    Address = s.Address,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<SupplierResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetSuppliersAsync => Unexpected error");
            return Result<IReadOnlyList<SupplierResponse>>.SystemError();
        }
    }

    public async Task<Result<SupplierResponse>> CreateSupplierAsync(
        CreateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<SupplierResponse>.ValidationError("Supplier code and name are required.");
            }

            var code = request.Code.Trim().ToUpperInvariant();
            var exists = await db.TblSuppliers.AsNoTracking().AnyAsync(s => s.Code == code, cancellationToken);
            if (exists)
            {
                return Result<SupplierResponse>.Conflict("Supplier code already exists.");
            }

            var entity = new TblSupplier
            {
                Code = code,
                Name = request.Name.Trim(),
                Phone = request.Phone?.Trim(),
                Email = request.Email?.Trim(),
                Address = request.Address?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.TblSuppliers.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<SupplierResponse>.Success(ToSupplierResponse(entity), "Supplier created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateSupplierAsync => Unexpected error");
            return Result<SupplierResponse>.SystemError();
        }
    }

    public async Task<Result<SupplierResponse>> UpdateSupplierAsync(
        int id,
        UpdateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<SupplierResponse>.ValidationError("Supplier name is required.");
            }

            var entity = await db.TblSuppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<SupplierResponse>.NotFound("Supplier not found.");
            }

            entity.Name = request.Name.Trim();
            entity.Phone = request.Phone?.Trim();
            entity.Email = request.Email?.Trim();
            entity.Address = request.Address?.Trim();
            entity.IsActive = request.IsActive;

            await db.SaveChangesAsync(cancellationToken);
            return Result<SupplierResponse>.Success(ToSupplierResponse(entity), "Supplier updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateSupplierAsync => Unexpected error for Id {Id}", id);
            return Result<SupplierResponse>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<CustomerResponse>>> GetCustomersAsync(
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblCustomers.AsNoTracking();
            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            var items = await query
                .OrderByDescending(c => c.Id)
                .Select(c => new CustomerResponse
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email,
                    ShippingAddress = c.ShippingAddress,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CustomerResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetCustomersAsync => Unexpected error");
            return Result<IReadOnlyList<CustomerResponse>>.SystemError();
        }
    }

    public async Task<Result<CustomerResponse>> CreateCustomerAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CustomerResponse>.ValidationError("Customer code and name are required.");
            }

            var code = request.Code.Trim().ToUpperInvariant();
            var exists = await db.TblCustomers.AsNoTracking().AnyAsync(c => c.Code == code, cancellationToken);
            if (exists)
            {
                return Result<CustomerResponse>.Conflict("Customer code already exists.");
            }

            var entity = new TblCustomer
            {
                Code = code,
                Name = request.Name.Trim(),
                Phone = request.Phone?.Trim(),
                Email = request.Email?.Trim(),
                ShippingAddress = request.ShippingAddress?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.TblCustomers.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<CustomerResponse>.Success(ToCustomerResponse(entity), "Customer created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateCustomerAsync => Unexpected error");
            return Result<CustomerResponse>.SystemError();
        }
    }

    public async Task<Result<CustomerResponse>> UpdateCustomerAsync(
        int id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CustomerResponse>.ValidationError("Customer name is required.");
            }

            var entity = await db.TblCustomers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<CustomerResponse>.NotFound("Customer not found.");
            }

            entity.Name = request.Name.Trim();
            entity.Phone = request.Phone?.Trim();
            entity.Email = request.Email?.Trim();
            entity.ShippingAddress = request.ShippingAddress?.Trim();
            entity.IsActive = request.IsActive;

            await db.SaveChangesAsync(cancellationToken);
            return Result<CustomerResponse>.Success(ToCustomerResponse(entity), "Customer updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateCustomerAsync => Unexpected error for Id {Id}", id);
            return Result<CustomerResponse>.SystemError();
        }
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

    private static SupplierResponse ToSupplierResponse(TblSupplier s) => new()
    {
        Id = s.Id,
        Code = s.Code,
        Name = s.Name,
        Phone = s.Phone,
        Email = s.Email,
        Address = s.Address,
        IsActive = s.IsActive,
        CreatedAt = s.CreatedAt
    };

    private static CustomerResponse ToCustomerResponse(TblCustomer c) => new()
    {
        Id = c.Id,
        Code = c.Code,
        Name = c.Name,
        Phone = c.Phone,
        Email = c.Email,
        ShippingAddress = c.ShippingAddress,
        IsActive = c.IsActive,
        CreatedAt = c.CreatedAt
    };
}
