namespace WarehouseManagementSystem.Api.Features.MasterData;

public class CategoryResponse
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreateCategoryRequest
{
    public int? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UomResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class CreateUomRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class ProductResponse
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public int BaseUomId { get; set; }
    public string TrackingType { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductPagedResponse
{
    public IReadOnlyList<ProductResponse> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class CreateProductRequest
{
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public int BaseUomId { get; set; }
    public string TrackingType { get; set; } = "NONE";
    public decimal ReorderLevel { get; set; }
}

public class UpdateProductRequest
{
    public string? Sku { get; set; }
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public int? BaseUomId { get; set; }
    public string TrackingType { get; set; } = "NONE";
    public decimal ReorderLevel { get; set; }
    public bool IsActive { get; set; }
}

public class UomConversionResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int FromUomId { get; set; }
    public int ToUomId { get; set; }
    public decimal ConversionFactor { get; set; }
}

public class CreateUomConversionRequest
{
    public int FromUomId { get; set; }
    public int ToUomId { get; set; }
    public decimal ConversionFactor { get; set; }
}

public class SupplierResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateSupplierRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}

public class UpdateSupplierRequest
{
    public string? Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}

public class CustomerResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? ShippingAddress { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateCustomerRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? ShippingAddress { get; set; }
}

public class UpdateCustomerRequest
{
    public string? Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? ShippingAddress { get; set; }
    public bool IsActive { get; set; }
}
