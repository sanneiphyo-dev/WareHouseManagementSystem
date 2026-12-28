using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Admin;

public interface IAdminService
{
    Task<Result<UserPagedResponse>> GetUsersAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<Result<UserListItemResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserListItemResponse>> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateUserIsActiveStatusAsync(int userId, UpdateUserStatusRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AssignUserRoleAsync(int userId, AssignUserRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<RoleResponse>>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<Result<RoleResponse>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<RoleResponse>> UpdateRoleAsync(int roleId, UpdateRoleRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteRoleAsync(int roleId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<int>>> GetRolePermissionsAsync(int roleId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AssignRolePermissionsAsync(int roleId, AssignRolePermissionsRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PermissionResponse>>> GetPermissionsAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MenuItemResponse>>> GetMenusAsync(CancellationToken cancellationToken = default);
}
