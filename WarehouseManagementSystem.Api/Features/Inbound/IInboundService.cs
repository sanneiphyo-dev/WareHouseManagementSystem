using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Inbound;

public interface IInboundService
{
    Task<Result<PurchaseOrderPagedResponse>> GetPurchaseOrdersAsync(int? warehouseId, int? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<PurchaseOrderResponse>> GetPurchaseOrderByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PurchaseOrderResponse>> CreatePurchaseOrderAsync(int userId, CreatePurchaseOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<PurchaseOrderResponse>> UpdatePurchaseOrderAsync(int id, UpdatePurchaseOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> ApprovePurchaseOrderAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CancelPurchaseOrderAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<GoodsReceiptPagedResponse>> GetGoodsReceiptsAsync(int? warehouseId, int? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<GoodsReceiptResponse>> GetGoodsReceiptByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<GoodsReceiptResponse>> CreateGoodsReceiptAsync(int userId, CreateGoodsReceiptRequest request, CancellationToken cancellationToken = default);
    Task<Result<GoodsReceiptResponse>> UpdateGoodsReceiptAsync(int id, UpdateGoodsReceiptRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CompleteGoodsReceiptAsync(int id, int userId, CancellationToken cancellationToken = default);
}
