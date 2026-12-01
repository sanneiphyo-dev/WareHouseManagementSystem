using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.UnitsOfMeasure;

public interface IUnitsOfMeasureService
{
    Task<Result<IReadOnlyList<UomResponse>>> GetUomsAsync(CancellationToken cancellationToken = default);
    Task<Result<UomResponse>> CreateUomAsync(CreateUomRequest request, CancellationToken cancellationToken = default);
}
