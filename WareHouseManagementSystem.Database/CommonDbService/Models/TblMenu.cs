using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblMenu
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? RoutePath { get; set; }

    public string? Icon { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }
}
