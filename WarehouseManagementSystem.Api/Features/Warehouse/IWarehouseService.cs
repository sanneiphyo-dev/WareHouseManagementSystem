using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Warehouse;

public interface IWarehouseService
{
    Task<Result<IReadOnlyList<WarehouseResponse>>> GetWarehousesAsync(bool? isActive, CancellationToken cancellationToken = default);
    Task<Result<WarehouseResponse>> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default);
    Task<Result<WarehouseResponse>> UpdateWarehouseAsync(int id, UpdateWarehouseRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ZoneResponse>>> GetZonesAsync(int? warehouseId = null, CancellationToken cancellationToken = default);
    Task<Result<ZoneResponse>> CreateZoneAsync(CreateZoneRequest request, CancellationToken cancellationToken = default);
    Task<Result<ZoneResponse>> UpdateZoneAsync(int id, UpdateZoneRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LocationResponse>>> GetLocationsAsync(int? warehouseId = null, int? zoneId = null, bool? isPickable = null, CancellationToken cancellationToken = default);
    Task<Result<LocationResponse>> CreateLocationAsync(CreateLocationRequest request, CancellationToken cancellationToken = default);
    Task<Result<LocationResponse>> UpdateLocationAsync(int id, UpdateLocationRequest request, CancellationToken cancellationToken = default);
}
