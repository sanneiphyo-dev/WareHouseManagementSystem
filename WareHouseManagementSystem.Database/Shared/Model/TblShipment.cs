using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblShipment
{
    public int Id { get; set; }

    public string ShipmentNumber { get; set; } = null!;

    public int OrderId { get; set; }

    public string? Carrier { get; set; }

    public string? TrackingNumber { get; set; }

    public int ShippedBy { get; set; }

    public DateTime ShippedAt { get; set; }
}
