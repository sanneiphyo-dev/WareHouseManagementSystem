using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Warehouse;

[Authorize]
[Route("api")]
[ApiController]
public class WarehouseController(IWarehouseService warehouseService, AppDbContext db) : ControllerBase
{
    [HasPermission("warehouse:view")]
    [HttpGet("warehouses")]
    public async Task<ActionResult<Result<IReadOnlyList<WarehouseResponse>>>> GetWarehouses(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var result = await warehouseService.GetWarehousesAsync(isActive, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("warehouse:manage")]
    [HttpPost("warehouses")]
    public async Task<ActionResult<Result<WarehouseResponse>>> CreateWarehouse(
        [FromBody] CreateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await warehouseService.CreateWarehouseAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("warehouse:manage")]
    [HttpPut("warehouses/{id:int}")]
    public async Task<ActionResult<Result<WarehouseResponse>>> UpdateWarehouse(
        int id,
        [FromBody] UpdateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await warehouseService.UpdateWarehouseAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("warehouse:view")]
    [HttpGet("zones")]
    public async Task<ActionResult<Result<IReadOnlyList<ZoneResponse>>>> GetZones(
        [FromQuery] int? warehouseId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await warehouseService.GetZonesAsync(warehouseId, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("warehouse:manage")]
    [HttpPost("zones")]
    public async Task<ActionResult<Result<ZoneResponse>>> CreateZone(
        [FromBody] CreateZoneRequest request,
        CancellationToken cancellationToken)
    {
        var result = await warehouseService.CreateZoneAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("warehouse:manage")]
    [HttpPut("zones/{id:int}")]
    public async Task<ActionResult<Result<ZoneResponse>>> UpdateZone(
        int id,
        [FromBody] UpdateZoneRequest request,
        CancellationToken cancellationToken)
    {
        var result = await warehouseService.UpdateZoneAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("location:view")]
    [HttpGet("locations")]
    public async Task<ActionResult<Result<IReadOnlyList<LocationResponse>>>> GetLocations(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? zoneId = null,
        [FromQuery] bool? isPickable = null,
        CancellationToken cancellationToken = default)
    {
        var result = await warehouseService.GetLocationsAsync(warehouseId, zoneId, isPickable, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("location:manage")]
    [HttpPost("locations")]
    public async Task<ActionResult<Result<LocationResponse>>> CreateLocation(
        [FromBody] CreateLocationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await warehouseService.CreateLocationAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("location:manage")]
    [HttpPut("locations/{id:int}")]
    public async Task<ActionResult<Result<LocationResponse>>> UpdateLocation(
        int id,
        [FromBody] UpdateLocationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await warehouseService.UpdateLocationAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("warehouse:manage")]
    [HttpDelete("warehouses/{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteWarehouse(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblWarehouses.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Warehouse not found."));
        var hasZones = await db.TblZones.AsNoTracking().AnyAsync(z => z.WarehouseId == id, cancellationToken);
        if (hasZones) return this.ToActionResult(Result<bool>.Conflict("Cannot delete warehouse with existing zones. Remove zones first."));
        db.TblWarehouses.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Warehouse deleted."));
    }

    [HasPermission("warehouse:manage")]
    [HttpDelete("zones/{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteZone(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblZones.FirstOrDefaultAsync(z => z.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Zone not found."));
        var hasLocs = await db.TblLocations.AsNoTracking().AnyAsync(l => l.ZoneId == id, cancellationToken);
        if (hasLocs) return this.ToActionResult(Result<bool>.Conflict("Cannot delete zone with existing locations."));
        db.TblZones.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Zone deleted."));
    }

    [HasPermission("location:manage")]
    [HttpDelete("locations/{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteLocation(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblLocations.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Location not found."));
        var hasStock = await db.TblInventoryBalances.AsNoTracking().AnyAsync(b => b.LocationId == id && b.QtyOnHand > 0, cancellationToken);
        if (hasStock) return this.ToActionResult(Result<bool>.Conflict("Cannot delete location with active inventory balance."));
        db.TblLocations.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Location deleted."));
    }
}
