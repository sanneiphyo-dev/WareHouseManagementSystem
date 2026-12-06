using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WareHouseManagementSystem.Database.Shared;
using WareHouseManagementSystem.Database.Shared.Model;

namespace WarehouseManagementSystem.Api.Common;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, ILogger logger, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        // 1. TblRoles
        if (!await db.TblRoles.AnyAsync(ct))
        {
            db.TblRoles.AddRange(
                new TblRole { Name = "Admin", Description = "Full system & RBAC access across all warehouses" },
                new TblRole { Name = "Warehouse Manager", Description = "Warehouse operations, inbound, outbound & inventory management" },
                new TblRole { Name = "Receiving Clerk", Description = "Receiving, purchase orders, goods receipts & put-away" },
                new TblRole { Name = "Picker", Description = "Picking, packing, bin transfers & stock lookups" }
            );
            await db.SaveChangesAsync(ct);
        }

        var roles = await db.TblRoles.ToListAsync(ct);
        var adminRole = roles.FirstOrDefault(r => r.Name.Contains("Admin", StringComparison.OrdinalIgnoreCase)) ?? roles[0];
        var managerRole = roles.FirstOrDefault(r => r.Name.Contains("Manager", StringComparison.OrdinalIgnoreCase)) ?? adminRole;
        var viewerRole = roles.FirstOrDefault(r => r.Name.Contains("Picker", StringComparison.OrdinalIgnoreCase) || r.Name.Contains("Viewer", StringComparison.OrdinalIgnoreCase)) ?? adminRole;

        // 2. TblUsers
        if (!await db.TblUsers.AnyAsync(ct))
        {
            var defaultHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
            db.TblUsers.AddRange(
                new TblUser { Username = "admin", Email = "sann.eipgyo@apexwms.com", PasswordHash = defaultHash, FullName = "Sann Ei Phyo", IsActive = true, CreatedAt = now.AddDays(-120) },
                new TblUser { Username = "aung.koko", Email = "aung.koko@apexwms.com", PasswordHash = defaultHash, FullName = "Aung Ko Ko", IsActive = true, CreatedAt = now.AddDays(-90) },
                new TblUser { Username = "thura.nyein", Email = "thura.nyein@apexwms.com", PasswordHash = defaultHash, FullName = "Thura Nyein", IsActive = true, CreatedAt = now.AddDays(-65) },
                new TblUser { Username = "khin.hnin", Email = "khin.hnin@apexwms.com", PasswordHash = defaultHash, FullName = "Khin Hnin", IsActive = true, CreatedAt = now.AddDays(-40) },
                new TblUser { Username = "may.phyo", Email = "may.phyo@apexwms.com", PasswordHash = defaultHash, FullName = "May Phyo", IsActive = true, CreatedAt = now.AddDays(-15) }
            );
            await db.SaveChangesAsync(ct);
        }

        var users = await db.TblUsers.ToListAsync(ct);
        var primaryUser = users.FirstOrDefault(u => u.Username == "admin") ?? users[0];

        // 3. TblWarehouses
        if (!await db.TblWarehouses.AnyAsync(ct))
        {
            db.TblWarehouses.AddRange(
                new TblWarehouse { Code = "WH-YGN-01", Name = "Yangon Central Hub", Address = "No. 42, MICT Park, Thingangyun, Yangon", IsActive = true, CreatedAt = now.AddDays(-180) },
                new TblWarehouse { Code = "WH-MDY-01", Name = "Mandalay Regional Whse", Address = "Plot 18, Industrial Zone 2, Pyigyidagun, Mandalay", IsActive = true, CreatedAt = now.AddDays(-140) },
                new TblWarehouse { Code = "WH-TLW-02", Name = "Thilawa Port Logistics", Address = "Zone B, Thilawa SEZ, Thanlyin, Yangon", IsActive = false, CreatedAt = now.AddDays(-110) },
                new TblWarehouse { Code = "WH-BGO-01", Name = "Bago Distribution Center", Address = "Yangon-Mandalay Hwy Km 48, Bago", IsActive = true, CreatedAt = now.AddDays(-80) },
                new TblWarehouse { Code = "WH-YGN-02", Name = "North Dagon Depot", Address = "No. 9, Shwe Pinlon Industrial Estate, Yangon", IsActive = true, CreatedAt = now.AddDays(-55) },
                new TblWarehouse { Code = "WH-NPT-01", Name = "Naypyidaw Logistics", Address = "Dekkhina Thiri Logistics Park, Naypyidaw", IsActive = true, CreatedAt = now.AddDays(-30) }
            );
            await db.SaveChangesAsync(ct);
        }

        var warehouses = await db.TblWarehouses.ToListAsync(ct);
        var wh1 = warehouses[0];
        var wh2 = warehouses.Count > 1 ? warehouses[1] : wh1;

        // 4. TblUserRoles
        if (!await db.TblUserRoles.AnyAsync(ct))
        {
            var userRoles = new List<TblUserRole>
            {
                new() { UserId = primaryUser.Id, RoleId = adminRole.Id, WarehouseId = null }
            };
            for (var i = 1; i < users.Count; i++)
            {
                var rId = i <= 2 ? managerRole.Id : viewerRole.Id;
                userRoles.Add(new TblUserRole { UserId = users[i].Id, RoleId = rId, WarehouseId = wh1.Id });
            }
            db.TblUserRoles.AddRange(userRoles);
            await db.SaveChangesAsync(ct);
        }

        // 5. TblMenus
        if (!await db.TblMenus.AnyAsync(ct))
        {
            var mOverview = new TblMenu { Code = "OVERVIEW", Title = "Overview", RoutePath = "/", Icon = "bi-speedometer2", SortOrder = 1, IsActive = true };
            var mOps = new TblMenu { Code = "OPERATIONS", Title = "Operations", RoutePath = null, Icon = "bi-boxes", SortOrder = 2, IsActive = true };
            var mSys = new TblMenu { Code = "SYSTEM", Title = "System", RoutePath = null, Icon = "bi-shield-lock", SortOrder = 3, IsActive = true };
            db.TblMenus.AddRange(mOverview, mOps, mSys);
            await db.SaveChangesAsync(ct);

            db.TblMenus.AddRange(
                new TblMenu { ParentId = mOps.Id, Code = "WAREHOUSES", Title = "Warehouses", RoutePath = "/warehouses", Icon = "bi-building", SortOrder = 1, IsActive = true },
                new TblMenu { ParentId = mOps.Id, Code = "ZONES", Title = "Zones Directory", RoutePath = "/zones", Icon = "bi-boxes", SortOrder = 2, IsActive = true },
                new TblMenu { ParentId = mOps.Id, Code = "LOCATIONS", Title = "Locations & Bin Map", RoutePath = "/locations", Icon = "bi-geo-alt", SortOrder = 3, IsActive = true },
                new TblMenu { ParentId = mOps.Id, Code = "INVENTORY", Title = "Inventory & Stock", RoutePath = "/inventory/balances", Icon = "bi-boxes", SortOrder = 4, IsActive = true },
                new TblMenu { ParentId = mSys.Id, Code = "USERS", Title = "Users & RBAC", RoutePath = "/admin/users", Icon = "bi-people", SortOrder = 1, IsActive = true },
                new TblMenu { ParentId = mSys.Id, Code = "AUDIT", Title = "Audit Logs", RoutePath = "/audit-logs", Icon = "bi-file-earmark-text", SortOrder = 2, IsActive = true },
                new TblMenu { ParentId = mSys.Id, Code = "SETTINGS", Title = "System Settings", RoutePath = "/settings", Icon = "bi-gear", SortOrder = 3, IsActive = true }
            );
            await db.SaveChangesAsync(ct);
        }

        var firstMenuId = (await db.TblMenus.FirstAsync(ct)).Id;

        // 6. TblPermissions
        if (!await db.TblPermissions.AnyAsync(ct))
        {
            var permDefs = new (string Code, string Module)[]
            {
                ("warehouse:view", "Warehouses"), ("warehouse:manage", "Warehouses"),
                ("location:view", "Locations"), ("location:manage", "Locations"),
                ("inventory:view", "Inventory"), ("inventory:ledger", "Inventory"),
                ("product:view", "Products"), ("product:manage", "Products"),
                ("supplier:view", "Suppliers"), ("supplier:manage", "Suppliers"),
                ("customer:view", "Customers"), ("customer:manage", "Customers"),
                ("po:view", "Inbound"), ("po:create", "Inbound"), ("po:approve", "Inbound"), ("po:cancel", "Inbound"),
                ("grn:view", "Inbound"), ("grn:create", "Inbound"), ("grn:complete", "Inbound"),
                ("user:view", "Users"), ("user:create", "Users"), ("user:edit", "Users"), ("user:assign-role", "Users"), ("admin.users.create", "Users"),
                ("role:view", "Users"), ("role:create", "Users"), ("role:assign-permission", "Users"),
                ("menu:view", "System")
            };

            db.TblPermissions.AddRange(permDefs.Select(p => new TblPermission
            {
                Code = p.Code,
                Module = p.Module,
                MenuId = firstMenuId
            }));
            await db.SaveChangesAsync(ct);
        }

        var permissions = await db.TblPermissions.ToListAsync(ct);

        // 7. TblRolePermissions
        if (!await db.TblRolePermissions.AnyAsync(ct))
        {
            var rps = new List<TblRolePermission>();
            foreach (var p in permissions)
            {
                rps.Add(new TblRolePermission { RoleId = adminRole.Id, PermissionId = p.Id });
                if (managerRole.Id != adminRole.Id && !p.Code.StartsWith("role:") && !p.Code.StartsWith("user:create"))
                {
                    rps.Add(new TblRolePermission { RoleId = managerRole.Id, PermissionId = p.Id });
                }
                if (viewerRole.Id != adminRole.Id && p.Code.EndsWith(":view"))
                {
                    rps.Add(new TblRolePermission { RoleId = viewerRole.Id, PermissionId = p.Id });
                }
            }
            db.TblRolePermissions.AddRange(rps);
            await db.SaveChangesAsync(ct);
        }

        // 8. TblRefreshTokens
        if (!await db.TblRefreshTokens.AnyAsync(ct))
        {
            var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("seed-refresh-token-demo")));
            db.TblRefreshTokens.Add(new TblRefreshToken
            {
                UserId = primaryUser.Id,
                TokenHash = tokenHash,
                ExpiresAt = now.AddDays(7),
                CreatedAt = now
            });
            await db.SaveChangesAsync(ct);
        }

        // 9. TblZones
        if (!await db.TblZones.AnyAsync(ct))
        {
            var zones = new List<TblZone>();
            foreach (var wh in warehouses)
            {
                zones.Add(new TblZone { WarehouseId = wh.Id, Code = $"ZN-{wh.Code[^2..]}-A01", Name = "High-Bay Bulk Storage A01", ZoneType = "STORAGE" });
                zones.Add(new TblZone { WarehouseId = wh.Id, Code = $"ZN-{wh.Code[^2..]}-B04", Name = "Cold Chain Storage B04", ZoneType = "COLD" });
                zones.Add(new TblZone { WarehouseId = wh.Id, Code = $"ZN-{wh.Code[^2..]}-P01", Name = "Fast-Pick Zone P01", ZoneType = "SHIPPING" });
                zones.Add(new TblZone { WarehouseId = wh.Id, Code = $"ZN-{wh.Code[^2..]}-S01", Name = "Inbound Staging S01", ZoneType = "RECEIVING" });
            }
            db.TblZones.AddRange(zones);
            await db.SaveChangesAsync(ct);
        }

        var allZones = await db.TblZones.ToListAsync(ct);
        var wh1Zones = allZones.Where(z => z.WarehouseId == wh1.Id).ToList();
        var z1 = wh1Zones.FirstOrDefault() ?? allZones[0];

        // 10. TblLocations (ensure at least 20 realistic locations across Aisles A-D, Racks R1-R4, Levels L1-L3)
        var existingLocationCount = await db.TblLocations.CountAsync(ct);
        if (existingLocationCount < 20)
        {
            var existingCodes = (await db.TblLocations.AsNoTracking().Select(l => l.Code).ToListAsync(ct))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var locs = new List<TblLocation>();
            var mockSpecs = new (string Aisle, string Rack, string Level, string Bin, decimal MaxWeight, bool Pickable, bool Active, int ZoneIdx)[]
            {
                ("A", "R1", "L1", "01", 1500m, true,  true,  0),
                ("A", "R1", "L2", "02", 1200m, true,  true,  0),
                ("A", "R2", "L1", "03", 1500m, true,  true,  0),
                ("A", "R2", "L3", "04", 1000m, true,  false, 0), // Blocked
                ("A", "R3", "L1", "05", 1500m, true,  true,  2),
                ("B", "R1", "L1", "01", 1200m, true,  true,  1),
                ("B", "R1", "L2", "02", 1200m, true,  true,  1),
                ("B", "R2", "L1", "03", 1400m, true,  true,  1),
                ("B", "R2", "L2", "04", 1400m, true,  false, 1), // Blocked
                ("B", "R3", "L3", "05", 900m,  true,  true,  2),
                ("C", "R1", "L1", "01", 2000m, false, true,  0),
                ("C", "R2", "L2", "02", 2000m, false, true,  0),
                ("C", "R3", "L1", "03", 1800m, false, true,  3),
                ("C", "R4", "L2", "04", 1800m, false, true,  3),
                ("C", "R4", "L3", "05", 1200m, false, false, 3), // Blocked
                ("D", "R1", "L1", "01", 1100m, true,  true,  2),
                ("D", "R2", "L2", "02", 1100m, true,  true,  2),
                ("D", "R3", "L1", "03", 1300m, true,  true,  2),
                ("D", "R4", "L2", "04", 1300m, true,  true,  3),
                ("D", "R4", "L3", "05", 1000m, true,  true,  3)
            };

            foreach (var spec in mockSpecs)
            {
                var code = $"{spec.Aisle}-{spec.Rack}-{spec.Level}-{spec.Bin}";
                if (existingCodes.Contains(code)) continue;
                var zone = wh1Zones.Count > 0 ? wh1Zones[spec.ZoneIdx % wh1Zones.Count] : z1;
                locs.Add(new TblLocation
                {
                    WarehouseId = wh1.Id,
                    ZoneId = zone.Id,
                    Code = code,
                    Aisle = spec.Aisle,
                    Rack = spec.Rack,
                    ShelfLevel = spec.Level,
                    Bin = spec.Bin,
                    MaxWeight = spec.MaxWeight,
                    IsPickable = spec.Pickable,
                    IsActive = spec.Active
                });
                existingCodes.Add(code);
            }

            if (wh2.Id != wh1.Id)
            {
                var z2 = allZones.FirstOrDefault(z => z.WarehouseId == wh2.Id) ?? z1;
                if (!existingCodes.Contains("MDY-A-R1-L1"))
                    locs.Add(new TblLocation { WarehouseId = wh2.Id, ZoneId = z2.Id, Code = "MDY-A-R1-L1", Aisle = "A", Rack = "R1", ShelfLevel = "L1", Bin = "01", MaxWeight = 1200m, IsPickable = true, IsActive = true });
                if (!existingCodes.Contains("MDY-A-R1-L2"))
                    locs.Add(new TblLocation { WarehouseId = wh2.Id, ZoneId = z2.Id, Code = "MDY-A-R1-L2", Aisle = "A", Rack = "R1", ShelfLevel = "L2", Bin = "02", MaxWeight = 1200m, IsPickable = true, IsActive = true });
            }

            if (locs.Count > 0)
            {
                db.TblLocations.AddRange(locs);
                await db.SaveChangesAsync(ct);
            }
        }

        var locations = await db.TblLocations.ToListAsync(ct);
        var loc1 = locations[0];
        var loc2 = locations.Count > 1 ? locations[1] : loc1;
        var loc3 = locations.Count > 2 ? locations[2] : loc1;
        var loc4 = locations.Count > 3 ? locations[3] : loc1;
        var loc5 = locations.Count > 4 ? locations[4] : loc1;

        // 11. TblCategories
        if (!await db.TblCategories.AnyAsync(ct))
        {
            db.TblCategories.AddRange(
                new TblCategory { Name = "Material Handling" },
                new TblCategory { Name = "Storage Systems" },
                new TblCategory { Name = "Hardware & Parts" },
                new TblCategory { Name = "Electrical & Lighting" },
                new TblCategory { Name = "Safety Gear" },
                new TblCategory { Name = "Packaging" }
            );
            await db.SaveChangesAsync(ct);
        }

        var categories = await db.TblCategories.ToListAsync(ct);

        // 12. TblUnitsOfMeasure
        if (!await db.TblUnitsOfMeasures.AnyAsync(ct))
        {
            db.TblUnitsOfMeasures.AddRange(
                new TblUnitsOfMeasure { Code = "PCS", Name = "Pieces" },
                new TblUnitsOfMeasure { Code = "BOX", Name = "Box (20 pcs)" },
                new TblUnitsOfMeasure { Code = "CTN", Name = "Master Carton" },
                new TblUnitsOfMeasure { Code = "PLT", Name = "Euro Pallet" }
            );
            await db.SaveChangesAsync(ct);
        }

        var uoms = await db.TblUnitsOfMeasures.ToListAsync(ct);
        var uomPcs = uoms.FirstOrDefault(u => u.Code == "PCS") ?? uoms[0];
        var uomBox = uoms.FirstOrDefault(u => u.Code == "BOX") ?? uoms[0];

        // 13. TblProducts
        if (!await db.TblProducts.AnyAsync(ct))
        {
            db.TblProducts.AddRange(
                new TblProduct { Sku = "SKU-2048-A", Barcode = "8850001020481", Name = "Industrial Pallet Jack (Heavy Duty)", CategoryId = categories[0].Id, BaseUomId = uomPcs.Id, TrackingType = "SERIAL", ReorderLevel = 50m, IsActive = true, CreatedAt = now.AddDays(-90) },
                new TblProduct { Sku = "SKU-3194-M", Barcode = "8850001031944", Name = "Heavy Duty Steel Shelving Bracket", CategoryId = categories[1 % categories.Count].Id, BaseUomId = uomPcs.Id, TrackingType = "NONE", ReorderLevel = 200m, IsActive = true, CreatedAt = now.AddDays(-80) },
                new TblProduct { Sku = "SKU-1049-P", Barcode = "8850001010499", Name = "Polyurethane Caster Wheels (6-inch)", CategoryId = categories[2 % categories.Count].Id, BaseUomId = uomPcs.Id, TrackingType = "NONE", ReorderLevel = 400m, IsActive = true, CreatedAt = now.AddDays(-70) },
                new TblProduct { Sku = "SKU-4902-Z", Barcode = "8850001049024", Name = "LED Warehouse Highbay Luminaire", CategoryId = categories[3 % categories.Count].Id, BaseUomId = uomPcs.Id, TrackingType = "BATCH", ReorderLevel = 50m, IsActive = true, CreatedAt = now.AddDays(-60) },
                new TblProduct { Sku = "SKU-7521-T", Barcode = "8850001075214", Name = "Nitrile Work Gloves (Box of 100)", CategoryId = categories[4 % categories.Count].Id, BaseUomId = uomBox.Id, TrackingType = "BATCH", ReorderLevel = 1000m, IsActive = true, CreatedAt = now.AddDays(-45) },
                new TblProduct { Sku = "SKU-1124-E", Barcode = "8850001011243", Name = "Corrugated Shipping Boxes (Bulk 50pk)", CategoryId = categories[5 % categories.Count].Id, BaseUomId = uomBox.Id, TrackingType = "NONE", ReorderLevel = 200m, IsActive = true, CreatedAt = now.AddDays(-30) }
            );
            await db.SaveChangesAsync(ct);
        }

        var products = await db.TblProducts.ToListAsync(ct);
        var prod1 = products[0];
        var prod2 = products.Count > 1 ? products[1] : prod1;
        var prod3 = products.Count > 2 ? products[2] : prod1;
        var prod4 = products.Count > 3 ? products[3] : prod1;
        var prod5 = products.Count > 4 ? products[4] : prod1;

        // 14. TblUomConversions
        if (!await db.TblUomConversions.AnyAsync(ct) && uomBox.Id != uomPcs.Id)
        {
            db.TblUomConversions.Add(new TblUomConversion
            {
                ProductId = prod5.Id,
                FromUomId = uomBox.Id,
                ToUomId = uomPcs.Id,
                ConversionFactor = 100m
            });
            await db.SaveChangesAsync(ct);
        }

        // 15. TblSuppliers
        if (!await db.TblSuppliers.AnyAsync(ct))
        {
            db.TblSuppliers.AddRange(
                new TblSupplier { Code = "SUP-YGN-01", Name = "Myanmar Industrial Supply Co.", Phone = "+95 9 4200 1122", Email = "orders@mmindustrial.com", Address = "Hlaing Tharyar Industrial Zone, Yangon", IsActive = true, CreatedAt = now.AddDays(-120) },
                new TblSupplier { Code = "SUP-SGP-02", Name = "ASEAN Material Handling Pte Ltd", Phone = "+65 6789 4321", Email = "sales@aseanmh.sg", Address = "Jurong Port Rd, Singapore", IsActive = true, CreatedAt = now.AddDays(-90) },
                new TblSupplier { Code = "SUP-BKK-03", Name = "Siam Packaging & Safety Corp", Phone = "+66 2 555 8899", Email = "export@siampack.co.th", Address = "Bangna-Trad Hwy, Bangkok", IsActive = true, CreatedAt = now.AddDays(-60) }
            );
            await db.SaveChangesAsync(ct);
        }

        var suppliers = await db.TblSuppliers.ToListAsync(ct);

        // 16. TblCustomers
        if (!await db.TblCustomers.AnyAsync(ct))
        {
            db.TblCustomers.AddRange(
                new TblCustomer { Code = "CUS-001", Name = "Yangon Logistics Ltd.", Phone = "+95 9 7700 8899", Email = "receiving@ygnlogistics.com", ShippingAddress = "Port Terminal 3, Ahlone, Yangon", IsActive = true, CreatedAt = now.AddDays(-100) },
                new TblCustomer { Code = "CUS-002", Name = "Golden Land Retail Group", Phone = "+95 9 5123 4567", Email = "dc@goldenland.mm", ShippingAddress = "Pyay Rd, Mayangone, Yangon", IsActive = true, CreatedAt = now.AddDays(-75) },
                new TblCustomer { Code = "CUS-003", Name = "Upper Myanmar Hardware Co.", Phone = "+95 2 403 9988", Email = "procurement@uppermm.com", ShippingAddress = "78th St, Chanayethazan, Mandalay", IsActive = true, CreatedAt = now.AddDays(-45) }
            );
            await db.SaveChangesAsync(ct);
        }

        var customers = await db.TblCustomers.ToListAsync(ct);

        // 17. TblInventoryBatches
        if (!await db.TblInventoryBatches.AnyAsync(ct))
        {
            var today = DateOnly.FromDateTime(now);
            db.TblInventoryBatches.AddRange(
                new TblInventoryBatch { ProductId = prod4.Id, BatchNumber = "LOT-2026-0842", ManufactureDate = today.AddDays(-60), ExpiryDate = today.AddDays(300) },
                new TblInventoryBatch { ProductId = prod5.Id, BatchNumber = "LOT-2026-0915", ManufactureDate = today.AddDays(-90), ExpiryDate = today.AddDays(20) }
            );
            await db.SaveChangesAsync(ct);
        }

        var batches = await db.TblInventoryBatches.ToListAsync(ct);
        var batch1 = batches[0];

        // 18. TblInventorySerials
        if (!await db.TblInventorySerials.AnyAsync(ct))
        {
            db.TblInventorySerials.AddRange(
                new TblInventorySerial { ProductId = prod1.Id, SerialNumber = "SN-PJ-2026-0001", WarehouseId = wh1.Id, LocationId = loc1.Id, BatchId = null, Status = 1, CreatedAt = now.AddDays(-15) },
                new TblInventorySerial { ProductId = prod1.Id, SerialNumber = "SN-PJ-2026-0002", WarehouseId = wh1.Id, LocationId = loc1.Id, BatchId = null, Status = 1, CreatedAt = now.AddDays(-14) }
            );
            await db.SaveChangesAsync(ct);
        }

        // 19. TblInventoryBalances (cover Occupied, Reserved, and leave some locations Available/Blocked)
        if (await db.TblInventoryBalances.CountAsync(ct) < 8)
        {
            var activeLocs = locations.Where(l => l.IsActive).ToList();
            var existingLocIds = (await db.TblInventoryBalances.AsNoTracking().Select(b => b.LocationId).ToListAsync(ct)).ToHashSet();
            var seedBalances = new List<TblInventoryBalance>();
            var sampleProducts = new[] { prod1, prod2, prod3, prod4, prod5 };
            for (var i = 0; i < Math.Min(10, activeLocs.Count); i++)
            {
                var loc = activeLocs[i];
                if (existingLocIds.Contains(loc.Id)) continue;
                var prod = sampleProducts[i % sampleProducts.Length];
                var qty = 120m + (i * 85m);
                var reserved = (i % 3 == 1) ? qty : (i % 2 == 0 ? 40m : 0m);
                seedBalances.Add(new TblInventoryBalance
                {
                    WarehouseId = loc.WarehouseId,
                    LocationId = loc.Id,
                    ProductId = prod.Id,
                    BatchId = prod.TrackingType == "BATCH" ? batch1.Id : null,
                    QtyOnHand = qty,
                    QtyReserved = reserved
                });
            }
            if (seedBalances.Count > 0)
            {
                db.TblInventoryBalances.AddRange(seedBalances);
                await db.SaveChangesAsync(ct);
            }
        }

        // 20. TblPurchaseOrders & TblPurchaseOrderItems
        if (!await db.TblPurchaseOrders.AnyAsync(ct))
        {
            var today = DateOnly.FromDateTime(now);
            var po1 = new TblPurchaseOrder { PoNumber = "PO-2026-0411", SupplierId = suppliers[0].Id, WarehouseId = wh1.Id, Status = 4, ExpectedDate = today.AddDays(-5), CreatedBy = primaryUser.Id, CreatedAt = now.AddDays(-10) };
            var po2 = new TblPurchaseOrder { PoNumber = "PO-2026-0412", SupplierId = suppliers[1 % suppliers.Count].Id, WarehouseId = wh1.Id, Status = 2, ExpectedDate = today.AddDays(3), CreatedBy = primaryUser.Id, CreatedAt = now.AddDays(-2) };
            db.TblPurchaseOrders.AddRange(po1, po2);
            await db.SaveChangesAsync(ct);

            db.TblPurchaseOrderItems.AddRange(
                new TblPurchaseOrderItem { PoId = po1.Id, ProductId = prod1.Id, OrderedQty = 500m, ReceivedQty = 500m },
                new TblPurchaseOrderItem { PoId = po2.Id, ProductId = prod4.Id, OrderedQty = 200m, ReceivedQty = 0m }
            );
            await db.SaveChangesAsync(ct);
        }

        var pos = await db.TblPurchaseOrders.ToListAsync(ct);

        // 21. TblGoodsReceipts & TblGoodsReceiptItems
        if (!await db.TblGoodsReceipts.AnyAsync(ct))
        {
            var grn1 = new TblGoodsReceipt { GrnNumber = "GRN-2026-0842", PoId = pos[0].Id, WarehouseId = wh1.Id, Status = 2, ReceivedBy = primaryUser.Id, ReceivedAt = now.AddHours(-2) };
            db.TblGoodsReceipts.Add(grn1);
            await db.SaveChangesAsync(ct);

            db.TblGoodsReceiptItems.Add(new TblGoodsReceiptItem
            {
                GrnId = grn1.Id,
                ProductId = prod1.Id,
                BatchId = null,
                ReceivedQty = 500m,
                DamagedQty = 0m,
                DestinationLocationId = loc1.Id
            });
            await db.SaveChangesAsync(ct);
        }

        // 22. TblOutboundOrders & TblOutboundOrderItems
        if (!await db.TblOutboundOrders.AnyAsync(ct))
        {
            var do1 = new TblOutboundOrder { OrderNumber = "DO-4910", CustomerId = customers[0].Id, WarehouseId = wh1.Id, Status = 3, CreatedBy = primaryUser.Id, CreatedAt = now.AddDays(-3) };
            db.TblOutboundOrders.Add(do1);
            await db.SaveChangesAsync(ct);

            db.TblOutboundOrderItems.Add(new TblOutboundOrderItem
            {
                OrderId = do1.Id,
                ProductId = prod2.Id,
                OrderedQty = 120m,
                AllocatedQty = 120m,
                PickedQty = 120m
            });
            await db.SaveChangesAsync(ct);
        }

        var outboundOrders = await db.TblOutboundOrders.ToListAsync(ct);

        // 23. TblPickLists & TblPickListItems
        if (!await db.TblPickLists.AnyAsync(ct))
        {
            var pick1 = new TblPickList { PickNumber = "PK-2026-0192", OrderId = outboundOrders[0].Id, AssignedTo = primaryUser.Id, Status = 2, CreatedAt = now.AddDays(-2) };
            db.TblPickLists.Add(pick1);
            await db.SaveChangesAsync(ct);

            db.TblPickListItems.Add(new TblPickListItem
            {
                PickListId = pick1.Id,
                ProductId = prod2.Id,
                BatchId = null,
                LocationId = loc2.Id,
                QtyToPick = 120m,
                QtyPicked = 120m
            });
            await db.SaveChangesAsync(ct);
        }

        // 24. TblShipments
        if (!await db.TblShipments.AnyAsync(ct))
        {
            db.TblShipments.Add(new TblShipment
            {
                ShipmentNumber = "SHP-2026-0301",
                OrderId = outboundOrders[0].Id,
                Carrier = "Yangon Express Freight",
                TrackingNumber = "YEF-99881122MM",
                ShippedBy = primaryUser.Id,
                ShippedAt = now.AddHours(-6)
            });
            await db.SaveChangesAsync(ct);
        }

        // 25. TblStockTransfers & TblStockTransferItems
        if (!await db.TblStockTransfers.AnyAsync(ct))
        {
            var tr1 = new TblStockTransfer { TransferNumber = "TR-2026-0088", FromWarehouseId = wh1.Id, ToWarehouseId = wh2.Id, Status = 2, CreatedBy = primaryUser.Id, CreatedAt = now.AddDays(-4) };
            db.TblStockTransfers.Add(tr1);
            await db.SaveChangesAsync(ct);

            db.TblStockTransferItems.Add(new TblStockTransferItem
            {
                TransferId = tr1.Id,
                ProductId = prod3.Id,
                BatchId = null,
                FromLocationId = loc3.Id,
                ToLocationId = loc2.Id,
                Quantity = 100m
            });
            await db.SaveChangesAsync(ct);
        }

        // 26. TblStockAdjustments & TblStockAdjustmentItems
        if (!await db.TblStockAdjustments.AnyAsync(ct))
        {
            var adj1 = new TblStockAdjustment { AdjustmentNumber = "ADJ-2026-0041", WarehouseId = wh1.Id, ReasonCode = "CYCLE_COUNT", Remarks = "Verified bin count variance", Status = 2, CreatedBy = primaryUser.Id, ApprovedBy = primaryUser.Id, ApprovedAt = now.AddDays(-1), CreatedAt = now.AddDays(-1) };
            db.TblStockAdjustments.Add(adj1);
            await db.SaveChangesAsync(ct);

            db.TblStockAdjustmentItems.Add(new TblStockAdjustmentItem
            {
                AdjustmentId = adj1.Id,
                ProductId = prod4.Id,
                BatchId = batch1.Id,
                LocationId = loc4.Id,
                AdjustedQty = -6m
            });
            await db.SaveChangesAsync(ct);
        }

        // 27. TblCycleCounts & TblCycleCountItems
        if (!await db.TblCycleCounts.AnyAsync(ct))
        {
            var cc1 = new TblCycleCount { CountNumber = "CC-2026-0115", WarehouseId = wh1.Id, Status = 2, CreatedBy = primaryUser.Id, CreatedAt = now.AddDays(-1) };
            db.TblCycleCounts.Add(cc1);
            await db.SaveChangesAsync(ct);

            db.TblCycleCountItems.Add(new TblCycleCountItem
            {
                CycleCountId = cc1.Id,
                ProductId = prod4.Id,
                BatchId = batch1.Id,
                LocationId = loc4.Id,
                SystemQty = 30m,
                CountedQty = 24m,
                VarianceQty = -6m
            });
            await db.SaveChangesAsync(ct);
        }

        // 28. TblStockMovements (7 days of realistic Inbound & Outbound movements for the Overview chart & Audit Logs)
        if (!await db.TblStockMovements.AnyAsync(ct))
        {
            var movements = new List<TblStockMovement>();
            var inboundVolumes = new[] { 620m, 1310m, 880m, 1560m, 980m, 2140m, 1420m };
            var outboundVolumes = new[] { 460m, 920m, 680m, 1080m, 670m, 1340m, 1180m };

            for (var i = 0; i < 7; i++)
            {
                var ts = now.AddDays(-(6 - i)).AddHours(-2);
                movements.Add(new TblStockMovement
                {
                    WarehouseId = wh1.Id,
                    ProductId = prod1.Id,
                    BatchId = null,
                    FromLocationId = null,
                    ToLocationId = loc1.Id,
                    MovementType = "IN",
                    Quantity = inboundVolumes[i],
                    ReferenceType = "GRN",
                    ReferenceId = 840 + i,
                    CreatedBy = primaryUser.Id,
                    CreatedAt = ts
                });

                movements.Add(new TblStockMovement
                {
                    WarehouseId = wh1.Id,
                    ProductId = prod2.Id,
                    BatchId = null,
                    FromLocationId = loc2.Id,
                    ToLocationId = null,
                    MovementType = "OUT",
                    Quantity = outboundVolumes[i],
                    ReferenceType = "DO",
                    ReferenceId = 4905 + i,
                    CreatedBy = primaryUser.Id,
                    CreatedAt = ts.AddMinutes(35)
                });
            }

            movements.Add(new TblStockMovement
            {
                WarehouseId = wh1.Id,
                ProductId = prod4.Id,
                BatchId = batch1.Id,
                FromLocationId = loc4.Id,
                ToLocationId = loc4.Id,
                MovementType = "ADJUSTMENT",
                Quantity = 6m,
                ReferenceType = "ADJ",
                ReferenceId = 41,
                CreatedBy = primaryUser.Id,
                CreatedAt = now.AddHours(-1)
            });

            db.TblStockMovements.AddRange(movements);
            await db.SaveChangesAsync(ct);
        }

        // 29. TblAuditLogs
        if (!await db.TblAuditLogs.AnyAsync(ct))
        {
            db.TblAuditLogs.AddRange(
                new TblAuditLog
                {
                    UserId = primaryUser.Id,
                    Action = "Warehouse.Update",
                    EntityName = "TblWarehouse",
                    EntityId = wh1.Id.ToString(),
                    OldValues = "{\"capacity_m3\": 1400, \"status\": \"ApproachingLimit\"}",
                    NewValues = "{\"capacity_m3\": 1600, \"status\": \"Optimal\"}",
                    IpAddress = "127.0.0.1",
                    CreatedAt = now.AddMinutes(-12)
                },
                new TblAuditLog
                {
                    UserId = primaryUser.Id,
                    Action = "RBAC.PermissionsUpdate",
                    EntityName = "TblRolePermission",
                    EntityId = managerRole.Id.ToString(),
                    OldValues = "{\"role\": \"Manager\"}",
                    NewValues = "{\"role\": \"Manager\", \"updated\": true}",
                    IpAddress = "127.0.0.1",
                    CreatedAt = now.AddMinutes(-34)
                }
            );
            await db.SaveChangesAsync(ct);
        }

        logger.LogInformation("[DatabaseSeeder] Completed idempotent seed check across all WMS tables.");
    }
}
