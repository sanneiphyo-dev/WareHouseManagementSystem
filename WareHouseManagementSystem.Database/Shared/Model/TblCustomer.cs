using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblCustomer
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? ShippingAddress { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
