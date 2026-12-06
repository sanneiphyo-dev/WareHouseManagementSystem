using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Auth;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService, AppDbContext db) : ControllerBase
{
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
    [HttpPut("profile")]
    public async Task<ActionResult<Result<bool>>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(Result<bool>.Unauthorized());

        if (string.IsNullOrWhiteSpace(request.FullName))
            return this.ToActionResult(Result<bool>.ValidationError("Full name is required."));

        var user = await db.TblUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            return this.ToActionResult(Result<bool>.NotFound("User not found."));

        user.FullName = request.FullName.Trim();
        user.Email = string.IsNullOrWhiteSpace(request.Email) ? string.Empty : request.Email.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Profile updated successfully."));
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
