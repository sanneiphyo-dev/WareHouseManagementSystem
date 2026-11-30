using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Inventory;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HasPermission("inventory:view")]
    [HttpGet("balances")]
    public async Task<ActionResult<Result<InventoryBalancePagedResponse>>> GetBalances(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null,
        [FromQuery] int? locationId = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await inventoryService.GetBalancesAsync(warehouseId, productId, locationId, pageNumber, pageSize, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("inventory:view")]
    [HttpGet("batches")]
    public async Task<ActionResult<Result<IReadOnlyList<InventoryBatchResponse>>>> GetBatches(
        [FromQuery] int? productId = null,
        [FromQuery] DateOnly? expiringBefore = null,
        CancellationToken cancellationToken = default)
    {
        var result = await inventoryService.GetBatchesAsync(productId, expiringBefore, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("inventory:view")]
    [HttpGet("serials")]
    public async Task<ActionResult<Result<IReadOnlyList<InventorySerialResponse>>>> GetSerials(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null,
        [FromQuery] int? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await inventoryService.GetSerialsAsync(warehouseId, productId, status, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("inventory:ledger")]
    [HttpGet("movements")]
    public async Task<ActionResult<Result<StockMovementPagedResponse>>> GetMovements(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null,
        [FromQuery] string? movementType = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await inventoryService.GetMovementsAsync(
            warehouseId,
            productId,
            movementType,
            fromDate,
            toDate,
            pageNumber,
            pageSize,
            cancellationToken);
        return this.ToActionResult(result);
    }
}
