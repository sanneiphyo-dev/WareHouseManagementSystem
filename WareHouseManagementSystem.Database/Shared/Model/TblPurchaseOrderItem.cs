using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblPurchaseOrderItem
{
    public int Id { get; set; }

    public int PoId { get; set; }

    public int ProductId { get; set; }

    public decimal OrderedQty { get; set; }

    public decimal ReceivedQty { get; set; }
}
