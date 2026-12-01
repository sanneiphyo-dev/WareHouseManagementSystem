# WMS Project Constitution (Spec-Kit)

## Architecture & Conventions
- **Architecture:** Modular Monolith on `.NET 10` (`WareHouseManagementSystem.Database`, `WarehouseManagementSystem.Api`, `WarehosueManagemenySystem.App`).
- **Database Rules:** `Tbl_` table prefix, loosely coupled (no physical FKs, code-level joins), `CHECK` constraints for stock invariants (`QtyOnHand >= QtyReserved >= 0`), and immutable ledger (`Tbl_StockMovements`).
- **API Rules:** Feature-oriented slices (`Features/<Feature>/`), `Result<T>` pattern via `ControllerExtensions.ToActionResult`, JWT + `[HasPermission("module:action")]` RBAC, and `public class` DTOs.
- **UI Rules:** Blazor `InteractiveServer`, shadcn/ui-inspired components (`Components/UI/`), Light/Dark theme tokens, and Dynamic RBAC Sidebar.
