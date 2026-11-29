using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblCycleCount
{
    public int Id { get; set; }

    public string CountNumber { get; set; } = null!;

    public int WarehouseId { get; set; }

    public int Status { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
}
