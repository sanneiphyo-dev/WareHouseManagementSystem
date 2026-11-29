using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblPermission
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Module { get; set; } = null!;

    public int? MenuId { get; set; }
}
