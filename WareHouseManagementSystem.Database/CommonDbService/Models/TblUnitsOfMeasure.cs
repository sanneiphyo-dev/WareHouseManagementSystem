using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblUnitsOfMeasure
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;
}
