using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblPickListItem
{
    public int Id { get; set; }

    public int PickListId { get; set; }

    public int ProductId { get; set; }

    public int? BatchId { get; set; }

    public int LocationId { get; set; }

    public decimal QtyToPick { get; set; }

    public decimal QtyPicked { get; set; }
}
