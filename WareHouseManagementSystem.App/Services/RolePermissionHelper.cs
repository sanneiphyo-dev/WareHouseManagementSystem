using System.Text.RegularExpressions;
using WarehouseManagementSystem.Api.Features.Admin;

namespace WareHouseManagementSystem.App.Services;

public enum RoleCrudAction
{
    Create,
    Read,
    Update,
    Delete
}

public sealed class ModulePermissionRow(string moduleName)
{
    public string ModuleName { get; } = moduleName;

    private readonly Dictionary<RoleCrudAction, List<PermissionResponse>> _map = new()
    {
        [RoleCrudAction.Create] = [],
        [RoleCrudAction.Read] = [],
        [RoleCrudAction.Update] = [],
        [RoleCrudAction.Delete] = []
    };

    public IEnumerable<PermissionResponse> AllPermissions => _map.Values.SelectMany(x => x);

    public void Add(RoleCrudAction action, PermissionResponse perm)
    {
        if (!_map[action].Any(x => x.Id == perm.Id))
        {
            _map[action].Add(perm);
        }
    }

    public IReadOnlyList<PermissionResponse> GetPermissions(RoleCrudAction action) => _map[action];
}

public static class RolePermissionHelper
{
    public static List<ModulePermissionRow> BuildModuleRows(IEnumerable<PermissionResponse> permissions)
    {
        var orderedModules = new[] { "Dashboard", "Warehouse", "Master Data", "Inbound", "Inventory", "Outbound", "RBAC" };
        var grouped = permissions
            .GroupBy(p => NormalizeModule(p.Module, p.Code))
            .ToDictionary(g => g.Key, g => g.ToList());

        var rows = new List<ModulePermissionRow>();
        foreach (var mod in orderedModules)
        {
            if (!grouped.TryGetValue(mod, out var perms)) continue;
            var row = new ModulePermissionRow(mod);
            foreach (var p in perms)
            {
                row.Add(ClassifyAction(p.Code), p);
            }
            rows.Add(row);
        }

        foreach (var kv in grouped.Where(k => !orderedModules.Contains(k.Key)))
        {
            var row = new ModulePermissionRow(kv.Key);
            foreach (var p in kv.Value)
            {
                row.Add(ClassifyAction(p.Code), p);
            }
            rows.Add(row);
        }

        return rows;
    }

    public static bool IsAdminRole(RoleResponse role)
        => role.Name.Contains("Admin", StringComparison.OrdinalIgnoreCase);

    public static string HumanizeRoleName(string name)
        => Regex.Replace(name.Trim(), "(?<!^)([A-Z])", " $1").Replace("  ", " ");

    private static string NormalizeModule(string? module, string code)
    {
        var c = code.ToLowerInvariant();
        if (c.StartsWith("user:") || c.StartsWith("role:") || c.StartsWith("menu:") || c.StartsWith("admin.")) return "RBAC";
        if (c.StartsWith("warehouse:") || c.StartsWith("location:") || c.StartsWith("zone:")) return "Warehouse";
        if (c.StartsWith("product:") || c.StartsWith("supplier:") || c.StartsWith("customer:") || c.StartsWith("category:") || c.StartsWith("uom:")) return "Master Data";
        if (c.StartsWith("po:") || c.StartsWith("grn:")) return "Inbound";
        if (c.StartsWith("inventory:")) return "Inventory";
        if (c.StartsWith("so:") || c.StartsWith("outbound:")) return "Outbound";
        if (c.StartsWith("dashboard:")) return "Dashboard";
        return string.IsNullOrWhiteSpace(module) ? "General" : HumanizeRoleName(module);
    }

    private static RoleCrudAction ClassifyAction(string code)
    {
        var c = code.ToLowerInvariant();
        if (c.EndsWith(":create") || c.EndsWith(".create")) return RoleCrudAction.Create;
        if (c.EndsWith(":delete") || c.EndsWith(":cancel") || c.EndsWith(":remove")) return RoleCrudAction.Delete;
        if (c.EndsWith(":edit") || c.EndsWith(":update") || c.EndsWith(":manage") || c.EndsWith(":approve") || c.EndsWith(":complete") || c.EndsWith(":assign-role") || c.EndsWith(":assign-permission"))
        {
            return RoleCrudAction.Update;
        }

        return RoleCrudAction.Read;
    }
}
