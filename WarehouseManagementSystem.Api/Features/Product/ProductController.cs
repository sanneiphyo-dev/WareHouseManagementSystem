using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Api.Common;
using WarehouseManagementSystem.Api.Features.Auth;
using WarehouseManagementSystem.Api.Features.MasterData;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Features.Product;

[Authorize]
[Route("api/products")]
[ApiController]
public class ProductController(IProductService productService, AppDbContext db) : ControllerBase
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
        var entity = await db.TblProducts.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (entity is null) return this.ToActionResult(Result<bool>.NotFound("Product not found."));

        var hasStock = await db.TblInventoryBalances.AsNoTracking()
            .AnyAsync(b => b.ProductId == id && b.QtyOnHand > 0, cancellationToken);
        if (hasStock) return this.ToActionResult(Result<bool>.Conflict("Cannot delete product with active inventory balances."));

        var inPo = await db.TblPurchaseOrderItems.AsNoTracking()
            .AnyAsync(i => i.ProductId == id, cancellationToken);
        if (inPo) return this.ToActionResult(Result<bool>.Conflict("Cannot delete product referenced in purchase orders."));

        db.TblProducts.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return this.ToActionResult(Result<bool>.Success(true, "Product deleted."));
    }
}
