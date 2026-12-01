using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Supplier;

public interface ISupplierService
{
    Task<Result<IReadOnlyList<SupplierResponse>>> GetSuppliersAsync(bool? isActive, CancellationToken cancellationToken = default);
    Task<Result<SupplierResponse>> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default);
    Task<Result<SupplierResponse>> UpdateSupplierAsync(int id, UpdateSupplierRequest request, CancellationToken cancellationToken = default);
}
