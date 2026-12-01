using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.ProductCategory;

public class ProductCategoryService(
    AppDbContext db,
    ILogger<ProductCategoryService> logger) : IProductCategoryService
{
    public async Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await db.TblCategories
                .AsNoTracking()
                .OrderByDescending(c => c.Id)
                .Select(c => new CategoryResponse { Id = c.Id, ParentId = c.ParentId, Name = c.Name })
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CategoryResponse>>.Success(items);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] GetCategoriesAsync => Unexpected error");
            return Result<IReadOnlyList<CategoryResponse>>.SystemError();
        }
    }

    public async Task<Result<CategoryResponse>> CreateCategoryAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CategoryResponse>.ValidationError("Category name is required.");
            }

            if (request.ParentId.HasValue)
            {
                var parentExists = await db.TblCategories.AsNoTracking()
                    .AnyAsync(c => c.Id == request.ParentId.Value, cancellationToken);
                if (!parentExists)
                {
                    return Result<CategoryResponse>.NotFound("Parent category not found.");
                }
            }

            var entity = new TblCategory
            {
                ParentId = request.ParentId,
                Name = request.Name.Trim()
            };

            db.TblCategories.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<CategoryResponse>.Success(
                new CategoryResponse { Id = entity.Id, ParentId = entity.ParentId, Name = entity.Name },
                "Category created successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] CreateCategoryAsync => Unexpected error");
            return Result<CategoryResponse>.SystemError();
        }
    }
}
