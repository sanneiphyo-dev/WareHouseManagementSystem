using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblStockMovement
{
    public long Id { get; set; }

    public int WarehouseId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int? FromLocationId { get; set; }

    public int? ToLocationId { get; set; }

    public string MovementType { get; set; } = null!;

    public decimal Quantity { get; set; }

    public string ReferenceType { get; set; } = null!;

    public int ReferenceId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
}
