using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Auth;

public class AuthService(
    AppDbContext db,
    IOptions<JwtOptions> jwtOptions,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtOptions _jwt = jwtOptions.Value;

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] LoginAsync => Missing username");
                return Result<LoginResponse>.ValidationError("Username are required.");
            }

            if (request.Username.Any(char.IsWhiteSpace))
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] LoginAsync => Username contains spaces");
                return Result<LoginResponse>.ValidationError("Username cannot contain spaces.");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] LoginAsync => Missing password");
                return Result<LoginResponse>.ValidationError("Password are required.");
            }

            var user = await db.TblUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == request.Username.Trim(), cancellationToken);

            if (user is null)
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] LoginAsync => Invalid login attempt for {Username}", request.Username);
                return Result<LoginResponse>.Unauthorized("Invalid username.");
            }
            if (!user.IsActive)
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] LoginAsync => Invalid login attempt for {Password}", request.Password);
                return Result<LoginResponse>.Unauthorized("Invalid  password.");
            }
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] LoginAsync => Invalid login attempt for {Password} and {PasswordHash}", request.Password, user.PasswordHash);
                return Result<LoginResponse>.Unauthorized("Cannot hash the password successfully");
            }
/*
            if (user is not null)
            {
                return Result<LoginResponse>.Success("user enter login successfully");
            }*/
        
            return await IssueTokensForUserAsync(user, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] LoginAsync => Unexpected error");
            return Result<LoginResponse>.SystemError();
        }
    }

    public async Task<Result<LoginResponse>> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Result<LoginResponse>.ValidationError("Refresh token is required.");
            }

            var tokenHash = HashToken(request.RefreshToken);
            var existingToken = await db.TblRefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

            if (existingToken is null || existingToken.RevokedAt is not null || existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                logger.LogWarning("[WarehouseManagementSystem.Api] RefreshTokenAsync => Invalid or expired refresh token");
                return Result<LoginResponse>.Unauthorized("Invalid or expired refresh token.");
            }

            var user = await db.TblUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == existingToken.UserId && u.IsActive, cancellationToken);

            if (user is null)
            {
                return Result<LoginResponse>.Unauthorized("User account is inactive.");
            }

            existingToken.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);

            return await IssueTokensForUserAsync(user, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] RefreshTokenAsync => Unexpected error");
            return Result<LoginResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> LogoutAsync(
        int userId,
        LogoutRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Result<bool>.ValidationError("Refresh token is required.");
            }

            var tokenHash = HashToken(request.RefreshToken);
            var token = await db.TblRefreshTokens
                .FirstOrDefaultAsync(t => t.UserId == userId && t.TokenHash == tokenHash && t.RevokedAt == null, cancellationToken);

            if (token is not null)
            {
                token.RevokedAt = DateTime.UtcNow;
                await db.SaveChangesAsync(cancellationToken);
            }

            return Result<bool>.Success(true, "Logged out successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] LogoutAsync => Unexpected error for UserId {UserId}", userId);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<MyMenusResponse>> GetMyMenusAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var roleIds = await db.TblUserRoles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (roleIds.Count == 0)
            {
                return Result<MyMenusResponse>.Success(new MyMenusResponse());
            }

            var permissionIds = await db.TblRolePermissions
                .AsNoTracking()
                .Where(rp => roleIds.Contains(rp.RoleId))
                .Select(rp => rp.PermissionId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var permissions = await db.TblPermissions
                .AsNoTracking()
                .Where(p => permissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            var allowedMenuIds = permissions
                .Where(p => p.MenuId.HasValue)
                .Select(p => p.MenuId!.Value)
                .Distinct()
                .ToHashSet();

            var allMenus = await db.TblMenus
                .AsNoTracking()
                .Where(m => m.IsActive)
                .OrderBy(m => m.SortOrder)
                .ToListAsync(cancellationToken);

            var menuLookup = allMenus.ToDictionary(m => m.Id);
            var visibleMenuIds = new HashSet<int>(allowedMenuIds);

            foreach (var menuId in allowedMenuIds)
            {
                var currentId = menuId;
                while (menuLookup.TryGetValue(currentId, out var menu) && menu.ParentId.HasValue)
                {
                    visibleMenuIds.Add(menu.ParentId.Value);
                    currentId = menu.ParentId.Value;
                }
            }

            var visibleMenus = allMenus
                .Where(m => visibleMenuIds.Contains(m.Id))
                .ToList();

            var menuTree = BuildMenuTree(visibleMenus, null);
            var permissionCodes = permissions
                .Select(p => p.Code)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            return Result<MyMenusResponse>.Success(new MyMenusResponse
            {
                Menus = menuTree,
                Permissions = permissionCodes
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetMyMenusAsync => Unexpected error for UserId {UserId}", userId);
            return Result<MyMenusResponse>.SystemError();
        }
    }

    private async Task<Result<LoginResponse>> IssueTokensForUserAsync(
        TblUser user,
        CancellationToken cancellationToken)
    {
        var userRoles = await db.TblUserRoles
            .AsNoTracking()
            .Where(ur => ur.UserId == user.Id)
            .ToListAsync(cancellationToken);

        var roleIds = userRoles.Select(ur => ur.RoleId).Distinct().ToList();
        var roleNames = await db.TblRoles
            .AsNoTracking()
            .Where(r => roleIds.Contains(r.Id))
            .Select(r => r.Name)
            .ToListAsync(cancellationToken);

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };

        foreach (var roleName in roleNames)
        {
            claims.Add(new Claim(ClaimTypes.Role, roleName));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwtToken = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        db.TblRefreshTokens.Add(new TblRefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawRefreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays),
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);

        var response = new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            ExpiresAt = expiresAt,
            User = new UserSummaryResponse
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Roles = roleNames
            }
        };

        return Result<LoginResponse>.Success(response, "Login successful.");
    }

    private static IReadOnlyList<MenuTreeResponse> BuildMenuTree(List<TblMenu> menus, int? parentId)
    {
        return menus
            .Where(m => m.ParentId == parentId)
            .OrderBy(m => m.SortOrder)
            .Select(m => new MenuTreeResponse
            {
                Id = m.Id,
                ParentId = m.ParentId,
                Code = m.Code,
                Title = m.Title,
                RoutePath = m.RoutePath,
                Icon = m.Icon,
                SortOrder = m.SortOrder,
                Children = BuildMenuTree(menus, m.Id)
            })
            .ToList();
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
