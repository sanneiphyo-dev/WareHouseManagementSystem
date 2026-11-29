using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblInventoryBalance
{
    public long Id { get; set; }

    public int WarehouseId { get; set; }

    public int LocationId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public decimal QtyOnHand { get; set; }

    public decimal QtyReserved { get; set; }

    public byte[] RowVersion { get; set; } = null!;
}
