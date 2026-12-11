namespace etlc_rms.contracts.Common
{
    public static class Permissions
    {
        public static class Dashboard
        {
            public const string View = "Dashboard.View";
        }

        public static class Users
        {
            public const string View = "Users.View";
            public const string Manage = "Users.Manage";
        }

        public static class Roles
        {
            public const string View = "Roles.View";
            public const string Manage = "Roles.Manage";
        }

        public static class Settings
        {
            public const string View = "Settings.View";
            public const string Manage = "Settings.Manage";
        }

        public static class Sync
        {
            public const string View = "Sync.View";
            public const string Manage = "Sync.Manage";
        }

        public static class Pos
        {
            public const string View = "Pos.View";
            public const string Sell = "Pos.Sell";
            public const string ApproveVoidReturn = "Pos.ApproveVoidReturn";
        }

        public static class Shifts
        {
            public const string ViewAll = "Shifts.ViewAll";
            public const string ManageOwn = "Shifts.ManageOwn";
            public const string ManageAll = "Shifts.ManageAll";
        }

        public static class Customers
        {
            public const string View = "Customers.View";
            public const string Create = "Customers.Create";
            public const string Manage = "Customers.Manage";
        }

        public static class Loyalty
        {
            public const string View = "Loyalty.View";
            public const string Adjust = "Loyalty.Adjust";
        }

        public static class Promotions
        {
            public const string View = "Promotions.View";
            public const string Manage = "Promotions.Manage";
        }

        public static class Products
        {
            public const string View = "Products.View";
            public const string Manage = "Products.Manage";
        }

        public static class Categories
        {
            public const string View = "Categories.View";
            public const string Manage = "Categories.Manage";
        }

        public static class StockAdjustments
        {
            public const string View = "StockAdjustments.View";
            public const string Create = "StockAdjustments.Create";
            public const string Approve = "StockAdjustments.Approve";
        }

        public static class Suppliers
        {
            public const string View = "Suppliers.View";
            public const string Manage = "Suppliers.Manage";
        }

        public static class PurchaseOrders
        {
            public const string View = "PurchaseOrders.View";
            public const string Create = "PurchaseOrders.Create";
            public const string Manage = "PurchaseOrders.Manage";
            public const string Approve = "PurchaseOrders.Approve";
        }

        public static class GoodsReceipts
        {
            public const string View = "GoodsReceipts.View";
            public const string Receive = "GoodsReceipts.Receive";
            public const string ApproveOverReceive = "GoodsReceipts.ApproveOverReceive";
        }

        public static class Invoices
        {
            public const string View = "Invoices.View";
            public const string Manage = "Invoices.Manage";
        }

        public static class Disbursements
        {
            public const string View = "Disbursements.View";
            public const string Manage = "Disbursements.Manage";
        }

        public static class Expenses
        {
            public const string View = "Expenses.View";
            public const string Manage = "Expenses.Manage";
        }

        public static class Reports
        {
            public const string Sales = "Reports.Sales";
            public const string OwnSales = "Reports.OwnSales";
            public const string Inventory = "Reports.Inventory";
            public const string Financial = "Reports.Financial";
            public const string Operational = "Reports.Operational";
        }

        public static class Audit
        {
            public const string View = "Audit.View";
        }
    }
}
