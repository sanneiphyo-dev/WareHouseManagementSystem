namespace WarehouseManagementSystem.Api.Features.Warehouse;

public class WarehouseResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateWarehouseRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
}

public class UpdateWarehouseRequest
{
    public string? Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}

public class ZoneResponse
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ZoneType { get; set; } = string.Empty;
}

public class CreateZoneRequest
{
    public int WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ZoneType { get; set; } = string.Empty;
}

public class UpdateZoneRequest
{
    public string? Code { get; set; }
    public int? WarehouseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ZoneType { get; set; } = string.Empty;
}

public class LocationResponse
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public int ZoneId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? ShelfLevel { get; set; }
    public string? Bin { get; set; }
    public decimal? MaxWeight { get; set; }
    public bool IsPickable { get; set; }
    public bool IsActive { get; set; }
}

public class CreateLocationRequest
{
    public int WarehouseId { get; set; }
    public int ZoneId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? ShelfLevel { get; set; }
    public string? Bin { get; set; }
    public decimal? MaxWeight { get; set; }
    public bool IsPickable { get; set; } = true;
}

public class UpdateLocationRequest
{
    public string? Code { get; set; }
    public int? WarehouseId { get; set; }
    public int? ZoneId { get; set; }
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? ShelfLevel { get; set; }
    public string? Bin { get; set; }
    public decimal? MaxWeight { get; set; }
    public bool IsPickable { get; set; }
    public bool IsActive { get; set; }
}
