using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.UnitsOfMeasure;

[Authorize]
[Route("api/uoms")]
[ApiController]
public class UnitsOfMeasureController(IUnitsOfMeasureService uomService, AppDbContext db) : ControllerBase
{
    [HasPermission("product:view")]
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<UomResponse>>>> GetUoms(CancellationToken cancellationToken)
    {
        var result = await uomService.GetUomsAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost]
    public async Task<ActionResult<Result<UomResponse>>> CreateUom(
        [FromBody] CreateUomRequest request,
        CancellationToken cancellationToken)
    {
        var result = await uomService.CreateUomAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<UomResponse>>> UpdateUom(
        int id,
        [FromBody] CreateUomRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await db.TblUnitsOfMeasures.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<UomResponse>.NotFound("Unit of measure not found."));
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            return this.ToActionResult(Result<UomResponse>.ValidationError("Code and Name are required."));
        entity.Code = request.Code.Trim().ToUpperInvariant();
        entity.Name = request.Name.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<UomResponse>.Success(new UomResponse { Id = entity.Id, Code = entity.Code, Name = entity.Name }, "Unit of measure updated."));
    }

    [HasPermission("product:manage")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteUom(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblUnitsOfMeasures.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Unit of measure not found."));
        var inUse = await db.TblProducts.AsNoTracking().AnyAsync(p => p.BaseUomId == id, cancellationToken);
        if (inUse) return this.ToActionResult(Result<bool>.Conflict("Cannot delete UOM referenced by existing products."));
        db.TblUnitsOfMeasures.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Unit of measure deleted."));
    }
}
