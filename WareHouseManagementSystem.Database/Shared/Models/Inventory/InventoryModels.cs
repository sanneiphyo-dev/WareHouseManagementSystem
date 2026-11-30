namespace WarehouseManagementSystem.Api.Features.Inventory;

public enum EnumSerialStatus
{
    None = 0,
    Available = 1,
    Reserved = 2,
    Shipped = 3,
    Damaged = 4
}

public class InventoryBalanceResponse
{
    public long Id { get; set; }
    public int WarehouseId { get; set; }
    public int LocationId { get; set; }
    public int ProductId { get; set; }
    public int? BatchId { get; set; }
    public decimal QtyOnHand { get; set; }
    public decimal QtyReserved { get; set; }
    public decimal QtyAvailable { get; set; }
}

public class InventoryBalancePagedResponse
{
    public IReadOnlyList<InventoryBalanceResponse> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class InventoryBatchResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateOnly? ManufactureDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}

public class InventorySerialResponse
{
    public long Id { get; set; }
    public int ProductId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public int? LocationId { get; set; }
    public int? BatchId { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StockMovementResponse
{
    public long Id { get; set; }
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int? BatchId { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string ReferenceType { get; set; } = string.Empty;
    public int ReferenceId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StockMovementPagedResponse
{
    public IReadOnlyList<StockMovementResponse> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
