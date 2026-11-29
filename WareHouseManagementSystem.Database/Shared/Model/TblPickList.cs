using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblPickList
{
    public int Id { get; set; }

    public string PickNumber { get; set; } = null!;

    public int OrderId { get; set; }

    public int? AssignedTo { get; set; }

    public int Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
