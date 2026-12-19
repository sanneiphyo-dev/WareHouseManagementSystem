using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.ProductCategory;

public interface IProductCategoryService
{
    Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Result<CategoryResponse>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<CategoryResponse>> UpdateCategoryAsync(int id, CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
}
