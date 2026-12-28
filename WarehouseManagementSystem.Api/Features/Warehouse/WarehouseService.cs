using Microsoft.EntityFrameworkCore;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Warehouse;

public class WarehouseService(
    AppDbContext db,
    ILogger<WarehouseService> logger) : IWarehouseService
{
    private static readonly HashSet<string> AllowedZoneTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "RECEIVING", "STORAGE", "COLD", "QUARANTINE", "SHIPPING"
    };

    public async Task<Result<IReadOnlyList<WarehouseResponse>>> GetWarehousesAsync(
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblWarehouses.AsNoTracking();
            if (isActive.HasValue)
            {
                query = query.Where(w => w.IsActive == isActive.Value);
            }

            var items = await query
                .OrderByDescending(w => w.Id)
                .Select(w => new WarehouseResponse
                {
                    Id = w.Id,
                    Code = w.Code,
                    Name = w.Name,
                    Address = w.Address,
                    IsActive = w.IsActive,
                    CreatedAt = w.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<WarehouseResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetWarehousesAsync => Unexpected error");
            return Result<IReadOnlyList<WarehouseResponse>>.SystemError();
        }
    }

    public async Task<Result<WarehouseResponse>> CreateWarehouseAsync(
        CreateWarehouseRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<WarehouseResponse>.ValidationError("Warehouse code and name are required.");
            }

            var code = request.Code.Trim().ToUpperInvariant();
            var exists = await db.TblWarehouses.AsNoTracking().AnyAsync(w => w.Code == code, cancellationToken);
            if (exists)
            {
                return Result<WarehouseResponse>.Conflict("Warehouse code already exists.");
            }

            var entity = new TblWarehouse
            {
                Code = code,
                Name = request.Name.Trim(),
                Address = request.Address?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.TblWarehouses.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<WarehouseResponse>.Success(ToWarehouseResponse(entity), "Warehouse created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateWarehouseAsync => Unexpected error");
            return Result<WarehouseResponse>.SystemError();
        }
    }

    public async Task<Result<WarehouseResponse>> UpdateWarehouseAsync(
        int id,
        UpdateWarehouseRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<WarehouseResponse>.ValidationError("Warehouse name is required.");
            }

            var entity = await db.TblWarehouses.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<WarehouseResponse>.NotFound("Warehouse not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim().ToUpperInvariant();
                if (!string.Equals(code, entity.Code, StringComparison.OrdinalIgnoreCase))
                {
                    var codeExists = await db.TblWarehouses.AsNoTracking()
                        .AnyAsync(w => w.Id != id && w.Code == code, cancellationToken);
                    if (codeExists)
                    {
                        return Result<WarehouseResponse>.Conflict("Warehouse code already exists.");
                    }

                    entity.Code = code;
                }
            }

            entity.Name = request.Name.Trim();
            entity.Address = request.Address?.Trim();
            entity.IsActive = request.IsActive;

            await db.SaveChangesAsync(cancellationToken);
            return Result<WarehouseResponse>.Success(ToWarehouseResponse(entity), "Warehouse updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateWarehouseAsync => Unexpected error for Id {Id}", id);
            return Result<WarehouseResponse>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<ZoneResponse>>> GetZonesAsync(
        int? warehouseId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblZones.AsNoTracking();
            if (warehouseId is > 0)
            {
                query = query.Where(z => z.WarehouseId == warehouseId.Value);
            }

            var items = await query
                .OrderByDescending(z => z.Id)
                .Select(z => new ZoneResponse
                {
                    Id = z.Id,
                    WarehouseId = z.WarehouseId,
                    Code = z.Code,
                    Name = z.Name,
                    ZoneType = z.ZoneType
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<ZoneResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetZonesAsync => Unexpected error for WarehouseId {WarehouseId}", warehouseId);
            return Result<IReadOnlyList<ZoneResponse>>.SystemError();
        }
    }

    public async Task<Result<ZoneResponse>> CreateZoneAsync(
        CreateZoneRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) ||
                string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.ZoneType))
            {
                return Result<ZoneResponse>.ValidationError("Zone code, name, and zone type are required.");
            }

            var zoneType = request.ZoneType.Trim().ToUpperInvariant();
            if (!AllowedZoneTypes.Contains(zoneType))
            {
                return Result<ZoneResponse>.ValidationError("ZoneType must be RECEIVING, STORAGE, COLD, QUARANTINE, or SHIPPING.");
            }

            var warehouseExists = await db.TblWarehouses.AsNoTracking()
                .AnyAsync(w => w.Id == request.WarehouseId, cancellationToken);
            if (!warehouseExists)
            {
                return Result<ZoneResponse>.NotFound("Warehouse not found.");
            }

            var code = request.Code.Trim().ToUpperInvariant();
            var exists = await db.TblZones.AsNoTracking()
                .AnyAsync(z => z.WarehouseId == request.WarehouseId && z.Code == code, cancellationToken);
            if (exists)
            {
                return Result<ZoneResponse>.Conflict("Zone code already exists in this warehouse.");
            }

            var entity = new TblZone
            {
                WarehouseId = request.WarehouseId,
                Code = code,
                Name = request.Name.Trim(),
                ZoneType = zoneType
            };

            db.TblZones.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<ZoneResponse>.Success(ToZoneResponse(entity), "Zone created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateZoneAsync => Unexpected error");
            return Result<ZoneResponse>.SystemError();
        }
    }

    public async Task<Result<ZoneResponse>> UpdateZoneAsync(
        int id,
        UpdateZoneRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.ZoneType))
            {
                return Result<ZoneResponse>.ValidationError("Zone name and zone type are required.");
            }

            var zoneType = request.ZoneType.Trim().ToUpperInvariant();
            if (!AllowedZoneTypes.Contains(zoneType))
            {
                return Result<ZoneResponse>.ValidationError("ZoneType must be RECEIVING, STORAGE, COLD, QUARANTINE, or SHIPPING.");
            }

            var entity = await db.TblZones.FirstOrDefaultAsync(z => z.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<ZoneResponse>.NotFound("Zone not found.");
            }

            var targetWarehouseId = request.WarehouseId is > 0 ? request.WarehouseId.Value : entity.WarehouseId;
            if (targetWarehouseId != entity.WarehouseId)
            {
                var whExists = await db.TblWarehouses.AsNoTracking()
                    .AnyAsync(w => w.Id == targetWarehouseId, cancellationToken);
                if (!whExists)
                {
                    return Result<ZoneResponse>.NotFound("Parent warehouse not found.");
                }

                entity.WarehouseId = targetWarehouseId;
            }

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim().ToUpperInvariant();
                var codeExists = await db.TblZones.AsNoTracking()
                    .AnyAsync(z => z.Id != id && z.WarehouseId == targetWarehouseId && z.Code == code, cancellationToken);
                if (codeExists)
                {
                    return Result<ZoneResponse>.Conflict("Zone code already exists in this warehouse.");
                }

                entity.Code = code;
            }

            entity.Name = request.Name.Trim();
            entity.ZoneType = zoneType;

            await db.SaveChangesAsync(cancellationToken);
            return Result<ZoneResponse>.Success(ToZoneResponse(entity), "Zone updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateZoneAsync => Unexpected error for Id {Id}", id);
            return Result<ZoneResponse>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<LocationResponse>>> GetLocationsAsync(
        int? warehouseId = null,
        int? zoneId = null,
        bool? isPickable = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblLocations.AsNoTracking();

            if (warehouseId is > 0)
            {
                query = query.Where(l => l.WarehouseId == warehouseId.Value);
            }

            if (zoneId.HasValue)
            {
                query = query.Where(l => l.ZoneId == zoneId.Value);
            }

            if (isPickable.HasValue)
            {
                query = query.Where(l => l.IsPickable == isPickable.Value);
            }

            var items = await query
                .OrderByDescending(l => l.Id)
                .Select(l => new LocationResponse
                {
                    Id = l.Id,
                    WarehouseId = l.WarehouseId,
                    ZoneId = l.ZoneId,
                    Code = l.Code,
                    Aisle = l.Aisle,
                    Rack = l.Rack,
                    ShelfLevel = l.ShelfLevel,
                    Bin = l.Bin,
                    MaxWeight = l.MaxWeight,
                    IsPickable = l.IsPickable,
                    IsActive = l.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<LocationResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetLocationsAsync => Unexpected error for WarehouseId {WarehouseId}", warehouseId);
            return Result<IReadOnlyList<LocationResponse>>.SystemError();
        }
    }

    public async Task<Result<LocationResponse>> CreateLocationAsync(
        CreateLocationRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code))
            {
                return Result<LocationResponse>.ValidationError("Location code is required.");
            }

            var zoneExists = await db.TblZones.AsNoTracking()
                .AnyAsync(z => z.Id == request.ZoneId && z.WarehouseId == request.WarehouseId, cancellationToken);
            if (!zoneExists)
            {
                return Result<LocationResponse>.NotFound("Zone not found in the specified warehouse.");
            }

            var code = request.Code.Trim().ToUpperInvariant();
            var exists = await db.TblLocations.AsNoTracking()
                .AnyAsync(l => l.WarehouseId == request.WarehouseId && l.Code == code, cancellationToken);
            if (exists)
            {
                return Result<LocationResponse>.Conflict("Location code already exists in this warehouse.");
            }

            var entity = new TblLocation
            {
                WarehouseId = request.WarehouseId,
                ZoneId = request.ZoneId,
                Code = code,
                Aisle = request.Aisle?.Trim(),
                Rack = request.Rack?.Trim(),
                ShelfLevel = request.ShelfLevel?.Trim(),
                Bin = request.Bin?.Trim(),
                MaxWeight = request.MaxWeight,
                IsPickable = request.IsPickable,
                IsActive = true
            };

            db.TblLocations.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<LocationResponse>.Success(ToLocationResponse(entity), "Location created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateLocationAsync => Unexpected error");
            return Result<LocationResponse>.SystemError();
        }
    }

    public async Task<Result<LocationResponse>> UpdateLocationAsync(
        int id,
        UpdateLocationRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await db.TblLocations.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<LocationResponse>.NotFound("Location not found.");
            }

            var targetWarehouseId = request.WarehouseId is > 0 ? request.WarehouseId.Value : entity.WarehouseId;
            var targetZoneId = request.ZoneId is > 0 ? request.ZoneId.Value : entity.ZoneId;
            if (targetWarehouseId != entity.WarehouseId || targetZoneId != entity.ZoneId)
            {
                var zoneValid = await db.TblZones.AsNoTracking()
                    .AnyAsync(z => z.Id == targetZoneId && z.WarehouseId == targetWarehouseId, cancellationToken);
                if (!zoneValid)
                {
                    return Result<LocationResponse>.ValidationError("Selected zone does not belong to the selected warehouse.");
                }

                entity.WarehouseId = targetWarehouseId;
                entity.ZoneId = targetZoneId;
            }

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim().ToUpperInvariant();
                var codeExists = await db.TblLocations.AsNoTracking()
                    .AnyAsync(l => l.Id != id && l.WarehouseId == targetWarehouseId && l.Code == code, cancellationToken);
                if (codeExists)
                {
                    return Result<LocationResponse>.Conflict("Bin code already exists in this warehouse.");
                }

                entity.Code = code;
            }

            entity.Aisle = request.Aisle?.Trim();
            entity.Rack = request.Rack?.Trim();
            entity.ShelfLevel = request.ShelfLevel?.Trim();
            entity.Bin = request.Bin?.Trim();
            entity.MaxWeight = request.MaxWeight;
            entity.IsPickable = request.IsPickable;
            entity.IsActive = request.IsActive;

            await db.SaveChangesAsync(cancellationToken);
            return Result<LocationResponse>.Success(ToLocationResponse(entity), "Location updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateLocationAsync => Unexpected error for Id {Id}", id);
            return Result<LocationResponse>.SystemError();
        }
    }

    private static WarehouseResponse ToWarehouseResponse(TblWarehouse w) => new()
    {
        Id = w.Id,
        Code = w.Code,
        Name = w.Name,
        Address = w.Address,
        IsActive = w.IsActive,
        CreatedAt = w.CreatedAt
    };

    private static ZoneResponse ToZoneResponse(TblZone z) => new()
    {
        Id = z.Id,
        WarehouseId = z.WarehouseId,
        Code = z.Code,
        Name = z.Name,
        ZoneType = z.ZoneType
    };

    private static LocationResponse ToLocationResponse(TblLocation l) => new()
    {
        Id = l.Id,
        WarehouseId = l.WarehouseId,
        ZoneId = l.ZoneId,
        Code = l.Code,
        Aisle = l.Aisle,
        Rack = l.Rack,
        ShelfLevel = l.ShelfLevel,
        Bin = l.Bin,
        MaxWeight = l.MaxWeight,
        IsPickable = l.IsPickable,
        IsActive = l.IsActive
    };
}
