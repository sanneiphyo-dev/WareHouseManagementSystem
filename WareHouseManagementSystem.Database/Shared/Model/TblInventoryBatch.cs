using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblInventoryBatch
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string BatchNumber { get; set; } = null!;

    public DateOnly? ManufactureDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }
}
