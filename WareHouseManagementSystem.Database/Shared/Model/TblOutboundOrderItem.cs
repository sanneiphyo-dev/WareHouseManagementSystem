using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblOutboundOrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public decimal OrderedQty { get; set; }

    public decimal AllocatedQty { get; set; }

    public decimal PickedQty { get; set; }
}
