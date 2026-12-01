# Warehouse Management System (WMS) — Overview & Workflow

## 1. System Overview

This Warehouse Management System (WMS) is built as a **Modular Monolith** on **.NET 10**, designed for multi-warehouse inventory tracking, role-based access control (**RBAC**), and real-time operations.

### Solution Structure

| Project | Role |
| :--- | :--- |
| `WareHouseManagementSystem.Database` | EF Core `AppDbContext`, `Tbl_*` entities (loosely coupled, no FK locks), `Result<T>` pattern, and shared Request/Response DTOs (`Shared/Models/*`). |
| `WarehouseManagementSystem.Api` | REST API using Feature-Oriented slices (`Auth`, `Admin`, `Warehouse`, `MasterData`, `Inbound`, `Inventory`), JWT Bearer Auth, and `[HasPermission]` RBAC. |
| `WarehosueManagemenySystem.App` | Blazor Web App (`InteractiveServer`) with shadcn/ui-inspired components (`ShadcnCard`, `ShadcnBadge`, `ShadcnButton`), Light/Dark mode, and Dynamic RBAC Sidebar. |

---

## 2. Authentication & Dynamic RBAC Workflow

```mermaid
sequenceDiagram
    participant U as User (Blazor App)
    participant A as API (/api/Auth)
    participant DB as SQL Server
    participant C as IMemoryCache

    U->>A: POST /api/Auth/login (Username, Password)
    A->>DB: Verify Tbl_Users (BCrypt) & load Tbl_UserRoles
    A->>DB: Save hashed RefreshToken in Tbl_RefreshTokens
    A-->>U: AccessToken (JWT) + RefreshToken
    U->>A: GET /api/Auth/my-menus (Bearer JWT)
    A->>DB: Join UserRoles -> RolePermissions -> Permissions -> Menus
    A-->>U: Menu Tree + Permission Codes
    U->>A: Call Protected API (e.g. POST /api/goods-receipts)
    A->>C: PermissionAuthorizationHandler checks [HasPermission]
    C-->>A: Allow (200) or Deny (403 Forbidden)
```

- **Login & Storage:** Access Token, Refresh Token, User Info, Menus, and Permissions are stored encrypted in browser `sessionStorage` via `ProtectedSessionStorage` (`AuthSessionService`).
- **Dynamic Sidebar:** `NavMenu.razor` renders only the menus returned by `/api/Auth/my-menus`, with live menu search, collapsible accordions, collapsed rail tooltips, and Light/Dark theme persistence in `localStorage`.

---

## 3. Core Warehouse Operational Workflows

```mermaid
flowchart LR
    PO["1. Purchase Order (Draft -> Approved)"] --> GRN["2. Goods Receipt / GRN (Draft)"]
    GRN -->|"Complete (Transaction)"| BAL["3. Tbl_InventoryBalances (+QtyOnHand)"]
    GRN -->|"Complete (Ledger)"| MOV["4. Tbl_StockMovements (IN)"]
    BAL -->|"View Real-time Stock"| INV["5. Inventory & FEFO Batches"]
```

### Module-by-Module Flow
1. **Warehouse Structure (`Features/Warehouse`):**
   - Hierarchy: `Warehouse` → `Zone` (`RECEIVING`, `STORAGE`, `COLD`, `QUARANTINE`, `SHIPPING`) → `Location` (`Aisle-Rack-Shelf-Bin`).
   - `IsPickable = false` prevents pickers from picking damaged/quarantined stock.
2. **Product & Master Data (`Features/MasterData`):**
   - `Categories`, `UnitsOfMeasure` (Base UOM + `UomConversions`), `Products` (`SKU`, `Barcode`, `TrackingType`: `NONE` / `BATCH` / `SERIAL`, `ReorderLevel`), `Suppliers`, and `Customers`.
3. **Inbound Operations (`Features/Inbound`):**
   - **Purchase Order (`PO`):** Created in `Draft` (`1`), then `Approved` (`2`). Does **not** increase stock yet.
   - **Goods Receipt (`GRN`):** Created against an `Approved` / `Partial` PO (or standalone), assigns `BatchNumber` + `ExpiryDate` for `BATCH` products, and records `ReceivedQty` vs `DamagedQty`.
   - **Complete GRN:** Runs inside a single database transaction:
     1. Updates `Tbl_InventoryBalances.QtyOnHand += ReceivedQty`
     2. Appends an immutable `IN` row to `Tbl_StockMovements`
     3. Updates `Tbl_PurchaseOrderItems.ReceivedQty` and transitions PO status to `Partial` (`3`) or `Completed` (`4`).
4. **Inventory & Stock Ledger (`Features/Inventory`):**
   - **Balances:** Shows `QtyOnHand`, `QtyReserved`, and `QtyAvailable` (`QtyOnHand - QtyReserved`).
   - **Batches:** Sorted by `ExpiryDate` for **FEFO** (First-Expired, First-Out) alerts.
   - **Movements:** Read-only audit trail of all stock changes (`IN`, `OUT`, `TRANSFER`, `ADJUST_IN`, `ADJUST_OUT`).
