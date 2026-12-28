using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Admin;

public class AdminService(
    AppDbContext db,
    IMemoryCache cache,
    ILogger<AdminService> logger) : IAdminService
{
    public async Task<Result<UserPagedResponse>> GetUsersAsync(
        int pageNumber,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedPage = pageNumber < 1 ? 1 : pageNumber;
            var normalizedSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            var query = db.TblUsers.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u =>
                    u.Username.Contains(term) ||
                    u.FullName.Contains(term) ||
                    u.Email.Contains(term));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var rawUsers = await query
                .OrderByDescending(u => u.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .ToListAsync(cancellationToken);

            var userIds = rawUsers.Select(u => u.Id).ToList();
            var userRoles = await db.TblUserRoles.AsNoTracking()
                .Where(ur => userIds.Contains(ur.UserId))
                .ToListAsync(cancellationToken);
            var roleMap = await db.TblRoles.AsNoTracking()
                .ToDictionaryAsync(r => r.Id, r => r.Name, cancellationToken);
            var whMap = await db.TblWarehouses.AsNoTracking()
                .ToDictionaryAsync(w => w.Id, w => w.Name, cancellationToken);

            var items = rawUsers.Select(u =>
            {
                var ur = userRoles.FirstOrDefault(x => x.UserId == u.Id);
                return new UserListItemResponse
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    FullName = u.FullName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    RoleId = ur?.RoleId,
                    RoleName = ur is not null && roleMap.TryGetValue(ur.RoleId, out var rName) ? rName : null,
                    WarehouseId = ur?.WarehouseId,
                    WarehouseName = ur?.WarehouseId is { } wid && whMap.TryGetValue(wid, out var wName) ? wName : null
                };
            }).ToList();

            return Result<UserPagedResponse>.Success(
                new UserPagedResponse
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = normalizedPage,
                    PageSize = normalizedSize
                });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetUsersAsync => Unexpected error");
            return Result<UserPagedResponse>.SystemError();
        }
    }

    public async Task<Result<UserListItemResponse>> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Username)) 
        
            {
                return Result<UserListItemResponse>.ValidationError("Username are required.");
            }

            if (request.Username.Any(char.IsWhiteSpace))
            {
                return Result<UserListItemResponse>.ValidationError("Username cannot contain spaces.");
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<UserListItemResponse>.ValidationError("email are required.");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return Result<UserListItemResponse>.ValidationError("password  are required.");
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return Result<UserListItemResponse>.ValidationError("full name are required.");
            }

            var username = request.Username.Trim();
            var email = request.Email.Trim();

            var exists = await db.TblUsers
                .AsNoTracking()
                .AnyAsync(u => u.Username == username || u.Email == email, cancellationToken);

            if (exists)
            {
                return Result<UserListItemResponse>.Conflict("Username or email already exists.");
            }

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            var user = new TblUser
            {
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FullName = request.FullName.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.TblUsers.Add(user);
            await db.SaveChangesAsync(cancellationToken);

            if (request.RoleId.HasValue)
            {
                var roleExists = await db.TblRoles
                    .AsNoTracking()
                    .AnyAsync(r => r.Id == request.RoleId.Value, cancellationToken);

                if (!roleExists)
                {
                    return Result<UserListItemResponse>.NotFound("Role not found.");
                }

                db.TblUserRoles.Add(new TblUserRole
                {
                    UserId = user.Id,
                    RoleId = request.RoleId.Value,
                    WarehouseId = request.WarehouseId
                });
                await db.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            return Result<UserListItemResponse>.Success(
                new UserListItemResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt
                },
                "User created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateUserAsync => Unexpected error");
            return Result<UserListItemResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> UpdateUserIsActiveStatusAsync(
        int userId,
        UpdateUserStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await db.TblUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user is null)
            {
                return Result<bool>.NotFound("User not found.");
            }

            user.IsActive = request.IsActive;
            await db.SaveChangesAsync(cancellationToken);
            cache.Remove(PermissionAuthorizationHandler.CacheKey(userId));

            return Result<bool>.Success(true, "User status updated.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateUserStatusAsync => Unexpected error for UserId {UserId}", userId);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<bool>> AssignUserRoleAsync(
        int userId,
        AssignUserRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userExists = await db.TblUsers.AsNoTracking().AnyAsync(u => u.Id == userId, cancellationToken);
            if (!userExists)
            {
                return Result<bool>.NotFound("User not found.");
            }

            var roleExists = await db.TblRoles.AsNoTracking().AnyAsync(r => r.Id == request.RoleId, cancellationToken);
            if (!roleExists)
            {
                return Result<bool>.NotFound("Role not found.");
            }

            if (request.WarehouseId.HasValue)
            {
                var warehouseExists = await db.TblWarehouses.AsNoTracking()
                    .AnyAsync(w => w.Id == request.WarehouseId.Value, cancellationToken);

                if (!warehouseExists)
                {
                    return Result<bool>.NotFound("Warehouse not found.");
                }
            }

            var alreadyAssigned = await db.TblUserRoles.AsNoTracking().AnyAsync(
                ur => ur.UserId == userId && ur.RoleId == request.RoleId && ur.WarehouseId == request.WarehouseId,
                cancellationToken);

            if (alreadyAssigned)
            {
                return Result<bool>.Conflict("Role is already assigned to this user for the specified warehouse.");
            }

            db.TblUserRoles.Add(new TblUserRole
            {
                UserId = userId,
                RoleId = request.RoleId,
                WarehouseId = request.WarehouseId
            });

            await db.SaveChangesAsync(cancellationToken);
            cache.Remove(PermissionAuthorizationHandler.CacheKey(userId));

            return Result<bool>.Success(true, "Role assigned successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] AssignUserRoleAsync => Unexpected error for UserId {UserId}", userId);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<RoleResponse>>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var roles = await db.TblRoles
                .AsNoTracking()
                .OrderByDescending(r => r.Id)
                .ToListAsync(cancellationToken);

            var allPermissions = await db.TblPermissions
                .AsNoTracking()
                .Select(p => new { p.Id, p.Module })
                .ToListAsync(cancellationToken);
            var permModuleById = allPermissions.ToDictionary(p => p.Id, p => p.Module ?? string.Empty);
            var totalModules = allPermissions
                .Select(p => p.Module ?? string.Empty)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
            if (totalModules == 0) totalModules = 1;

            var rolePerms = await db.TblRolePermissions
                .AsNoTracking()
                .Select(rp => new { rp.RoleId, rp.PermissionId })
                .ToListAsync(cancellationToken);

            var userCounts = await db.TblUserRoles
                .AsNoTracking()
                .GroupBy(ur => ur.RoleId)
                .Select(g => new { RoleId = g.Key, Count = g.Select(x => x.UserId).Distinct().Count() })
                .ToDictionaryAsync(x => x.RoleId, x => x.Count, cancellationToken);

            var items = roles.Select(r =>
            {
                var rPerms = rolePerms.Where(rp => rp.RoleId == r.Id).ToList();
                var modCount = rPerms
                    .Select(rp => permModuleById.GetValueOrDefault(rp.PermissionId, string.Empty))
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count();

                return new RoleResponse
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    PermissionCount = rPerms.Count,
                    ModuleCount = modCount,
                    TotalModuleCount = totalModules,
                    AssignedUserCount = userCounts.GetValueOrDefault(r.Id, 0)
                };
            }).ToList();

            return Result<IReadOnlyList<RoleResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetRolesAsync => Unexpected error");
            return Result<IReadOnlyList<RoleResponse>>.SystemError();
        }
    }

    public async Task<Result<RoleResponse>> CreateRoleAsync(
        CreateRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<RoleResponse>.ValidationError("Role name is required.");
            }

            var name = request.Name.Trim();
            var exists = await db.TblRoles.AsNoTracking().AnyAsync(r => r.Name == name, cancellationToken);
            if (exists)
            {
                return Result<RoleResponse>.Conflict("Role name already exists.");
            }

            var role = new TblRole
            {
                Name = name,
                Description = request.Description?.Trim()
            };

            db.TblRoles.Add(role);
            await db.SaveChangesAsync(cancellationToken);

            return Result<RoleResponse>.Success(
                new RoleResponse
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description
                },
                "Role created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateRoleAsync => Unexpected error");
            return Result<RoleResponse>.SystemError();
        }
    }

    public async Task<Result<RoleResponse>> UpdateRoleAsync(
        int roleId,
        UpdateRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<RoleResponse>.ValidationError("Role name is required.");
            }

            var role = await db.TblRoles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);
            if (role is null)
            {
                return Result<RoleResponse>.NotFound("Role not found.");
            }

            var name = request.Name.Trim();
            var exists = await db.TblRoles.AsNoTracking()
                .AnyAsync(r => r.Id != roleId && r.Name.ToLower() == name.ToLower(), cancellationToken);
            if (exists)
            {
                return Result<RoleResponse>.Conflict("Role name already exists.");
            }

            role.Name = name;
            role.Description = request.Description?.Trim();
            await db.SaveChangesAsync(cancellationToken);

            return Result<RoleResponse>.Success(
                new RoleResponse
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description
                },
                "Role updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateRoleAsync => Unexpected error for RoleId {RoleId}", roleId);
            return Result<RoleResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> DeleteRoleAsync(int roleId, CancellationToken cancellationToken = default)
    {
        try
        {
            var role = await db.TblRoles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);
            if (role is null)
            {
                return Result<bool>.NotFound("Role not found.");
            }

            var hasUsers = await db.TblUserRoles.AsNoTracking().AnyAsync(ur => ur.RoleId == roleId, cancellationToken);
            if (hasUsers)
            {
                return Result<bool>.Conflict("Cannot delete a role that is assigned to users.");
            }

            var rolePerms = await db.TblRolePermissions.Where(rp => rp.RoleId == roleId).ToListAsync(cancellationToken);
            db.TblRolePermissions.RemoveRange(rolePerms);
            db.TblRoles.Remove(role);
            await db.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Role deleted.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] DeleteRoleAsync => Unexpected error for RoleId {RoleId}", roleId);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<bool>> AssignRolePermissionsAsync(
        int roleId,
        AssignRolePermissionsRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var roleExists = await db.TblRoles.AsNoTracking().AnyAsync(r => r.Id == roleId, cancellationToken);
            if (!roleExists)
            {
                return Result<bool>.NotFound("Role not found.");
            }

            var distinctPermissionIds = request.PermissionIds.Distinct().ToList();
            if (distinctPermissionIds.Count > 0)
            {
                var validCount = await db.TblPermissions
                    .AsNoTracking()
                    .CountAsync(p => distinctPermissionIds.Contains(p.Id), cancellationToken);

                if (validCount != distinctPermissionIds.Count)
                {
                    return Result<bool>.ValidationError("One or more permission IDs are invalid.");
                }
            }

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            var existing = await db.TblRolePermissions
                .Where(rp => rp.RoleId == roleId)
                .ToListAsync(cancellationToken);

            db.TblRolePermissions.RemoveRange(existing);

            foreach (var permissionId in distinctPermissionIds)
            {
                db.TblRolePermissions.Add(new TblRolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var affectedUserIds = await db.TblUserRoles
                .AsNoTracking()
                .Where(ur => ur.RoleId == roleId)
                .Select(ur => ur.UserId)
                .Distinct()
                .ToListAsync(cancellationToken);

            foreach (var affectedUserId in affectedUserIds)
            {
                cache.Remove(PermissionAuthorizationHandler.CacheKey(affectedUserId));
            }

            return Result<bool>.Success(true, "Role permissions updated.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] AssignRolePermissionsAsync => Unexpected error for RoleId {RoleId}", roleId);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<UserListItemResponse>> UpdateUserAsync(
        int userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await db.TblUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user is null) return Result<UserListItemResponse>.NotFound("User not found.");

            if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<UserListItemResponse>.ValidationError("Full name and email are required.");
            }

            user.FullName = request.FullName.Trim();
            user.Email = request.Email.Trim();
            user.IsActive = request.IsActive;

            if (request.RoleId.HasValue && request.RoleId.Value > 0)
            {
                var existingRoles = await db.TblUserRoles.Where(ur => ur.UserId == userId).ToListAsync(cancellationToken);
                db.TblUserRoles.RemoveRange(existingRoles);
                db.TblUserRoles.Add(new TblUserRole
                {
                    UserId = userId,
                    RoleId = request.RoleId.Value,
                    WarehouseId = request.WarehouseId
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            cache.Remove(PermissionAuthorizationHandler.CacheKey(userId));

            var roleName = request.RoleId.HasValue
                ? await db.TblRoles.AsNoTracking().Where(r => r.Id == request.RoleId.Value).Select(r => r.Name).FirstOrDefaultAsync(cancellationToken)
                : null;
            var whName = request.WarehouseId.HasValue
                ? await db.TblWarehouses.AsNoTracking().Where(w => w.Id == request.WarehouseId.Value).Select(w => w.Name).FirstOrDefaultAsync(cancellationToken)
                : null;

            return Result<UserListItemResponse>.Success(new UserListItemResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                RoleId = request.RoleId,
                RoleName = roleName,
                WarehouseId = request.WarehouseId,
                WarehouseName = whName
            }, "User updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateUserAsync => Unexpected error for UserId {UserId}", userId);
            return Result<UserListItemResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> DeleteUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await db.TblUsers.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user is null) return Result<bool>.NotFound("User not found.");

            var userRoles = await db.TblUserRoles.Where(ur => ur.UserId == userId).ToListAsync(cancellationToken);
            var tokens = await db.TblRefreshTokens.Where(t => t.UserId == userId).ToListAsync(cancellationToken);
            db.TblUserRoles.RemoveRange(userRoles);
            db.TblRefreshTokens.RemoveRange(tokens);
            db.TblUsers.Remove(user);
            await db.SaveChangesAsync(cancellationToken);
            cache.Remove(PermissionAuthorizationHandler.CacheKey(userId));

            return Result<bool>.Success(true, "User deleted successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] DeleteUserAsync => Unexpected error for UserId {UserId}", userId);
            return Result<bool>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<int>>> GetRolePermissionsAsync(int roleId, CancellationToken cancellationToken = default)
    {
        try
        {
            var ids = await db.TblRolePermissions
                .AsNoTracking()
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .ToListAsync(cancellationToken);
            return Result<IReadOnlyList<int>>.Success(ids);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetRolePermissionsAsync => Unexpected error for RoleId {RoleId}", roleId);
            return Result<IReadOnlyList<int>>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<PermissionResponse>>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var permissions = await db.TblPermissions
                .AsNoTracking()
                .OrderBy(p => p.Module)
                .ThenBy(p => p.Code)
                .Select(p => new PermissionResponse
                {
                    Id = p.Id,
                    MenuId = p.MenuId,
                    Code = p.Code,
                    Module = p.Module
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<PermissionResponse>>.Success(permissions);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetPermissionsAsync => Unexpected error");
            return Result<IReadOnlyList<PermissionResponse>>.SystemError();
        }
    }

    public async Task<Result<IReadOnlyList<MenuItemResponse>>> GetMenusAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var menus = await db.TblMenus
                .AsNoTracking()
                .OrderBy(m => m.SortOrder)
                .Select(m => new MenuItemResponse
                {
                    Id = m.Id,
                    ParentId = m.ParentId,
                    Code = m.Code,
                    Title = m.Title,
                    RoutePath = m.RoutePath,
                    Icon = m.Icon,
                    SortOrder = m.SortOrder,
                    IsActive = m.IsActive
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<MenuItemResponse>>.Success(menus);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetMenusAsync => Unexpected error");
            return Result<IReadOnlyList<MenuItemResponse>>.SystemError();
        }
    }
}
