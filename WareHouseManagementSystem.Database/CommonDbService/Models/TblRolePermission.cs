using System;
using System.Collections.Generic;

namespace WareHouseManagementSystem.Database.Shared.Model;

public partial class TblRolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
