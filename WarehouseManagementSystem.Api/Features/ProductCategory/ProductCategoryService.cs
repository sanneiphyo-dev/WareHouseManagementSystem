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

            var trimmedName = request.Name.Trim();
            var duplicate = await db.TblCategories.AsNoTracking()
                .AnyAsync(c => c.Name.ToLower() == trimmedName.ToLower(), cancellationToken);
            if (duplicate)
            {
                return Result<CategoryResponse>.ValidationError("A category with this name already exists.");
            }

            var (resolvedParentId, parentError) = await ResolveAndValidateParentAsync(null, request.ParentId, cancellationToken);
            if (parentError is not null)
            {
                return parentError;
            }

            var entity = new TblCategory
            {
                ParentId = resolvedParentId,
                Name = trimmedName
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

    public async Task<Result<CategoryResponse>> UpdateCategoryAsync(
        int id,
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await db.TblCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<CategoryResponse>.NotFound("Category not found.");
            }

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<CategoryResponse>.ValidationError("Category name is required.");
            }

            var trimmedName = request.Name.Trim();
            var duplicate = await db.TblCategories.AsNoTracking()
                .AnyAsync(c => c.Id != id && c.Name.ToLower() == trimmedName.ToLower(), cancellationToken);
            if (duplicate)
            {
                return Result<CategoryResponse>.ValidationError("A category with this name already exists.");
            }

            var (resolvedParentId, parentError) = await ResolveAndValidateParentAsync(id, request.ParentId, cancellationToken);
            if (parentError is not null)
            {
                return parentError;
            }

            entity.Name = trimmedName;
            entity.ParentId = resolvedParentId;
            await db.SaveChangesAsync(cancellationToken);

            return Result<CategoryResponse>.Success(
                new CategoryResponse { Id = entity.Id, Name = entity.Name, ParentId = entity.ParentId },
                "Category updated.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] UpdateCategoryAsync => Unexpected error for Id {Id}", id);
            return Result<CategoryResponse>.SystemError();
        }
    }

    public async Task<Result<bool>> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await db.TblCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (entity is null)
            {
                return Result<bool>.NotFound("Category not found.");
            }

            var hasProducts = await db.TblProducts.AsNoTracking().AnyAsync(p => p.CategoryId == id, cancellationToken);
            var hasChildren = await db.TblCategories.AsNoTracking().AnyAsync(c => c.ParentId == id, cancellationToken);
            if (hasProducts || hasChildren)
            {
                return Result<bool>.ValidationError("Cannot delete this category because it is linked to existing products or subcategories.");
            }

            db.TblCategories.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Category deleted.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[WarehouseManagementSystem.Api] DeleteCategoryAsync => Unexpected error for Id {Id}", id);
            return Result<bool>.SystemError();
        }
    }

    private async Task<(int? ParentId, Result<CategoryResponse>? Error)> ResolveAndValidateParentAsync(
        int? currentCategoryId,
        int? requestedParentId,
        CancellationToken cancellationToken)
    {
        if (!requestedParentId.HasValue || requestedParentId.Value < 0)
        {
            return (null, Result<CategoryResponse>.ValidationError("Parent category is required."));
        }

        if (requestedParentId.Value == 0)
        {
            return (null, null);
        }

        var parentId = requestedParentId.Value;
        if (currentCategoryId.HasValue && parentId == currentCategoryId.Value)
        {
            return (null, Result<CategoryResponse>.ValidationError("A category cannot be its own parent."));
        }

        var allCategories = await db.TblCategories.AsNoTracking()
            .Select(c => new { c.Id, c.ParentId })
            .ToListAsync(cancellationToken);
        var parentMap = allCategories.ToDictionary(c => c.Id, c => c.ParentId);

        if (!parentMap.ContainsKey(parentId))
        {
            return (null, Result<CategoryResponse>.NotFound("Parent category not found."));
        }

        if (currentCategoryId.HasValue)
        {
            var cursor = (int?)parentId;
            var visited = new HashSet<int>();
            while (cursor.HasValue && visited.Add(cursor.Value))
            {
                if (cursor.Value == currentCategoryId.Value)
                {
                    return (null, Result<CategoryResponse>.ValidationError("Circular category hierarchy is not allowed."));
                }

                cursor = parentMap.GetValueOrDefault(cursor.Value);
            }
        }

        return (parentId, null);
    }
}
