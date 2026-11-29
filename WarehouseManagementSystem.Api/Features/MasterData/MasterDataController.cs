using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.MasterData;

[Authorize]
[Route("api")]
[ApiController]
public class MasterDataController(IMasterDataService masterDataService) : ControllerBase
{
    [HasPermission("product:view")]
    [HttpGet("categories")]
    public async Task<ActionResult<Result<IReadOnlyList<CategoryResponse>>>> GetCategories(CancellationToken cancellationToken)
    {
        var result = await masterDataService.GetCategoriesAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost("categories")]
    public async Task<ActionResult<Result<CategoryResponse>>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.CreateCategoryAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:view")]
    [HttpGet("uoms")]
    public async Task<ActionResult<Result<IReadOnlyList<UomResponse>>>> GetUoms(CancellationToken cancellationToken)
    {
        var result = await masterDataService.GetUomsAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost("uoms")]
    public async Task<ActionResult<Result<UomResponse>>> CreateUom(
        [FromBody] CreateUomRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.CreateUomAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:view")]
    [HttpGet("products")]
    public async Task<ActionResult<Result<ProductPagedResponse>>> GetProducts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await masterDataService.GetProductsAsync(pageNumber, pageSize, search, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:view")]
    [HttpGet("products/barcode/{barcode}")]
    public async Task<ActionResult<Result<ProductResponse>>> GetProductByBarcode(
        string barcode,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.GetProductByBarcodeAsync(barcode, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost("products")]
    public async Task<ActionResult<Result<ProductResponse>>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.CreateProductAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPut("products/{id:int}")]
    public async Task<ActionResult<Result<ProductResponse>>> UpdateProduct(
        int id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.UpdateProductAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost("products/{id:int}/uom-conversions")]
    public async Task<ActionResult<Result<UomConversionResponse>>> AddUomConversion(
        int id,
        [FromBody] CreateUomConversionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.AddUomConversionAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("supplier:view")]
    [HttpGet("suppliers")]
    public async Task<ActionResult<Result<IReadOnlyList<SupplierResponse>>>> GetSuppliers(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var result = await masterDataService.GetSuppliersAsync(isActive, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("supplier:manage")]
    [HttpPost("suppliers")]
    public async Task<ActionResult<Result<SupplierResponse>>> CreateSupplier(
        [FromBody] CreateSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.CreateSupplierAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("supplier:manage")]
    [HttpPut("suppliers/{id:int}")]
    public async Task<ActionResult<Result<SupplierResponse>>> UpdateSupplier(
        int id,
        [FromBody] UpdateSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.UpdateSupplierAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("customer:view")]
    [HttpGet("customers")]
    public async Task<ActionResult<Result<IReadOnlyList<CustomerResponse>>>> GetCustomers(
        [FromQuery] bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var result = await masterDataService.GetCustomersAsync(isActive, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("customer:manage")]
    [HttpPost("customers")]
    public async Task<ActionResult<Result<CustomerResponse>>> CreateCustomer(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.CreateCustomerAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("customer:manage")]
    [HttpPut("customers/{id:int}")]
    public async Task<ActionResult<Result<CustomerResponse>>> UpdateCustomer(
        int id,
        [FromBody] UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await masterDataService.UpdateCustomerAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }
}
