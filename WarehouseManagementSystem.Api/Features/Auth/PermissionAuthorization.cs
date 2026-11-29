using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Auth;

[AttributeUsage(AttributeTargets.Class)]
public  class PermissionModuleAttribute(string module) : Attribute
{
    public string Module { get; } = module;
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public  class HasPermissionAttribute(string permission) : AuthorizeAttribute(policy: $"{PolicyPrefix}{permission}")
{
    public const string PolicyPrefix = "PERMISSION:";
    public string Permission { get; } = permission;
}

public  class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}

public  class PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(HasPermissionAttribute.PolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var permission = policyName[HasPermissionAttribute.PolicyPrefix.Length..];
            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permission))
                .Build();
        }

        return await base.GetPolicyAsync(policyName);
    }
}

public  class PermissionAuthorizationHandler(
    IServiceScopeFactory scopeFactory,
    IMemoryCache cache) : AuthorizationHandler<PermissionRequirement>
{
    public static string CacheKey(int userId) => $"rbac:permissions:{userId}";

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        var requiredPermission = ResolveRequiredPermission(context, requirement.Permission);
        if (string.IsNullOrWhiteSpace(requiredPermission))
        {
            return;
        }

        var permissions = await cache.GetOrCreateAsync(CacheKey(userId), async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var roleIds = await db.TblUserRoles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .Distinct()
                .ToListAsync();

            if (roleIds.Count == 0)
            {
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }

            var permissionIds = await db.TblRolePermissions
                .AsNoTracking()
                .Where(rp => roleIds.Contains(rp.RoleId))
                .Select(rp => rp.PermissionId)
                .Distinct()
                .ToListAsync();

            var codes = await db.TblPermissions
                .AsNoTracking()
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => p.Code)
                .ToListAsync();

            return new HashSet<string>(codes, StringComparer.OrdinalIgnoreCase);
        });

        if (permissions is not null && permissions.Contains(requiredPermission))
        {
            context.Succeed(requirement);
        }
    }

    private static string? ResolveRequiredPermission(AuthorizationHandlerContext context, string permission)
    {
        if (permission.Contains(':'))
        {
            return permission;
        }

        if (context.Resource is HttpContext httpContext)
        {
            var moduleAttribute = httpContext.GetEndpoint()?.Metadata.GetMetadata<PermissionModuleAttribute>();
            if (moduleAttribute is not null && !string.IsNullOrWhiteSpace(moduleAttribute.Module))
            {
                return $"{moduleAttribute.Module}:{permission}";
            }
        }

        return permission;
    }
}
