using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblStockAdjustmentItem
{
    public int Id { get; set; }

    public int AdjustmentId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int LocationId { get; set; }

    public decimal AdjustedQty { get; set; }
}
