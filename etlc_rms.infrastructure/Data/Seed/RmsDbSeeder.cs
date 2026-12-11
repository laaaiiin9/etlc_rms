using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Disbursement;
using etlc_rms.domain.Entities.Identity;
using etlc_rms.domain.Entities.Settings;
using etlc_rms.domain.Entities.Sync;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.infrastructure.Data.Seed;

public sealed class RmsDbSeeder
{
    private readonly RmsDbContext _db;

    public RmsDbSeeder(RmsDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAndPermissionsAsync(cancellationToken);
        await SeedStoreSettingsAsync(cancellationToken);
        await SeedDocumentSequencesAsync(cancellationToken);
        await SeedExpenseCategoriesAsync(cancellationToken);
        await SeedSyncStateAsync(cancellationToken);
    }

    private async Task SeedRolesAndPermissionsAsync(CancellationToken cancellationToken)
    {
        var permissionSpecs = new (string Code, string Module, string Name)[]
        {
            ("Dashboard.View", "Dashboard", "View Dashboard"),

            ("Users.View", "Users", "View Users"),
            ("Users.Manage", "Users", "Manage Users"),
            ("Roles.View", "Users", "View Roles"),
            ("Roles.Manage", "Users", "Manage Role Permissions"),

            ("Settings.View", "Settings", "View Settings"),
            ("Settings.Manage", "Settings", "Manage Settings"),
            ("Sync.View", "Settings", "View Sync Status"),
            ("Sync.Manage", "Settings", "Manage Sync and Restore"),

            ("Pos.View", "POS", "View POS Sales"),
            ("Pos.Sell", "POS", "Process POS Sales"),
            ("Pos.ApproveVoidReturn", "POS", "Approve Voids and Returns"),

            ("Shifts.ViewAll", "POS", "View All Cashier Shifts"),
            ("Shifts.ManageOwn", "POS", "Manage Own Cashier Shift"),
            ("Shifts.ManageAll", "POS", "Manage All Cashier Shifts"),

            ("Customers.View", "CRM", "View Customers"),
            ("Customers.Create", "CRM", "Register Customers"),
            ("Customers.Manage", "CRM", "Manage Customers"),
            ("Loyalty.View", "CRM", "View Loyalty Accounts"),
            ("Loyalty.Adjust", "CRM", "Adjust Loyalty Points"),
            ("Promotions.View", "CRM", "View Promotions"),
            ("Promotions.Manage", "CRM", "Manage Promotions"),

            ("Products.View", "Inventory", "View Products"),
            ("Products.Manage", "Inventory", "Manage Products"),
            ("Categories.View", "Inventory", "View Categories"),
            ("Categories.Manage", "Inventory", "Manage Categories"),
            ("StockAdjustments.View", "Inventory", "View Stock Adjustments"),
            ("StockAdjustments.Create", "Inventory", "Create Stock Adjustments"),
            ("StockAdjustments.Approve", "Inventory", "Approve Stock Adjustments"),

            ("Suppliers.View", "Purchasing", "View Suppliers"),
            ("Suppliers.Manage", "Purchasing", "Manage Suppliers"),
            ("PurchaseOrders.View", "Purchasing", "View Purchase Orders"),
            ("PurchaseOrders.Create", "Purchasing", "Create Purchase Orders"),
            ("PurchaseOrders.Manage", "Purchasing", "Manage Purchase Orders"),
            ("PurchaseOrders.Approve", "Purchasing", "Approve or Reject Purchase Orders"),
            ("GoodsReceipts.View", "Purchasing", "View Goods Receipts"),
            ("GoodsReceipts.Receive", "Purchasing", "Receive Goods"),
            ("GoodsReceipts.ApproveOverReceive", "Purchasing", "Approve Over-Receiving"),

            ("Invoices.View", "Disbursement", "View Supplier Invoices"),
            ("Invoices.Manage", "Disbursement", "Manage Supplier Invoices"),
            ("Disbursements.View", "Disbursement", "View Disbursements"),
            ("Disbursements.Manage", "Disbursement", "Manage Disbursements"),
            ("Expenses.View", "Disbursement", "View Expenses"),
            ("Expenses.Manage", "Disbursement", "Manage Expenses"),

            ("Reports.Sales", "Reports", "View Sales Reports"),
            ("Reports.OwnSales", "Reports", "View Own Sales Reports"),
            ("Reports.Inventory", "Reports", "View Inventory Reports"),
            ("Reports.Financial", "Reports", "View Financial Reports"),
            ("Reports.Operational", "Reports", "View Operational Reports"),
            ("Audit.View", "Audit", "View Audit Log")
        };

        var existingPermissions = await _db.Permissions
            .ToDictionaryAsync(p => p.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

        foreach (var (code, module, name) in permissionSpecs)
        {
            if (!existingPermissions.ContainsKey(code))
            {
                var permission = new Permission
                {
                    Id = SequentialGuid.NewGuid(),
                    Code = code,
                    Module = module,
                    Name = name
                };
                _db.Permissions.Add(permission);
                existingPermissions[code] = permission;
            }
        }

        var roleSpecs = new (string Name, string Description)[]
        {
            ("Manager", "Full system access, approvals, user management, and settings"),
            ("Supervisor", "Operational oversight, void/return approvals, and monitoring"),
            ("Cashier", "POS sales, own shifts, customer registration, and own sales reports"),
            ("Disburser", "Supplier invoices, payments, expenses, and financial reports"),
            ("Stock Clerk", "Products, categories, stock adjustments, suppliers, POs, and receiving")
        };

        var existingRoles = await _db.Roles
            .ToDictionaryAsync(r => r.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var newlyCreatedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (name, description) in roleSpecs)
        {
            if (!existingRoles.ContainsKey(name))
            {
                var role = new Role
                {
                    Id = SequentialGuid.NewGuid(),
                    Name = name,
                    Description = description,
                    IsSystemRole = true
                };
                _db.Roles.Add(role);
                existingRoles[name] = role;
                newlyCreatedRoles.Add(name);
            }
        }

        await _db.SaveChangesAsync(cancellationToken);

        var defaultMatrix = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Manager"] = permissionSpecs.Select(p => p.Code).ToArray(),
            ["Supervisor"] = new[]
            {
                "Dashboard.View",
                "Settings.View",
                "Sync.View",
                "Pos.View",
                "Pos.ApproveVoidReturn",
                "Shifts.ViewAll",
                "Shifts.ManageAll",
                "Customers.View",
                "Customers.Create",
                "Customers.Manage",
                "Loyalty.View",
                "Promotions.View",
                "Products.View",
                "Categories.View",
                "StockAdjustments.View",
                "StockAdjustments.Approve",
                "Suppliers.View",
                "PurchaseOrders.View",
                "GoodsReceipts.View",
                "Invoices.View",
                "Disbursements.View",
                "Expenses.View",
                "Reports.Operational",
                "Reports.Sales",
                "Audit.View"
            },
            ["Cashier"] = new[]
            {
                "Pos.View",
                "Pos.Sell",
                "Shifts.ManageOwn",
                "Customers.View",
                "Customers.Create",
                "Products.View",
                "Reports.OwnSales"
            },
            ["Disburser"] = new[]
            {
                "Suppliers.View",
                "PurchaseOrders.View",
                "GoodsReceipts.View",
                "Invoices.View",
                "Invoices.Manage",
                "Disbursements.View",
                "Disbursements.Manage",
                "Expenses.View",
                "Expenses.Manage",
                "Reports.Financial"
            },
            ["Stock Clerk"] = new[]
            {
                "Products.View",
                "Products.Manage",
                "Categories.View",
                "Categories.Manage",
                "StockAdjustments.View",
                "StockAdjustments.Create",
                "Suppliers.View",
                "Suppliers.Manage",
                "PurchaseOrders.View",
                "PurchaseOrders.Create",
                "PurchaseOrders.Manage",
                "GoodsReceipts.View",
                "GoodsReceipts.Receive",
                "Reports.Inventory"
            }
        };

        foreach (var roleName in newlyCreatedRoles)
        {
            if (!defaultMatrix.TryGetValue(roleName, out var codes))
            {
                continue;
            }

            var role = existingRoles[roleName];
            foreach (var code in codes)
            {
                if (existingPermissions.TryGetValue(code, out var permission))
                {
                    _db.RolePermissions.Add(new RolePermission
                    {
                        Id = SequentialGuid.NewGuid(),
                        RoleId = role.Id,
                        PermissionId = permission.Id
                    });
                }
            }
        }

        if (newlyCreatedRoles.Count > 0)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedStoreSettingsAsync(CancellationToken cancellationToken)
    {
        var exists = await _db.StoreSettings.AnyAsync(cancellationToken);
        if (exists)
        {
            return;
        }

        _db.StoreSettings.Add(new StoreSetting
        {
            Id = SequentialGuid.NewGuid(),
            StoreName = "ETLC Retail Store",
            CurrencyCode = "PHP",
            CurrencySymbol = "₱",
            TaxRatePercent = 12.00m,
            IsTaxInclusive = true,
            IsTaxAuthorityRegistered = false,
            ReceiptFooterText = "THIS IS NOT AN OFFICIAL RECEIPT",
            LoyaltyEarnAmountPerPoint = 100.00m,
            LoyaltyPointValue = 1.00m,
            StockAdjustmentApprovalThreshold = 5000.00m
        });

        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedDocumentSequencesAsync(CancellationToken cancellationToken)
    {
        var defaults = new (string DocumentType, string Prefix, int Padding)[]
        {
            ("Sale", "RCP-", 6),
            ("SaleReturn", "RET-", 6),
            ("HeldSale", "HLD-", 6),
            ("CashierShift", "SHF-", 6),
            ("Customer", "CUST-", 6),
            ("PurchaseOrder", "PO-", 6),
            ("GoodsReceipt", "GR-", 6),
            ("StockAdjustment", "ADJ-", 6),
            ("Disbursement", "PAY-", 6),
            ("Expense", "EXP-", 6)
        };

        var existingTypes = await _db.DocumentSequences
            .Select(d => d.DocumentType)
            .ToListAsync(cancellationToken);

        var existingSet = new HashSet<string>(existingTypes, StringComparer.OrdinalIgnoreCase);
        var added = false;

        foreach (var (docType, prefix, padding) in defaults)
        {
            if (!existingSet.Contains(docType))
            {
                _db.DocumentSequences.Add(new DocumentSequence
                {
                    Id = SequentialGuid.NewGuid(),
                    DocumentType = docType,
                    Prefix = prefix,
                    NextNumber = 1,
                    PaddingLength = padding
                });
                added = true;
            }
        }

        if (added)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedExpenseCategoriesAsync(CancellationToken cancellationToken)
    {
        var defaults = new (string Code, string Name, string Description)[]
        {
            ("UTIL", "Utilities", "Electricity, water, and internet bills"),
            ("RENT", "Rent", "Store space lease and rental"),
            ("SUPP", "Store Supplies", "Packaging, receipt paper, and office supplies"),
            ("MAINT", "Repairs & Maintenance", "Equipment and store maintenance"),
            ("MISC", "Miscellaneous", "Other operational expenses")
        };

        var existingCodes = await _db.ExpenseCategories
            .Select(c => c.Code)
            .ToListAsync(cancellationToken);

        var existingSet = new HashSet<string>(existingCodes, StringComparer.OrdinalIgnoreCase);
        var added = false;

        foreach (var (code, name, description) in defaults)
        {
            if (!existingSet.Contains(code))
            {
                _db.ExpenseCategories.Add(new ExpenseCategory
                {
                    Id = SequentialGuid.NewGuid(),
                    Code = code,
                    Name = name,
                    Description = description,
                    IsActive = true
                });
                added = true;
            }
        }

        if (added)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedSyncStateAsync(CancellationToken cancellationToken)
    {
        var exists = await _db.SyncStates.AnyAsync(cancellationToken);
        if (exists)
        {
            return;
        }

        _db.SyncStates.Add(new SyncState
        {
            Id = SequentialGuid.NewGuid(),
            DeviceName = Environment.MachineName,
            LastSentSequence = 0,
            ConsecutiveFailures = 0
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
