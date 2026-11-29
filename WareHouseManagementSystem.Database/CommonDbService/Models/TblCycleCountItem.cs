using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblCycleCountItem
{
    public int Id { get; set; }

    public int CycleCountId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int LocationId { get; set; }

    public decimal SystemQty { get; set; }

    public decimal? CountedQty { get; set; }

    public decimal? VarianceQty { get; set; }
}
