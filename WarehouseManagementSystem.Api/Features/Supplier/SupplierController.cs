using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Supplier;

[Authorize]
[Route("api/suppliers")]
[ApiController]
public class SupplierController(ISupplierService supplierService) : ControllerBase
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
}
