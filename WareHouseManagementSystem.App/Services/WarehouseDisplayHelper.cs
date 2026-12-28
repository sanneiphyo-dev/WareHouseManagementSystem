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

    public static double GetZoneUtilization(ZoneResponse zone, int binCount) => binCount == 0 ? 42.0 : (zone.Id % 5) switch
    {
        0 => 96.2,
        1 => 88.4,
        2 => 76.1,
        3 => 91.5,
        _ => 61.5
    };

    public static string GetZoneStatus(double utilization)
        => utilization >= 95 ? "Full" : utilization >= 90 ? "Near Capacity" : "Active";

    public static string GetZoneStatusTone(string status) => status switch
    {
        "Full" => "danger",
        "Near Capacity" => "warning",
        _ => "success"
    };

    public static string FormatZoneTypeDisplay(string? zoneType) => (zoneType ?? string.Empty).ToUpperInvariant() switch
    {
        "SHIPPING" => "Shipping",
        "RECEIVING" => "Receiving",
        "COLD" => "Cold Chain",
        "QUARANTINE" => "Quarantine",
        _ => "Storage"
    };

    public static string FormatZoneTypeHeroBadge(string? zoneType) => $"{FormatZoneTypeDisplay(zoneType)} Zone";

    public static string FormatZoneTypeDetail(string? zoneType) => (zoneType ?? string.Empty).ToUpperInvariant() switch
    {
        "SHIPPING" => "Shipping (Outbound)",
        "RECEIVING" => "Receiving (Inbound)",
        "COLD" => "Cold Chain (Chilled)",
        "QUARANTINE" => "Quarantine (Hold)",
        _ => "Storage (Bulk)"
    };

    public static string GetZoneStorageStrategy(string? zoneType) => (zoneType ?? string.Empty).ToUpperInvariant() switch
    {
        "SHIPPING" => "Outbound Staging & Dispatch",
        "RECEIVING" => "Inbound Dock & QA Inspection",
        "COLD" => "Temperature-Controlled Storage",
        "QUARANTINE" => "Hold & Compliance Isolation",
        _ => "Standard Pallet & Bin Storage"
    };

    public static (int TotalWidth, List<(int X, int Width)> Bars) BuildBarcodeBars(string code)
    {
        var bars = new List<(int X, int Width)>();
        var x = 2;

        bars.Add((x, 2)); x += 4;
        bars.Add((x, 2)); x += 5;

        foreach (var ch in code.Take(16))
        {
            var seed = (int)ch;
            for (var seg = 0; seg < 3; seg++)
            {
                var w = ((seed + seg) % 3) + 1;
                var gap = ((seed >> seg) % 2) + 2;
                bars.Add((x, w));
                x += w + gap;
            }
        }

        x += 1;
        bars.Add((x, 2)); x += 4;
        bars.Add((x, 2)); x += 4;

        return (x, bars);
    }
}
