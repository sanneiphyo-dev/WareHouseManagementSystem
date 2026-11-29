using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblStockAdjustment
{
    public int Id { get; set; }

    public string AdjustmentNumber { get; set; } = null!;

    public int WarehouseId { get; set; }

    public string ReasonCode { get; set; } = null!;

    public string? Remarks { get; set; }

    public int Status { get; set; }

    public int CreatedBy { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
