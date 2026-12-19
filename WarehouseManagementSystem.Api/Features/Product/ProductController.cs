using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;

namespace WarehouseManagementSystem.Api.Features.Product;

[Authorize]
[Route("api/products")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HasPermission("product:view")]
    [HttpGet]
    public async Task<ActionResult<Result<ProductPagedResponse>>> GetProducts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await productService.GetProductsAsync(pageNumber, pageSize, search, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:view")]
    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<Result<ProductResponse>>> GetProductByBarcode(
        string barcode,
        CancellationToken cancellationToken)
    {
        var result = await productService.GetProductByBarcodeAsync(barcode, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost]
    public async Task<ActionResult<Result<ProductResponse>>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await productService.CreateProductAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<ProductResponse>>> UpdateProduct(
        int id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await productService.UpdateProductAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpPost("{id:int}/uom-conversions")]
    public async Task<ActionResult<Result<UomConversionResponse>>> AddUomConversion(
        int id,
        [FromBody] CreateUomConversionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await productService.AddUomConversionAsync(id, request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HasPermission("product:manage")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<bool>>> DeleteProduct(int id, CancellationToken cancellationToken)
    {
        var result = await productService.DeleteProductAsync(id, cancellationToken);
        return this.ToActionResult(result);
    }
}
