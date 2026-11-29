using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblInventorySerial
{
    public long Id { get; set; }

    public int ProductId { get; set; }

    public string SerialNumber { get; set; } = null!;

    public int WarehouseId { get; set; }

    public int? LocationId { get; set; }

    public int? BatchId { get; set; }

    public int Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
