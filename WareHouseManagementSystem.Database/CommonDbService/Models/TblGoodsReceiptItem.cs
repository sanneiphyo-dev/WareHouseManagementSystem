using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblGoodsReceiptItem
{
    public int Id { get; set; }

    public int GrnId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public decimal ReceivedQty { get; set; }

    public decimal DamagedQty { get; set; }

    public int DestinationLocationId { get; set; }
}
