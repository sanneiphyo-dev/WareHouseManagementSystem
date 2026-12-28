using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Admin;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AdminController(IAdminService adminService) : ControllerBase
{
    [HasPermission("user:view")]
    [HttpGet("users")]
    public async Task<ActionResult<Result<UserPagedResponse>>> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await adminService.GetUsersAsync(pageNumber, pageSize, search, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("user:create")]
    [HttpPost("users")]
    public async Task<ActionResult<Result<UserListItemResponse>>> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await adminService.CreateUserAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("user:edit")]
    [HttpPut("users/{id:int}")]
    public async Task<ActionResult<Result<UserListItemResponse>>> UpdateUser(
        int id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        if (IsSelf(id))
            return this.ToActionResult(Result<UserListItemResponse>.Forbidden("You cannot edit or delete your own account."));
        var result = await adminService.UpdateUserAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("user:edit")]
    [HttpDelete("users/{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteUser(
        int id,
        CancellationToken cancellationToken)
    {
        if (IsSelf(id))
            return this.ToActionResult(Result<bool>.Forbidden("You cannot edit or delete your own account."));
        var result = await adminService.DeleteUserAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("user:edit")]
    [HttpPut("users/{id:int}/status")]
    public async Task<ActionResult<Result<bool>>> UpdateUserStatus(
        int id,
        [FromBody] UpdateUserStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (IsSelf(id))
            return this.ToActionResult(Result<bool>.Forbidden("You cannot edit or delete your own account."));
        var result = await adminService.UpdateUserIsActiveStatusAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("user:assign-role")]
    [HttpPut("users/{id:int}/roles")]
    public async Task<ActionResult<Result<bool>>> AssignUserRole(
        int id,
        [FromBody] AssignUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        if (IsSelf(id))
            return this.ToActionResult(Result<bool>.Forbidden("You cannot edit or delete your own account."));
        var result = await adminService.AssignUserRoleAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    private bool IsSelf(int targetUserId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var currentUserId) && currentUserId == targetUserId;
    }

    [HasPermission("role:view")]
    [HttpGet("roles")]
    public async Task<ActionResult<Result<IReadOnlyList<RoleResponse>>>> GetRoles(CancellationToken cancellationToken)
    {
        var result = await adminService.GetRolesAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("role:create")]
    [HttpPost("roles")]
    public async Task<ActionResult<Result<RoleResponse>>> CreateRole(
        [FromBody] CreateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await adminService.CreateRoleAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("role:assign-permission")]
    [HttpPut("roles/{id:int}")]
    public async Task<ActionResult<Result<RoleResponse>>> UpdateRole(
        int id,
        [FromBody] UpdateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await adminService.UpdateRoleAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("role:assign-permission")]
    [HttpDelete("roles/{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteRole(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await adminService.DeleteRoleAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("role:view")]
    [HttpGet("roles/{id:int}/permissions")]
    public async Task<ActionResult<Result<IReadOnlyList<int>>>> GetRolePermissions(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await adminService.GetRolePermissionsAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("role:assign-permission")]
    [HttpPut("roles/{id:int}/permissions")]
    public async Task<ActionResult<Result<bool>>> AssignRolePermissions(
        int id,
        [FromBody] AssignRolePermissionsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await adminService.AssignRolePermissionsAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("role:view")]
    [HttpGet("permissions")]
    public async Task<ActionResult<Result<IReadOnlyList<PermissionResponse>>>> GetPermissions(CancellationToken cancellationToken)
    {
        var result = await adminService.GetPermissionsAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("menu:view")]
    [HttpGet("menus")]
    public async Task<ActionResult<Result<IReadOnlyList<MenuItemResponse>>>> GetMenus(CancellationToken cancellationToken)
    {
        var result = await adminService.GetMenusAsync(cancellationToken);
        return this.ToActionResult(result);
    }
}
