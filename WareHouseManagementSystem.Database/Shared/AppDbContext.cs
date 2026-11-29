using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WareHouseManagementSystem.Database.Shared;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblAuditLog> TblAuditLogs { get; set; }

    public virtual DbSet<TblCategory> TblCategories { get; set; }

    public virtual DbSet<TblCustomer> TblCustomers { get; set; }

    public virtual DbSet<TblCycleCount> TblCycleCounts { get; set; }

    public virtual DbSet<TblCycleCountItem> TblCycleCountItems { get; set; }

    public virtual DbSet<TblGoodsReceipt> TblGoodsReceipts { get; set; }

    public virtual DbSet<TblGoodsReceiptItem> TblGoodsReceiptItems { get; set; }

    public virtual DbSet<TblInventoryBalance> TblInventoryBalances { get; set; }

    public virtual DbSet<TblInventoryBatch> TblInventoryBatches { get; set; }

    public virtual DbSet<TblInventorySerial> TblInventorySerials { get; set; }

    public virtual DbSet<TblLocation> TblLocations { get; set; }

    public virtual DbSet<TblMenu> TblMenus { get; set; }

    public virtual DbSet<TblOutboundOrder> TblOutboundOrders { get; set; }

    public virtual DbSet<TblOutboundOrderItem> TblOutboundOrderItems { get; set; }

    public virtual DbSet<TblPermission> TblPermissions { get; set; }

    public virtual DbSet<TblPickList> TblPickLists { get; set; }

    public virtual DbSet<TblPickListItem> TblPickListItems { get; set; }

    public virtual DbSet<TblProduct> TblProducts { get; set; }

    public virtual DbSet<TblPurchaseOrder> TblPurchaseOrders { get; set; }

    public virtual DbSet<TblPurchaseOrderItem> TblPurchaseOrderItems { get; set; }

    public virtual DbSet<TblRefreshToken> TblRefreshTokens { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

    public virtual DbSet<TblRolePermission> TblRolePermissions { get; set; }

    public virtual DbSet<TblShipment> TblShipments { get; set; }

    public virtual DbSet<TblStockAdjustment> TblStockAdjustments { get; set; }

    public virtual DbSet<TblStockAdjustmentItem> TblStockAdjustmentItems { get; set; }

    public virtual DbSet<TblStockMovement> TblStockMovements { get; set; }

    public virtual DbSet<TblStockTransfer> TblStockTransfers { get; set; }

    public virtual DbSet<TblStockTransferItem> TblStockTransferItems { get; set; }

    public virtual DbSet<TblSupplier> TblSuppliers { get; set; }

    public virtual DbSet<TblUnitsOfMeasure> TblUnitsOfMeasures { get; set; }

    public virtual DbSet<TblUomConversion> TblUomConversions { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    public virtual DbSet<TblUserRole> TblUserRoles { get; set; }

    public virtual DbSet<TblWarehouse> TblWarehouses { get; set; }

    public virtual DbSet<TblZone> TblZones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=WarehouseManagementSystem;User Id=sa;Password=sasa@123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblAuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Audi__3214EC07921417D1");

            entity.ToTable("Tbl_AuditLogs");

            entity.HasIndex(e => e.CreatedAt, "IX_AuditLogs_CreatedAt");

            entity.HasIndex(e => new { e.EntityName, e.EntityId }, "IX_AuditLogs_Entity");

            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.EntityId).HasMaxLength(50);
            entity.Property(e => e.EntityName).HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(45);
        });

        modelBuilder.Entity<TblCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Cate__3214EC079CF3D919");

            entity.ToTable("Tbl_Categories");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TblCustomer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Cust__3214EC077F5C453D");

            entity.ToTable("Tbl_Customers");

            entity.HasIndex(e => e.Code, "UQ__Tbl_Cust__A25C5AA73191946D").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.ShippingAddress).HasMaxLength(255);
        });

        modelBuilder.Entity<TblCycleCount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Cycl__3214EC072E433472");

            entity.ToTable("Tbl_CycleCounts");

            entity.HasIndex(e => e.CountNumber, "UQ__Tbl_Cycl__BC624C36C4F813C1").IsUnique();

            entity.Property(e => e.CountNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<TblCycleCountItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Cycl__3214EC07F01EE2BF");

            entity.ToTable("Tbl_CycleCountItems");

            entity.HasIndex(e => e.CycleCountId, "IX_CycleCountItems_CycleCountId");

            entity.Property(e => e.CountedQty).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.SystemQty).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.VarianceQty)
                .HasComputedColumnSql("([CountedQty]-[SystemQty])", true)
                .HasColumnType("decimal(19, 4)");
        });

        modelBuilder.Entity<TblGoodsReceipt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Good__3214EC07B202C29B");

            entity.ToTable("Tbl_GoodsReceipts");

            entity.HasIndex(e => e.WarehouseId, "IX_GoodsReceipts_WarehouseId");

            entity.HasIndex(e => e.GrnNumber, "UQ__Tbl_Good__24E0A9FC092C2B76").IsUnique();

            entity.Property(e => e.GrnNumber).HasMaxLength(50);
            entity.Property(e => e.ReceivedAt).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<TblGoodsReceiptItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Good__3214EC07104D45CF");

            entity.ToTable("Tbl_GoodsReceiptItems");

            entity.HasIndex(e => e.GrnId, "IX_GoodsReceiptItems_GrnId");

            entity.Property(e => e.DamagedQty).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ReceivedQty).HasColumnType("decimal(18, 4)");
        });

        modelBuilder.Entity<TblInventoryBalance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Inve__3214EC0717FB4C1D");

            entity.ToTable("Tbl_InventoryBalances");

            entity.HasIndex(e => new { e.WarehouseId, e.ProductId }, "IX_InventoryBalances_Warehouse_Product");

            entity.HasIndex(e => new { e.WarehouseId, e.LocationId, e.ProductId, e.BatchId }, "UQ_Balance").IsUnique();

            entity.Property(e => e.QtyOnHand).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.QtyReserved).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TblInventoryBatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Inve__3214EC077D2F91FA");

            entity.ToTable("Tbl_InventoryBatches");

            entity.HasIndex(e => e.ExpiryDate, "IX_InventoryBatches_ExpiryDate");

            entity.HasIndex(e => new { e.ProductId, e.BatchNumber }, "UQ_Product_Batch").IsUnique();

            entity.Property(e => e.BatchNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<TblInventorySerial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Inve__3214EC078E7E66D4");

            entity.ToTable("Tbl_InventorySerials");

            entity.HasIndex(e => new { e.WarehouseId, e.ProductId }, "IX_InventorySerials_Warehouse_Product");

            entity.HasIndex(e => new { e.ProductId, e.SerialNumber }, "UQ_Product_Serial").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
        });

        modelBuilder.Entity<TblLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Loca__3214EC07B74E7F09");

            entity.ToTable("Tbl_Locations");

            entity.HasIndex(e => e.WarehouseId, "IX_Locations_WarehouseId");

            entity.HasIndex(e => new { e.WarehouseId, e.Code }, "UQ_Location_Code").IsUnique();

            entity.Property(e => e.Aisle).HasMaxLength(10);
            entity.Property(e => e.Bin).HasMaxLength(10);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsPickable).HasDefaultValue(true);
            entity.Property(e => e.MaxWeight).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Rack).HasMaxLength(10);
            entity.Property(e => e.ShelfLevel).HasMaxLength(10);
        });

        modelBuilder.Entity<TblMenu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Menu__3214EC070D19CEAC");

            entity.ToTable("Tbl_Menus");

            entity.HasIndex(e => e.ParentId, "IX_Menus_ParentId");

            entity.HasIndex(e => e.Code, "UQ__Tbl_Menu__A25C5AA71466755D").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoutePath).HasMaxLength(150);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<TblOutboundOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Outb__3214EC072D07A2FA");

            entity.ToTable("Tbl_OutboundOrders");

            entity.HasIndex(e => new { e.WarehouseId, e.Status }, "IX_OutboundOrders_Warehouse_Status");

            entity.HasIndex(e => e.OrderNumber, "UQ__Tbl_Outb__CAC5E7434FD306CD").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.OrderNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<TblOutboundOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Outb__3214EC070FDD396B");

            entity.ToTable("Tbl_OutboundOrderItems");

            entity.HasIndex(e => e.OrderId, "IX_OutboundOrderItems_OrderId");

            entity.Property(e => e.AllocatedQty).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.OrderedQty).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.PickedQty).HasColumnType("decimal(18, 4)");
        });

        modelBuilder.Entity<TblPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Perm__3214EC07B6634E50");

            entity.ToTable("Tbl_Permissions");

            entity.HasIndex(e => e.MenuId, "IX_Permissions_MenuId");

            entity.HasIndex(e => e.Code, "UQ__Tbl_Perm__A25C5AA768AF72AE").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(100);
            entity.Property(e => e.Module).HasMaxLength(50);
        });

        modelBuilder.Entity<TblPickList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Pick__3214EC075EBAEB9F");

            entity.ToTable("Tbl_PickLists");

            entity.HasIndex(e => new { e.AssignedTo, e.Status }, "IX_PickLists_AssignedTo_Status");

            entity.HasIndex(e => e.OrderId, "IX_PickLists_OrderId");

            entity.HasIndex(e => e.PickNumber, "UQ__Tbl_Pick__0C3D978293674FA7").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PickNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<TblPickListItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Pick__3214EC071A57E331");

            entity.ToTable("Tbl_PickListItems");

            entity.HasIndex(e => e.PickListId, "IX_PickListItems_PickListId");

            entity.Property(e => e.QtyPicked).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.QtyToPick).HasColumnType("decimal(18, 4)");
        });

        modelBuilder.Entity<TblProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Prod__3214EC0721B79617");

            entity.ToTable("Tbl_Products");

            entity.HasIndex(e => e.Barcode, "IX_Products_Barcode");

            entity.HasIndex(e => e.Sku, "UQ__Tbl_Prod__CA1FD3C54ACF7C3A").IsUnique();

            entity.Property(e => e.Barcode).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.ReorderLevel).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Sku).HasMaxLength(50);
            entity.Property(e => e.TrackingType)
                .HasMaxLength(20)
                .HasDefaultValue("NONE");
        });

        modelBuilder.Entity<TblPurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Purc__3214EC07D2313EE5");

            entity.ToTable("Tbl_PurchaseOrders");

            entity.HasIndex(e => new { e.WarehouseId, e.Status }, "IX_PurchaseOrders_Warehouse_Status");

            entity.HasIndex(e => e.PoNumber, "UQ__Tbl_Purc__E535215340A94D96").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.PoNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<TblPurchaseOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Purc__3214EC072C33C266");

            entity.ToTable("Tbl_PurchaseOrderItems");

            entity.HasIndex(e => e.PoId, "IX_PurchaseOrderItems_PoId");

            entity.Property(e => e.OrderedQty).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ReceivedQty).HasColumnType("decimal(18, 4)");
        });

        modelBuilder.Entity<TblRefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Refr__3214EC07CDFAD5FF");

            entity.ToTable("Tbl_RefreshTokens");

            entity.HasIndex(e => e.TokenHash, "IX_RefreshTokens_TokenHash");

            entity.HasIndex(e => e.UserId, "IX_RefreshTokens_UserId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.TokenHash).HasMaxLength(255);
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Role__3214EC0721116341");

            entity.ToTable("Tbl_Roles");

            entity.HasIndex(e => e.Name, "UQ__Tbl_Role__737584F6F9D18151").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblRolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId }).HasName("PK__Tbl_Role__6400A1A84279A223");

            entity.ToTable("Tbl_RolePermissions");
        });

        modelBuilder.Entity<TblShipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Ship__3214EC07BA67D3E0");

            entity.ToTable("Tbl_Shipments");

            entity.HasIndex(e => e.OrderId, "IX_Shipments_OrderId");

            entity.HasIndex(e => e.ShipmentNumber, "UQ__Tbl_Ship__E9244DF5B3AAB41B").IsUnique();

            entity.Property(e => e.Carrier).HasMaxLength(100);
            entity.Property(e => e.ShipmentNumber).HasMaxLength(50);
            entity.Property(e => e.ShippedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.TrackingNumber).HasMaxLength(100);
        });

        modelBuilder.Entity<TblStockAdjustment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Stoc__3214EC072248C1B0");

            entity.ToTable("Tbl_StockAdjustments");

            entity.HasIndex(e => e.AdjustmentNumber, "UQ__Tbl_Stoc__E2F09BA44CB7953A").IsUnique();

            entity.Property(e => e.AdjustmentNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ReasonCode).HasMaxLength(30);
            entity.Property(e => e.Remarks).HasMaxLength(500);
        });

        modelBuilder.Entity<TblStockAdjustmentItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Stoc__3214EC07AABC09F1");

            entity.ToTable("Tbl_StockAdjustmentItems");

            entity.HasIndex(e => e.AdjustmentId, "IX_StockAdjustmentItems_AdjustmentId");

            entity.Property(e => e.AdjustedQty).HasColumnType("decimal(18, 4)");
        });

        modelBuilder.Entity<TblStockMovement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Stoc__3214EC073FC035BE");

            entity.ToTable("Tbl_StockMovements");

            entity.HasIndex(e => e.CreatedAt, "IX_StockMovements_CreatedAt");

            entity.HasIndex(e => new { e.WarehouseId, e.ProductId }, "IX_StockMovements_Warehouse_Product");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.MovementType).HasMaxLength(20);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ReferenceType).HasMaxLength(50);
        });

        modelBuilder.Entity<TblStockTransfer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Stoc__3214EC076CB4EA40");

            entity.ToTable("Tbl_StockTransfers");

            entity.HasIndex(e => e.TransferNumber, "UQ__Tbl_Stoc__02A4FA0DF90B7B86").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.TransferNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<TblStockTransferItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Stoc__3214EC07CDDF0376");

            entity.ToTable("Tbl_StockTransferItems");

            entity.HasIndex(e => e.TransferId, "IX_StockTransferItems_TransferId");

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 4)");
        });

        modelBuilder.Entity<TblSupplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Supp__3214EC078C8605D2");

            entity.ToTable("Tbl_Suppliers");

            entity.HasIndex(e => e.Code, "UQ__Tbl_Supp__A25C5AA70540EA86").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<TblUnitsOfMeasure>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Unit__3214EC07B03F31E8");

            entity.ToTable("Tbl_UnitsOfMeasure");

            entity.HasIndex(e => e.Code, "UQ__Tbl_Unit__A25C5AA78C6BE94B").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblUomConversion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_UomC__3214EC072466BDEE");

            entity.ToTable("Tbl_UomConversions");

            entity.Property(e => e.ConversionFactor).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_User__3214EC07434926FD");

            entity.ToTable("Tbl_Users");

            entity.HasIndex(e => e.Username, "UQ__Tbl_User__536C85E41D83DDD2").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Tbl_User__A9D1053483F47B70").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<TblUserRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_User__3214EC073E93C338");

            entity.ToTable("Tbl_UserRoles");

            entity.HasIndex(e => e.UserId, "IX_UserRoles_UserId");

            entity.HasIndex(e => new { e.UserId, e.RoleId, e.WarehouseId }, "UQ_UserRole_Warehouse").IsUnique();
        });

        modelBuilder.Entity<TblWarehouse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Ware__3214EC07C6E1DE52");

            entity.ToTable("Tbl_Warehouses");

            entity.HasIndex(e => e.Code, "UQ__Tbl_Ware__A25C5AA76B3E16A1").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TblZone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Zone__3214EC0750E41D92");

            entity.ToTable("Tbl_Zones");

            entity.HasIndex(e => new { e.WarehouseId, e.Code }, "UQ_Zone_Code").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.ZoneType).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
