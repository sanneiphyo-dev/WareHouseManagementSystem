using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Customer;

public class CustomerService(
    AppDbContext db,
    ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<Result<IReadOnlyList<CustomerResponse>>> GetCustomersAsync(
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = db.TblCustomers.AsNoTracking();
            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            var items = await query
                .OrderByDescending(c => c.Id)
                .Select(c => new CustomerResponse
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email,
                    ShippingAddress = c.ShippingAddress,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CustomerResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetCustomersAsync => Unexpected error");
            return Result<IReadOnlyList<CustomerResponse>>.SystemError();
        }
    }

    public async Task<Result<CustomerResponse>> CreateCustomerAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CustomerResponse>.ValidationError("Customer code and name are required.");
            }

            var code = request.Code.Trim().ToUpperInvariant();
            var exists = await db.TblCustomers.AsNoTracking().AnyAsync(c => c.Code == code, cancellationToken);
            if (exists)
            {
                return Result<CustomerResponse>.Conflict("Customer code already exists.");
            }

            var entity = new TblCustomer
            {
                Code = code,
                Name = request.Name.Trim(),
                Phone = request.Phone?.Trim(),
                Email = request.Email?.Trim(),
                ShippingAddress = request.ShippingAddress?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.TblCustomers.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<CustomerResponse>.Success(ToCustomerResponse(entity), "Customer created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateCustomerAsync => Unexpected error");
            return Result<CustomerResponse>.SystemError();
        }
    }

    public async Task<Result<CustomerResponse>> UpdateCustomerAsync(
        int id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CustomerResponse>.ValidationError("Customer name is required.");
            }

            var entity = await db.TblCustomers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<CustomerResponse>.NotFound("Customer not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim().ToUpperInvariant();
                if (!string.Equals(code, entity.Code, StringComparison.OrdinalIgnoreCase))
                {
                    var codeExists = await db.TblCustomers.AsNoTracking().AnyAsync(c => c.Id != id && c.Code == code, cancellationToken);
                    if (codeExists)
                    {
                        return Result<CustomerResponse>.Conflict("Customer code already exists.");
                    }

                    entity.Code = code;
                }
            }

            entity.Name = request.Name.Trim();
            entity.Phone = request.Phone?.Trim();
            entity.Email = request.Email?.Trim();
            entity.ShippingAddress = request.ShippingAddress?.Trim();
            entity.IsActive = request.IsActive;

            await db.SaveChangesAsync(cancellationToken);
            return Result<CustomerResponse>.Success(ToCustomerResponse(entity), "Customer updated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateCustomerAsync => Unexpected error for Id {Id}", id);
            return Result<CustomerResponse>.SystemError();
        }
    }

    private static CustomerResponse ToCustomerResponse(TblCustomer c) => new()
    {
        Id = c.Id,
        Code = c.Code,
        Name = c.Name,
        Phone = c.Phone,
        Email = c.Email,
        ShippingAddress = c.ShippingAddress,
        IsActive = c.IsActive,
        CreatedAt = c.CreatedAt
    };
}
