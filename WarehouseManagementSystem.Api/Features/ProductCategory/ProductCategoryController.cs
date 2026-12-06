using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.ProductCategory;

[Authorize]
[Route("api/categories")]
[ApiController]
public class ProductCategoryController(IProductCategoryService categoryService, AppDbContext db) : ControllerBase
{
    [HasPermission("product:view")]
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<CategoryResponse>>>> GetCategories(CancellationToken cancellationToken)
    {
        var result = await categoryService.GetCategoriesAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost]
    public async Task<ActionResult<Result<CategoryResponse>>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await categoryService.CreateCategoryAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<CategoryResponse>>> UpdateCategory(
        int id,
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await db.TblCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<CategoryResponse>.NotFound("Category not found."));
        if (string.IsNullOrWhiteSpace(request.Name)) return this.ToActionResult(Result<CategoryResponse>.ValidationError("Category name is required."));
        entity.Name = request.Name.Trim();
        entity.ParentId = request.ParentId;
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<CategoryResponse>.Success(new CategoryResponse { Id = entity.Id, Name = entity.Name, ParentId = entity.ParentId }, "Category updated."));
    }

    [HasPermission("product:manage")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        var entity = await db.TblCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Category not found."));
        var inUse = await db.TblProducts.AsNoTracking().AnyAsync(p => p.CategoryId == id, cancellationToken);
        if (inUse) return this.ToActionResult(Result<bool>.Conflict("Cannot delete category assigned to existing products."));
        db.TblCategories.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Category deleted."));
    }
}
