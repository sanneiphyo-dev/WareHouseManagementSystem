using WarehouseManagementSystem.Api.Features.Warehouse;

namespace WareHouseManagementSystem.App.Services;

public static class WarehouseDisplayHelper
{
    public static string InferRegion(WarehouseResponse warehouse)
    {
        var source = $"{warehouse.Name} {warehouse.Address} {warehouse.Code}";
        if (source.Contains("Mandalay", StringComparison.OrdinalIgnoreCase) || source.Contains("MDY", StringComparison.OrdinalIgnoreCase))
        {
            return "Mandalay";
        }
        if (source.Contains("Bago", StringComparison.OrdinalIgnoreCase) || source.Contains("BGO", StringComparison.OrdinalIgnoreCase))
        {
            return "Bago";
        }
        if (source.Contains("Naypyidaw", StringComparison.OrdinalIgnoreCase) || source.Contains("NPT", StringComparison.OrdinalIgnoreCase))
        {
            return "Naypyidaw";
        }

        return "Yangon";
    }

    public static int GetCapacityM3(WarehouseResponse warehouse) => 800 + (warehouse.Id % 4) * 400;

    public static double GetUtilization(WarehouseResponse warehouse) => !warehouse.IsActive ? 54.0 : (warehouse.Id % 3) switch
    {
        1 => 88.4,
        2 => 76.1,
        _ => 91.5
    };

    public static string GetAvatarText(string? code)
        => string.IsNullOrWhiteSpace(code)
            ? "WH"
            : code.Length >= 2 ? code[..2].ToUpperInvariant() : code.ToUpperInvariant();
}
