namespace WarehouseManagementSystem.Api.Features.Inbound;

public enum EnumPurchaseOrderStatus
{
    None = 0,
    Draft = 1,
    Approved = 2,
    Partial = 3,
    Completed = 4,
    Cancelled = 5
}

public enum EnumGoodsReceiptStatus
{
    None = 0,
    Draft = 1,
    Completed = 2
}

public class PurchaseOrderItemRequest
{
    public int ProductId { get; set; }
    public decimal OrderedQty { get; set; }
}

public class CreatePurchaseOrderRequest
{
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public DateOnly? ExpectedDate { get; set; }
    public IReadOnlyList<PurchaseOrderItemRequest> Items { get; set; } = [];
}

public class UpdatePurchaseOrderRequest
{
    public string? PoNumber { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public DateOnly? ExpectedDate { get; set; }
    public int? Status { get; set; }
    public IReadOnlyList<PurchaseOrderItemRequest> Items { get; set; } = [];
}

public class PurchaseOrderItemResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public decimal OrderedQty { get; set; }
    public decimal ReceivedQty { get; set; }
}

public class PurchaseOrderResponse
{
    public int Id { get; set; }
    public string PoNumber { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public int Status { get; set; }
    public DateOnly? ExpectedDate { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public IReadOnlyList<PurchaseOrderItemResponse> Items { get; set; } = [];
}

public class PurchaseOrderPagedResponse
{
    public IReadOnlyList<PurchaseOrderResponse> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class GoodsReceiptItemRequest
{
    public int ProductId { get; set; }
    public string? BatchNumber { get; set; }
    public DateOnly? ManufactureDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public decimal ReceivedQty { get; set; }
    public decimal DamagedQty { get; set; }
    public int DestinationLocationId { get; set; }
}

public class CreateGoodsReceiptRequest
{
    public int? PoId { get; set; }
    public int WarehouseId { get; set; }
    public IReadOnlyList<GoodsReceiptItemRequest> Items { get; set; } = [];
}

public class UpdateGoodsReceiptRequest
{
    public string? GrnNumber { get; set; }
    public int? PoId { get; set; }
    public int WarehouseId { get; set; }
    public DateTime? ReceivedAt { get; set; }
    public int? Status { get; set; }
    public IReadOnlyList<GoodsReceiptItemRequest> Items { get; set; } = [];
}

public class GoodsReceiptItemResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int? BatchId { get; set; }
    public decimal ReceivedQty { get; set; }
    public decimal DamagedQty { get; set; }
    public int DestinationLocationId { get; set; }
}

public class GoodsReceiptResponse
{
    public int Id { get; set; }
    public string GrnNumber { get; set; } = string.Empty;
    public int? PoId { get; set; }
    public int WarehouseId { get; set; }
    public int Status { get; set; }
    public int ReceivedBy { get; set; }
    public DateTime ReceivedAt { get; set; }
    public IReadOnlyList<GoodsReceiptItemResponse> Items { get; set; } = [];
}

public class GoodsReceiptPagedResponse
{
    public IReadOnlyList<GoodsReceiptResponse> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
