using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WarehouseManagementSystem.Api.Common;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Auth;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService, AppDbContext db, IMemoryCache cache) : ControllerBase
{
    private static readonly Regex UsernamePattern = new("^[a-zA-Z0-9]{3,50}$", RegexOptions.Compiled);
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<Result<LoginResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<Result<LoginResponse>>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RefreshTokenAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<Result<bool>>> Logout(
        [FromBody] LogoutRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(Result<bool>.Unauthorized());
        }

        var result = await authService.LogoutAsync(userId, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [Authorize]
    [HttpGet("my-menus")]
    public async Task<ActionResult<Result<MyMenusResponse>>> GetMyMenus(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized(Result<MyMenusResponse>.Unauthorized());
        }

        var result = await authService.GetMyMenusAsync(userId, cancellationToken);
        return this.ToActionResult(result);
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<Result<ProfileResponse>>> GetProfile(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(Result<ProfileResponse>.Unauthorized());

        var profile = await BuildProfileResponseAsync(userId, cancellationToken);
        if (profile is null)
            return this.ToActionResult(Result<ProfileResponse>.NotFound("User not found."));

        return this.ToActionResult(Result<ProfileResponse>.Success(profile));
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<Result<ProfileResponse>>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(Result<ProfileResponse>.Unauthorized());

        if (string.IsNullOrWhiteSpace(request.FullName))
            return this.ToActionResult(Result<ProfileResponse>.ValidationError("Full name is required."));

        var user = await db.TblUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            return this.ToActionResult(Result<ProfileResponse>.NotFound("User not found."));

        var trimmedUsername = string.IsNullOrWhiteSpace(request.Username) ? user.Username : request.Username.Trim();
        if (!string.Equals(trimmedUsername, user.Username, StringComparison.Ordinal))
        {
            if (!UsernamePattern.IsMatch(trimmedUsername))
                return this.ToActionResult(Result<ProfileResponse>.ValidationError("Username must be 3-50 alphanumeric characters with no spaces."));

            var usernameTaken = await db.TblUsers.AsNoTracking()
                .AnyAsync(u => u.Id != userId && u.Username.ToLower() == trimmedUsername.ToLower(), cancellationToken);
            if (usernameTaken)
                return this.ToActionResult(Result<ProfileResponse>.Conflict("Username is already taken."));
        }

        var trimmedEmail = string.IsNullOrWhiteSpace(request.Email) ? string.Empty : request.Email.Trim();
        if (!string.IsNullOrEmpty(trimmedEmail) && !string.Equals(trimmedEmail, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailTaken = await db.TblUsers.AsNoTracking()
                .AnyAsync(u => u.Id != userId && u.Email.ToLower() == trimmedEmail.ToLower(), cancellationToken);
            if (emailTaken)
                return this.ToActionResult(Result<ProfileResponse>.Conflict("Email address is already in use."));
        }

        var existingRoles = await db.TblUserRoles
            .Where(ur => ur.UserId == userId)
            .OrderBy(ur => ur.Id)
            .ToListAsync(cancellationToken);
        var currentPrimaryRole = existingRoles.FirstOrDefault();

        int? targetWarehouseId = request.WarehouseId.HasValue
            ? (request.WarehouseId.Value > 0 ? request.WarehouseId.Value : null)
            : currentPrimaryRole?.WarehouseId;
        int? targetRoleId = request.RoleId is > 0 ? request.RoleId.Value : currentPrimaryRole?.RoleId;
        bool targetIsActive = request.IsActive ?? user.IsActive;

        var assignmentChanged =
            targetWarehouseId != currentPrimaryRole?.WarehouseId ||
            targetRoleId != currentPrimaryRole?.RoleId ||
            targetIsActive != user.IsActive;

        if (assignmentChanged)
        {
            var canManageAssignments = await db.TblUserRoles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Join(db.TblRolePermissions.AsNoTracking(), ur => ur.RoleId, rp => rp.RoleId, (_, rp) => rp.PermissionId)
                .Join(db.TblPermissions.AsNoTracking(), pid => pid, p => p.Id, (_, p) => p.Code)
                .AnyAsync(code => code == "user:edit" || code == "user:assign-role", cancellationToken);

            if (!canManageAssignments)
                return this.ToActionResult(Result<ProfileResponse>.Forbidden("You do not have permission to change warehouse, role, or account status."));

            if (!targetIsActive)
                return this.ToActionResult(Result<ProfileResponse>.ValidationError("You cannot deactivate your own active account."));

            if (targetWarehouseId.HasValue)
            {
                var whExists = await db.TblWarehouses.AsNoTracking()
                    .AnyAsync(w => w.Id == targetWarehouseId.Value, cancellationToken);
                if (!whExists)
                    return this.ToActionResult(Result<ProfileResponse>.NotFound("Selected warehouse not found."));
            }

            if (targetRoleId.HasValue)
            {
                var roleExists = await db.TblRoles.AsNoTracking()
                    .AnyAsync(r => r.Id == targetRoleId.Value, cancellationToken);
                if (!roleExists)
                    return this.ToActionResult(Result<ProfileResponse>.NotFound("Selected role not found."));
            }

            if (targetRoleId.HasValue)
            {
                db.TblUserRoles.RemoveRange(existingRoles);
                db.TblUserRoles.Add(new TblUserRole
                {
                    UserId = userId,
                    RoleId = targetRoleId.Value,
                    WarehouseId = targetWarehouseId
                });
            }
        }

        user.FullName = request.FullName.Trim();
        user.Username = trimmedUsername;
        user.Email = trimmedEmail;
        user.IsActive = targetIsActive;

        await db.SaveChangesAsync(cancellationToken);
        cache.Remove(PermissionAuthorizationHandler.CacheKey(userId));

        var updatedProfile = await BuildProfileResponseAsync(userId, cancellationToken);
        return this.ToActionResult(Result<ProfileResponse>.Success(updatedProfile!, "Profile updated successfully."));
    }

    private async Task<ProfileResponse?> BuildProfileResponseAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null) return null;

        var primaryRole = await db.TblUserRoles.AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .OrderBy(ur => ur.Id)
            .FirstOrDefaultAsync(cancellationToken);

        string? roleName = primaryRole is not null
            ? await db.TblRoles.AsNoTracking().Where(r => r.Id == primaryRole.RoleId).Select(r => r.Name).FirstOrDefaultAsync(cancellationToken)
            : null;
        string? warehouseName = primaryRole?.WarehouseId is { } wid
            ? await db.TblWarehouses.AsNoTracking().Where(w => w.Id == wid).Select(w => w.Name).FirstOrDefaultAsync(cancellationToken)
            : null;

        return new ProfileResponse
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            RoleId = primaryRole?.RoleId,
            RoleName = roleName,
            WarehouseId = primaryRole?.WarehouseId,
            WarehouseName = warehouseName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<Result<bool>>> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(Result<bool>.Unauthorized());

        if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
            return this.ToActionResult(Result<bool>.ValidationError("Current password and new password are required."));

        if (request.NewPassword.Length < 6)
            return this.ToActionResult(Result<bool>.ValidationError("New password must be at least 6 characters."));

        var user = await db.TblUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            return this.ToActionResult(Result<bool>.NotFound("User not found."));

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            return this.ToActionResult(Result<bool>.ValidationError("Current password is incorrect."));

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Password changed successfully."));
    }

    private bool TryGetUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId);
    }
}
