using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Customer;

public interface ICustomerService
{
    Task<Result<IReadOnlyList<CustomerResponse>>> GetCustomersAsync(bool? isActive, CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken cancellationToken = default);
}
