using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblStockTransferItem
{
    public int Id { get; set; }

    public int TransferId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int FromLocationId { get; set; }

    public int ToLocationId { get; set; }

    public decimal Quantity { get; set; }
}
