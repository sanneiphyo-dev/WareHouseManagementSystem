using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblGoodsReceipt
{
    public int Id { get; set; }

    public string GrnNumber { get; set; } = null!;

    public int? PoId { get; set; }

    public int WarehouseId { get; set; }

    public int Status { get; set; }

    public int ReceivedBy { get; set; }

    public DateTime ReceivedAt { get; set; }
}
