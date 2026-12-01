using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.UnitsOfMeasure;

[Authorize]
[Route("api/uoms")]
[ApiController]
public class UnitsOfMeasureController(IUnitsOfMeasureService uomService) : ControllerBase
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
}
