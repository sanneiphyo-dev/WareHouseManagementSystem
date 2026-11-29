using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblLocation
{
    public int Id { get; set; }

    public int WarehouseId { get; set; }

    public int ZoneId { get; set; }

    public string Code { get; set; } = null!;

    public string? Aisle { get; set; }

    public string? Rack { get; set; }

    public string? ShelfLevel { get; set; }

    public string? Bin { get; set; }

    public decimal? MaxWeight { get; set; }

    public bool IsPickable { get; set; }

    public bool IsActive { get; set; }
}
