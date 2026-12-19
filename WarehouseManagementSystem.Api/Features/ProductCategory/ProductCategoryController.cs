using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.ProductCategory;

[Authorize]
[Route("api/categories")]
[ApiController]
public class ProductCategoryController(IProductCategoryService categoryService) : ControllerBase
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
        var result = await categoryService.UpdateCategoryAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        var result = await categoryService.DeleteCategoryAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }
}
