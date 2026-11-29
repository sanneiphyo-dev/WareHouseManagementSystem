using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.MasterData;

public interface IMasterDataService
{
    Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<Result<CategoryResponse>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<UomResponse>>> GetUomsAsync(CancellationToken cancellationToken = default);
    Task<Result<UomResponse>> CreateUomAsync(CreateUomRequest request, CancellationToken cancellationToken = default);

    Task<Result<ProductPagedResponse>> GetProductsAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> GetProductByBarcodeAsync(string barcode, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default);
    Task<Result<UomConversionResponse>> AddUomConversionAsync(int productId, CreateUomConversionRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SupplierResponse>>> GetSuppliersAsync(bool? isActive, CancellationToken cancellationToken = default);
    Task<Result<SupplierResponse>> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default);
    Task<Result<SupplierResponse>> UpdateSupplierAsync(int id, UpdateSupplierRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CustomerResponse>>> GetCustomersAsync(bool? isActive, CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<Result<CustomerResponse>> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken cancellationToken = default);
}
