using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Customer;

[Authorize]
[Route("api/customers")]
[ApiController]
public class CustomerController(ICustomerService customerService, AppDbContext db) : ControllerBase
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

    [HasPermission("customer:manage")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteCustomer(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblCustomers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Customer not found."));

        var hasSo = await db.TblOutboundOrders.AsNoTracking()
            .AnyAsync(o => o.CustomerId == id, cancellationToken);
        if (hasSo) return this.ToActionResult(Result<bool>.Conflict("Cannot delete customer with existing outbound orders."));

        db.TblCustomers.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Customer deleted."));
    }
}
