using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Inbound;

[Authorize]
[Route("api")]
[ApiController]
public class InboundController(IInboundService inboundService) : ControllerBase
{
    [HasPermission("po:view")]
    [HttpGet("purchase-orders")]
    public async Task<ActionResult<Result<PurchaseOrderPagedResponse>>> GetPurchaseOrders(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? status = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await inboundService.GetPurchaseOrdersAsync(warehouseId, status, pageNumber, pageSize, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("po:view")]
    [HttpGet("purchase-orders/{id:int}")]
    public async Task<ActionResult<Result<PurchaseOrderResponse>>> GetPurchaseOrderById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await inboundService.GetPurchaseOrderByIdAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("po:create")]
    [HttpPost("purchase-orders")]
    public async Task<ActionResult<Result<PurchaseOrderResponse>>> CreatePurchaseOrder(
        [FromBody] CreatePurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(Result<PurchaseOrderResponse>.Unauthorized());
        }

        var result = await inboundService.CreatePurchaseOrderAsync(userId, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("po:create")]
    [HttpPut("purchase-orders/{id:int}")]
    public async Task<ActionResult<Result<PurchaseOrderResponse>>> UpdatePurchaseOrder(
        int id,
        [FromBody] UpdatePurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await inboundService.UpdatePurchaseOrderAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("po:approve")]
    [HttpPost("purchase-orders/{id:int}/approve")]
    public async Task<ActionResult<Result<bool>>> ApprovePurchaseOrder(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await inboundService.ApprovePurchaseOrderAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("po:cancel")]
    [HttpPost("purchase-orders/{id:int}/cancel")]
    public async Task<ActionResult<Result<bool>>> CancelPurchaseOrder(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await inboundService.CancelPurchaseOrderAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("grn:view")]
    [HttpGet("goods-receipts")]
    public async Task<ActionResult<Result<GoodsReceiptPagedResponse>>> GetGoodsReceipts(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? status = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await inboundService.GetGoodsReceiptsAsync(warehouseId, status, pageNumber, pageSize, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("grn:view")]
    [HttpGet("goods-receipts/{id:int}")]
    public async Task<ActionResult<Result<GoodsReceiptResponse>>> GetGoodsReceiptById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await inboundService.GetGoodsReceiptByIdAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("grn:create")]
    [HttpPost("goods-receipts")]
    public async Task<ActionResult<Result<GoodsReceiptResponse>>> CreateGoodsReceipt(
        [FromBody] CreateGoodsReceiptRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(Result<GoodsReceiptResponse>.Unauthorized());
        }

        var result = await inboundService.CreateGoodsReceiptAsync(userId, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("grn:create")]
    [HttpPut("goods-receipts/{id:int}")]
    public async Task<ActionResult<Result<GoodsReceiptResponse>>> UpdateGoodsReceipt(
        int id,
        [FromBody] UpdateGoodsReceiptRequest request,
        CancellationToken cancellationToken)
    {
        var result = await inboundService.UpdateGoodsReceiptAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("grn:complete")]
    [HttpPost("goods-receipts/{id:int}/complete")]
    public async Task<ActionResult<Result<bool>>> CompleteGoodsReceipt(
        int id,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(Result<bool>.Unauthorized());
        }

        var result = await inboundService.CompleteGoodsReceiptAsync(id, userId, cancellationToken);
        return this.ToActionResult(result);
    }

    private bool TryGetUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId);
    }
}
