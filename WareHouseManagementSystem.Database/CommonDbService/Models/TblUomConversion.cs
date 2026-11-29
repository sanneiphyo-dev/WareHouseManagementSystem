using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblUomConversion
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int FromUomId { get; set; }

    public int ToUomId { get; set; }

    public decimal ConversionFactor { get; set; }
}
