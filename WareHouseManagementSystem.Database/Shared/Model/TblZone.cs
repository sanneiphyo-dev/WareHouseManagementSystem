using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblZone
{
    public int Id { get; set; }

    public int WarehouseId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string ZoneType { get; set; } = null!;
}
