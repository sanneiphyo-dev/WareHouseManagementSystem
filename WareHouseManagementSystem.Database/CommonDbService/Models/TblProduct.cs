using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblProduct
{
    public int Id { get; set; }

    public string Sku { get; set; } = null!;

    public string? Barcode { get; set; }

    public string Name { get; set; } = null!;

    public int? CategoryId { get; set; }

    public int BaseUomId { get; set; }

    public string TrackingType { get; set; } = null!;

    public decimal ReorderLevel { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
