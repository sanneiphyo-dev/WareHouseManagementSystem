using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Supplier;

public class SupplierService(
    AppDbContext db,
    ILogger<SupplierService> logger) : ISupplierService
{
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

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim().ToUpperInvariant();
                if (!string.Equals(code, entity.Code, StringComparison.OrdinalIgnoreCase))
                {
                    var codeExists = await db.TblSuppliers.AsNoTracking().AnyAsync(s => s.Id != id && s.Code == code, cancellationToken);
                    if (codeExists)
                    {
                        return Result<SupplierResponse>.Conflict("Supplier code already exists.");
                    }

                    entity.Code = code;
                }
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
}
