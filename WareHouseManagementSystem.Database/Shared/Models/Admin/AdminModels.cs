namespace WarehouseManagementSystem.Api.Features.Admin;

public class UserListItemResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? RoleId { get; set; }
    public string? RoleName { get; set; }
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
}

public class UpdateUserRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? RoleId { get; set; }
    public int? WarehouseId { get; set; }
}

public class UserPagedResponse
{
    public IReadOnlyList<UserListItemResponse> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public int? WarehouseId { get; set; }
}

public class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}

public class AssignUserRoleRequest
{
    public int RoleId { get; set; }
    public int? WarehouseId { get; set; }
}

public class RoleResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PermissionCount { get; set; }
    public int ModuleCount { get; set; }
    public int TotalModuleCount { get; set; }
    public int AssignedUserCount { get; set; }
    public DateTime CreatedAt { get; set; } = new(2026, 11, 29, 0, 0, 0, DateTimeKind.Utc);
}

public class CreateRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class AssignRolePermissionsRequest
{
    public IReadOnlyList<int> PermissionIds { get; set; } = [];
}

public class PermissionResponse
{
    public int Id { get; set; }
    public int? MenuId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
}

public class MenuItemResponse
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? RoutePath { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}
