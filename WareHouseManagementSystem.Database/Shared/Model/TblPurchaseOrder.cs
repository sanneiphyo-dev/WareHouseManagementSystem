using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblPurchaseOrder
{
    public int Id { get; set; }

    public string PoNumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public int WarehouseId { get; set; }

    public int Status { get; set; }

    public DateOnly? ExpectedDate { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
}
