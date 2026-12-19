using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Product;

public interface IProductService
{
    Task<Result<ProductPagedResponse>> GetProductsAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> GetProductByBarcodeAsync(string barcode, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default);
    Task<Result<UomConversionResponse>> AddUomConversionAsync(int productId, CreateUomConversionRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteProductAsync(int id, CancellationToken cancellationToken = default);
}
