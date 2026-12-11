namespace etlc_rms.contracts.Common
{
    public static class Roles
    {
        public const string Manager = "Manager";
        public const string Supervisor = "Supervisor";
        public const string Cashier = "Cashier";
        public const string Disburser = "Disburser";
        public const string StockClerk = "Stock Clerk";

        public static readonly string[] All = new[]
        {
            Manager,
            Supervisor,
            Cashier,
            Disburser,
            StockClerk
        };
    }
}
