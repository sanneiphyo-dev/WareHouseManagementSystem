using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Supplier;

[Authorize]
[Route("api/suppliers")]
[ApiController]
public class SupplierController(ISupplierService supplierService, AppDbContext db) : ControllerBase
{
    [HasPermission("supplier:view")]
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<SupplierResponse>>>> GetSuppliers(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var result = await supplierService.GetSuppliersAsync(isActive, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("supplier:manage")]
    [HttpPost]
    public async Task<ActionResult<Result<SupplierResponse>>> CreateSupplier(
        [FromBody] CreateSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var result = await supplierService.CreateSupplierAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("supplier:manage")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<SupplierResponse>>> UpdateSupplier(
        int id,
        [FromBody] UpdateSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var result = await supplierService.UpdateSupplierAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("supplier:manage")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteSupplier(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblSuppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Supplier not found."));

        var hasPo = await db.TblPurchaseOrders.AsNoTracking()
            .AnyAsync(po => po.SupplierId == id, cancellationToken);
        if (hasPo) return this.ToActionResult(Result<bool>.Conflict("Cannot delete supplier with existing purchase orders."));

        db.TblSuppliers.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Supplier deleted."));
    }
}
