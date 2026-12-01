using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Customer;

[Authorize]
[Route("api/customers")]
[ApiController]
public class CustomerController(ICustomerService customerService) : ControllerBase
{
    [HasPermission("customer:view")]
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<CustomerResponse>>>> GetCustomers(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var result = await customerService.GetCustomersAsync(isActive, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("customer:manage")]
    [HttpPost]
    public async Task<ActionResult<Result<CustomerResponse>>> CreateCustomer(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await customerService.CreateCustomerAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("customer:manage")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<CustomerResponse>>> UpdateCustomer(
        int id,
        [FromBody] UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await customerService.UpdateCustomerAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }
}
