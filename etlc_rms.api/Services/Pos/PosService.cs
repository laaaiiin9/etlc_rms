using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Pos;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Crm;
using etlc_rms.domain.Entities.Inventory;
using etlc_rms.domain.Entities.Pos;
using etlc_rms.domain.Entities.Settings;
using etlc_rms.domain.Enums;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Pos;

public interface IPosService
{
    Task<CashierShiftDto?> GetCurrentOpenShiftAsync(int cashierUserId, CancellationToken cancellationToken);
    Task<PagedResult<CashierShiftDto>> GetShiftsAsync(PagedRequest request, int? onlyCashierUserId, CancellationToken cancellationToken);
    Task<CashierShiftDto> OpenShiftAsync(OpenShiftRequest request, int cashierUserId, string cashierUsername, CancellationToken cancellationToken);
    Task<CashierShiftDto> CloseShiftAsync(int shiftId, CloseShiftRequest request, int actorUserId, string actorUsername, bool canManageAll, CancellationToken cancellationToken);

    Task<PagedResult<SaleDto>> GetSalesAsync(PagedRequest request, int? onlyCashierUserId, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken);
    Task<SaleDto> GetSaleByIdAsync(int id, CancellationToken cancellationToken);
    Task<SaleDto> CheckoutAsync(CheckoutRequest request, int cashierUserId, string cashierUsername, CancellationToken cancellationToken);
    Task<SaleDto> VoidSaleAsync(int saleId, VoidSaleRequest request, int actorUserId, string actorUsername, bool callerCanApprove, CancellationToken cancellationToken);
    Task<SaleReturnDto> ReturnSaleAsync(int saleId, CreateSaleReturnRequest request, int actorUserId, string actorUsername, bool callerCanApprove, CancellationToken cancellationToken);

    Task<List<HeldSaleDto>> GetHeldSalesAsync(int cashierUserId, CancellationToken cancellationToken);
    Task<HeldSaleDto> HoldSaleAsync(HoldSaleRequest request, int cashierUserId, CancellationToken cancellationToken);
    Task DiscardHeldSaleAsync(int id, int cashierUserId, CancellationToken cancellationToken);
}

public sealed class PosService : IPosService
{
    private readonly RmsDbContext _db;
    private readonly IDocumentNumberService _docNumbers;
    private readonly IPasswordService _passwordService;
    private readonly IAuditService _audit;

    public PosService(
        RmsDbContext db,
        IDocumentNumberService docNumbers,
        IPasswordService passwordService,
        IAuditService audit)
    {
        _db = db;
        _docNumbers = docNumbers;
        _passwordService = passwordService;
        _audit = audit;
    }

    public async Task<CashierShiftDto?> GetCurrentOpenShiftAsync(int cashierUserId, CancellationToken cancellationToken)
    {
        var shift = await _db.CashierShifts
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CashierUserId == cashierUserId && s.Status == CashierShiftStatus.Open, cancellationToken);

        if (shift is null) return null;

        var name = await _db.Users.AsNoTracking()
            .Where(u => u.Id == cashierUserId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return MapShift(shift, name);
    }

    public async Task<PagedResult<CashierShiftDto>> GetShiftsAsync(PagedRequest request, int? onlyCashierUserId, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.CashierShifts.AsNoTracking().AsQueryable();
        if (onlyCashierUserId.HasValue)
        {
            query = query.Where(s => s.CashierUserId == onlyCashierUserId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var shifts = await query
            .OrderByDescending(s => s.OpenedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var userIds = shifts.Select(s => s.CashierUserId).Distinct().ToList();
        var userNames = await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return new PagedResult<CashierShiftDto>
        {
            Items = shifts.Select(s => MapShift(s, userNames.GetValueOrDefault(s.CashierUserId, string.Empty))).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CashierShiftDto> OpenShiftAsync(OpenShiftRequest request, int cashierUserId, string cashierUsername, CancellationToken cancellationToken)
    {
        if (request is null || request.OpeningCash < 0)
        {
            throw new ArgumentException("Opening cash must be zero or greater.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var existingOpen = await _db.CashierShifts
            .AnyAsync(s => s.CashierUserId == cashierUserId && s.Status == CashierShiftStatus.Open, cancellationToken);
        if (existingOpen)
        {
            throw new DomainException("You already have an open shift. Close it before opening a new one.");
        }

        var shiftNumber = await _docNumbers.NextNumberAsync("CashierShift", "SHF-", cancellationToken);
        var openingCash = decimal.Round(request.OpeningCash, 2);

        var shift = new CashierShift
        {
            ShiftNumber = shiftNumber,
            CashierUserId = cashierUserId,
            OpenedAtUtc = DateTime.UtcNow,
            OpeningCash = openingCash,
            ExpectedCash = openingCash,
            Status = CashierShiftStatus.Open,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim()
        };

        _db.CashierShifts.Add(shift);
        _audit.AddLog(cashierUserId, cashierUsername, "Pos.OpenShift", nameof(CashierShift), shift.Id, null, new { shift.ShiftNumber, shift.OpeningCash });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        var fullName = await _db.Users.AsNoTracking().Where(u => u.Id == cashierUserId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? cashierUsername;
        return MapShift(shift, fullName);
    }

    public async Task<CashierShiftDto> CloseShiftAsync(
        int shiftId,
        CloseShiftRequest request,
        int actorUserId,
        string actorUsername,
        bool canManageAll,
        CancellationToken cancellationToken)
    {
        if (request is null || request.CountedCash < 0)
        {
            throw new ArgumentException("Counted cash must be zero or greater.");
        }

        var shift = await _db.CashierShifts.FirstOrDefaultAsync(s => s.Id == shiftId, cancellationToken)
            ?? throw new KeyNotFoundException("Cashier shift not found.");

        if (shift.Status != CashierShiftStatus.Open)
        {
            throw new DomainException("This shift is already closed.");
        }

        if (!canManageAll && shift.CashierUserId != actorUserId)
        {
            throw new UnauthorizedAccessException("You can only close your own shift.");
        }

        shift.CountedCash = decimal.Round(request.CountedCash, 2);
        shift.CashVariance = decimal.Round(shift.CountedCash.Value - shift.ExpectedCash, 2);
        shift.ClosedAtUtc = DateTime.UtcNow;
        shift.Status = CashierShiftStatus.Closed;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            shift.Notes = request.Notes.Trim();
        }

        _audit.AddLog(actorUserId, actorUsername, "Pos.CloseShift", nameof(CashierShift), shift.Id,
            new { Status = "Open" },
            new { Status = "Closed", shift.ExpectedCash, shift.CountedCash, shift.CashVariance });

        await _db.SaveChangesAsync(cancellationToken);

        var fullName = await _db.Users.AsNoTracking().Where(u => u.Id == shift.CashierUserId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        return MapShift(shift, fullName);
    }

    public async Task<PagedResult<SaleDto>> GetSalesAsync(
        PagedRequest request,
        int? onlyCashierUserId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.Sales
            .AsNoTracking()
            .Include(s => s.Lines)
            .Include(s => s.Payments)
            .Include(s => s.Customer)
            .AsQueryable();

        if (onlyCashierUserId.HasValue)
        {
            query = query.Where(s => s.CashierUserId == onlyCashierUserId.Value);
        }
        if (fromUtc.HasValue)
        {
            query = query.Where(s => s.SaleDateUtc >= fromUtc.Value);
        }
        if (toUtc.HasValue)
        {
            query = query.Where(s => s.SaleDateUtc <= toUtc.Value);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(s => s.ReceiptNumber.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var sales = await query
            .OrderByDescending(s => s.SaleDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken) ?? new StoreSetting();
        var cashierIds = sales.Select(s => s.CashierUserId).Distinct().ToList();
        var cashierNames = await _db.Users.AsNoTracking()
            .Where(u => cashierIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return new PagedResult<SaleDto>
        {
            Items = sales.Select(s => MapSale(s, cashierNames.GetValueOrDefault(s.CashierUserId, string.Empty), settings)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<SaleDto> GetSaleByIdAsync(int id, CancellationToken cancellationToken)
    {
        var sale = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Lines)
            .Include(s => s.Payments)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Sale not found.");

        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken) ?? new StoreSetting();
        var cashierName = await _db.Users.AsNoTracking()
            .Where(u => u.Id == sale.CashierUserId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return MapSale(sale, cashierName, settings);
    }

    public async Task<SaleDto> CheckoutAsync(CheckoutRequest request, int cashierUserId, string cashierUsername, CancellationToken cancellationToken)
    {
        if (request is null) throw new ArgumentException("Checkout request is required.");
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey)) throw new ArgumentException("IdempotencyKey is required.");
        if (request.Lines is null || request.Lines.Count == 0) throw new ArgumentException("Cart cannot be empty.");
        if (request.Payments is null || request.Payments.Count == 0) throw new ArgumentException("At least one payment is required.");

        var idempotencyKey = request.IdempotencyKey.Trim();

        // Idempotency check: return existing sale if this key was already committed
        var existingSale = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Lines)
            .Include(s => s.Payments)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.IdempotencyKey == idempotencyKey, cancellationToken);

        if (existingSale is not null)
        {
            var settingsExisting = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken) ?? new StoreSetting();
            var existingCashier = await _db.Users.AsNoTracking().Where(u => u.Id == existingSale.CashierUserId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
            return MapSale(existingSale, existingCashier, settingsExisting);
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var shift = await _db.CashierShifts
            .FirstOrDefaultAsync(s => s.CashierUserId == cashierUserId && s.Status == CashierShiftStatus.Open, cancellationToken)
            ?? throw new DomainException("You must open a cashier shift before processing a sale.");

        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken) ?? new StoreSetting();

        // Group duplicate product lines safely
        var groupedLines = request.Lines
            .GroupBy(l => l.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = decimal.Round(g.Sum(x => x.Quantity), 3) })
            .ToList();

        if (groupedLines.Any(l => l.Quantity <= 0))
        {
            throw new ArgumentException("All item quantities must be greater than zero.");
        }

        var productIds = groupedLines.Select(l => l.ProductId).ToList();
        var products = await _db.Products
            .Include(p => p.StockBalance)
            .Where(p => productIds.Contains(p.Id) && p.IsActive)
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new DomainException("One or more products in the cart are unavailable or inactive.");
        }

        decimal subtotal = 0m;
        decimal taxableSubtotal = 0m;
        var saleLines = new List<SaleLine>();
        var receiptNumber = await _docNumbers.NextNumberAsync("Sale", "RCP-", cancellationToken);
        var saleId = 0;
        var now = DateTime.UtcNow;

        foreach (var item in groupedLines)
        {
            var product = products[item.ProductId];
            var balance = product.StockBalance;
            if (balance is null || balance.QuantityOnHand < item.Quantity)
            {
                throw new InsufficientStockException(product.Id, product.Name, item.Quantity, balance?.QuantityOnHand ?? 0m);
            }

            balance.QuantityOnHand = decimal.Round(balance.QuantityOnHand - item.Quantity, 3);
            var lineSubtotal = decimal.Round(product.SellingPrice * item.Quantity, 2);
            subtotal += lineSubtotal;
            if (product.IsTaxable)
            {
                taxableSubtotal += lineSubtotal;
            }

            saleLines.Add(new SaleLine
            {
                ProductId = product.Id,
                ProductNameSnapshot = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.SellingPrice,
                UnitCost = balance.AverageUnitCost > 0 ? balance.AverageUnitCost : product.AverageCost,
                DiscountAmount = 0m,
                TaxAmount = 0m,
                LineTotal = lineSubtotal
            });

            _db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = StockMovementType.Sale,
                QuantityDelta = -item.Quantity,
                QuantityAfter = balance.QuantityOnHand,
                UnitCost = balance.AverageUnitCost > 0 ? balance.AverageUnitCost : product.AverageCost,
                ReferenceType = "Sale",
                ReferenceId = saleId,
                ReferenceNumber = receiptNumber,
                Notes = "POS checkout"
            });
        }

        // Promotion discount
        decimal promoDiscount = 0m;
        Promotion? promotion = null;
        if (request.PromotionId.HasValue && request.PromotionId.Value != 0)
        {
            promotion = await _db.Promotions.FirstOrDefaultAsync(p => p.Id == request.PromotionId.Value && p.IsActive, cancellationToken)
                ?? throw new DomainException("Selected promotion is not active.");

            if (now < promotion.StartDateUtc || now > promotion.EndDateUtc)
            {
                throw new DomainException("Selected promotion is outside its valid date range.");
            }
            if (promotion.MinimumPurchaseAmount.HasValue && subtotal < promotion.MinimumPurchaseAmount.Value)
            {
                throw new DomainException($"Minimum purchase of {promotion.MinimumPurchaseAmount.Value:N2} is required for this promotion.");
            }

            promoDiscount = promotion.DiscountType == DiscountType.Percentage
                ? decimal.Round(subtotal * (promotion.DiscountValue / 100m), 2)
                : Math.Min(subtotal, promotion.DiscountValue);
        }

        // Customer & loyalty redemption
        Customer? customer = null;
        decimal loyaltyRedeemed = 0m;
        decimal loyaltyDiscount = 0m;
        if (request.CustomerId.HasValue && request.CustomerId.Value != 0)
        {
            customer = await _db.Customers
                .Include(c => c.LoyaltyAccount)
                .FirstOrDefaultAsync(c => c.Id == request.CustomerId.Value && c.IsActive, cancellationToken)
                ?? throw new DomainException("Selected customer is not active.");
        }

        if (request.LoyaltyPointsToRedeem > 0)
        {
            if (customer is null || customer.LoyaltyAccount is null)
            {
                throw new DomainException("A registered customer is required to redeem loyalty points.");
            }
            if (request.LoyaltyPointsToRedeem > customer.LoyaltyAccount.PointsBalance)
            {
                throw new DomainException("Insufficient loyalty points balance.");
            }

            var remainingBeforeLoyalty = Math.Max(0m, subtotal - promoDiscount);
            var pointValue = settings.LoyaltyPointValue > 0 ? settings.LoyaltyPointValue : 1m;
            var requestedDiscount = decimal.Round(request.LoyaltyPointsToRedeem * pointValue, 2);
            loyaltyDiscount = Math.Min(remainingBeforeLoyalty, requestedDiscount);
            loyaltyRedeemed = decimal.Round(loyaltyDiscount / pointValue, 2);
        }

        var netAmount = Math.Max(0m, decimal.Round(subtotal - promoDiscount - loyaltyDiscount, 2));
        var taxableRatio = subtotal > 0 ? taxableSubtotal / subtotal : 0m;
        var netTaxable = decimal.Round(netAmount * taxableRatio, 2);

        decimal taxAmount;
        decimal totalAmount;
        if (settings.IsTaxInclusive)
        {
            taxAmount = settings.TaxRatePercent > 0
                ? decimal.Round(netTaxable - (netTaxable / (1m + (settings.TaxRatePercent / 100m))), 2)
                : 0m;
            totalAmount = netAmount;
        }
        else
        {
            taxAmount = settings.TaxRatePercent > 0
                ? decimal.Round(netTaxable * (settings.TaxRatePercent / 100m), 2)
                : 0m;
            totalAmount = decimal.Round(netAmount + taxAmount, 2);
        }

        // Validate payments
        var payments = new List<Payment>();
        decimal totalTendered = 0m;
        decimal cashTendered = 0m;

        foreach (var payReq in request.Payments)
        {
            if (!Enum.TryParse<PaymentMethod>(payReq.PaymentMethod, true, out var method))
            {
                throw new ArgumentException($"Unsupported payment method '{payReq.PaymentMethod}'.");
            }
            if (payReq.Amount <= 0)
            {
                throw new ArgumentException("Payment amount must be greater than zero.");
            }
            if ((method == PaymentMethod.Card || method == PaymentMethod.EWallet) && string.IsNullOrWhiteSpace(payReq.ReferenceNumber))
            {
                throw new ArgumentException($"Reference number is required for {method} payments.");
            }

            var amt = decimal.Round(payReq.Amount, 2);
            totalTendered += amt;
            if (method == PaymentMethod.Cash)
            {
                cashTendered += amt;
            }

            payments.Add(new Payment
            {
                PaymentMethod = method,
                Amount = amt,
                ReferenceNumber = string.IsNullOrWhiteSpace(payReq.ReferenceNumber) ? null : payReq.ReferenceNumber.Trim(),
                PaidAtUtc = now
            });
        }

        if (totalTendered < totalAmount)
        {
            throw new DomainException($"Amount tendered ({totalTendered:N2}) is less than total due ({totalAmount:N2}).");
        }

        var changeAmount = decimal.Round(totalTendered - totalAmount, 2);
        if (changeAmount > cashTendered)
        {
            throw new DomainException("Non-cash payment amount cannot exceed the total due.");
        }

        // Loyalty points earn/redeem
        decimal pointsEarned = 0m;
        if (customer is not null)
        {
            var account = customer.LoyaltyAccount;
            if (account is null)
            {
                account = new LoyaltyAccount { CustomerId = customer.Id };
                _db.LoyaltyAccounts.Add(account);
            }

            if (loyaltyRedeemed > 0)
            {
                account.PointsBalance = decimal.Round(account.PointsBalance - loyaltyRedeemed, 2);
                account.LifetimePointsRedeemed = decimal.Round(account.LifetimePointsRedeemed + loyaltyRedeemed, 2);
                _db.LoyaltyTransactions.Add(new LoyaltyTransaction
                {
                    LoyaltyAccountId = account.Id,
                    TransactionType = LoyaltyTransactionType.Redeem,
                    PointsDelta = -loyaltyRedeemed,
                    BalanceAfter = account.PointsBalance,
                    ReferenceSaleId = saleId,
                    Reason = $"Redeemed on {receiptNumber}"
                });
            }

            if (settings.LoyaltyEarnAmountPerPoint > 0 && totalAmount > 0)
            {
                pointsEarned = Math.Floor(totalAmount / settings.LoyaltyEarnAmountPerPoint);
                if (pointsEarned > 0)
                {
                    account.PointsBalance = decimal.Round(account.PointsBalance + pointsEarned, 2);
                    account.LifetimePointsEarned = decimal.Round(account.LifetimePointsEarned + pointsEarned, 2);
                    _db.LoyaltyTransactions.Add(new LoyaltyTransaction
                    {
                        LoyaltyAccountId = account.Id,
                        TransactionType = LoyaltyTransactionType.Earn,
                        PointsDelta = pointsEarned,
                        BalanceAfter = account.PointsBalance,
                        ReferenceSaleId = saleId,
                        Reason = $"Earned from {receiptNumber}"
                    });
                }
            }
        }

        var sale = new Sale
        {
            ReceiptNumber = receiptNumber,
            IdempotencyKey = idempotencyKey,
            CashierShiftId = shift.Id,
            CashierUserId = cashierUserId,
            CustomerId = customer?.Id,
            Customer = customer,
            PromotionId = promotion?.Id,
            SaleDateUtc = now,
            Subtotal = subtotal,
            DiscountAmount = promoDiscount,
            LoyaltyDiscountAmount = loyaltyDiscount,
            LoyaltyPointsRedeemed = loyaltyRedeemed,
            LoyaltyPointsEarned = pointsEarned,
            TaxRate = settings.TaxRatePercent,
            IsTaxInclusive = settings.IsTaxInclusive,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            AmountTendered = totalTendered,
            ChangeAmount = changeAmount,
            Status = SaleStatus.Completed,
            Lines = saleLines,
            Payments = payments
        };

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync(cancellationToken);

        // Update shift expected cash (net cash received = cash tendered - change)
        shift.ExpectedCash = decimal.Round(shift.ExpectedCash + (cashTendered - changeAmount), 2);

        if (request.HeldSaleId.HasValue)
        {
            var held = await _db.HeldSales.FirstOrDefaultAsync(h => h.Id == request.HeldSaleId.Value, cancellationToken);
            if (held is not null)
            {
                held.IsResumed = true;
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        var cashierName = await _db.Users.AsNoTracking().Where(u => u.Id == cashierUserId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? cashierUsername;
        return MapSale(sale, cashierName, settings);
    }

    public async Task<SaleDto> VoidSaleAsync(
        int saleId,
        VoidSaleRequest request,
        int actorUserId,
        string actorUsername,
        bool callerCanApprove,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Void reason is required.");
        }

        var approverId = await VerifyApproverAsync(actorUserId, callerCanApprove, request.ApproverUsername, request.ApproverPassword, cancellationToken);

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var sale = await _db.Sales
            .Include(s => s.Lines)
            .Include(s => s.Payments)
            .Include(s => s.Returns)
            .Include(s => s.Customer)
            .ThenInclude(c => c!.LoyaltyAccount)
            .Include(s => s.CashierShift)
            .FirstOrDefaultAsync(s => s.Id == saleId, cancellationToken)
            ?? throw new KeyNotFoundException("Sale not found.");

        if (sale.Status != SaleStatus.Completed || sale.Returns.Count > 0)
        {
            throw new DomainException("Only completed sales without returns can be voided.");
        }

        var productIds = sale.Lines.Select(l => l.ProductId).Distinct().ToList();
        var balances = await _db.StockBalances
            .Where(b => productIds.Contains(b.ProductId))
            .ToDictionaryAsync(b => b.ProductId, cancellationToken);

        foreach (var line in sale.Lines)
        {
            var balance = balances[line.ProductId];
            balance.QuantityOnHand = decimal.Round(balance.QuantityOnHand + line.Quantity, 3);

            _db.StockMovements.Add(new StockMovement
            {
                ProductId = line.ProductId,
                MovementType = StockMovementType.SaleVoid,
                QuantityDelta = line.Quantity,
                QuantityAfter = balance.QuantityOnHand,
                UnitCost = line.UnitCost,
                ReferenceType = "SaleVoid",
                ReferenceId = sale.Id,
                ReferenceNumber = sale.ReceiptNumber,
                Notes = request.Reason.Trim()
            });
        }

        // Reverse loyalty points
        if (sale.Customer?.LoyaltyAccount is not null)
        {
            var account = sale.Customer.LoyaltyAccount;
            var netPointDelta = sale.LoyaltyPointsRedeemed - sale.LoyaltyPointsEarned;
            if (netPointDelta != 0)
            {
                account.PointsBalance = Math.Max(0m, decimal.Round(account.PointsBalance + netPointDelta, 2));
                _db.LoyaltyTransactions.Add(new LoyaltyTransaction
                {
                    LoyaltyAccountId = account.Id,
                    TransactionType = LoyaltyTransactionType.Reversal,
                    PointsDelta = netPointDelta,
                    BalanceAfter = account.PointsBalance,
                    ReferenceSaleId = sale.Id,
                    Reason = $"Void reversal for {sale.ReceiptNumber}",
                    ApprovedByUserId = approverId
                });
            }
        }

        // Adjust open shift cash if cash was paid
        var netCashPaid = sale.Payments.Where(p => p.PaymentMethod == PaymentMethod.Cash).Sum(p => p.Amount) - sale.ChangeAmount;
        if (netCashPaid > 0 && sale.CashierShift.Status == CashierShiftStatus.Open)
        {
            sale.CashierShift.ExpectedCash = decimal.Round(sale.CashierShift.ExpectedCash - netCashPaid, 2);
        }

        sale.Status = SaleStatus.Voided;
        sale.VoidedByUserId = approverId;
        sale.VoidedAtUtc = DateTime.UtcNow;
        sale.VoidReason = request.Reason.Trim();

        _audit.AddLog(approverId, actorUsername, "Pos.VoidSale", nameof(Sale), sale.Id,
            new { Status = "Completed", sale.TotalAmount },
            new { Status = "Voided", sale.VoidReason });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken) ?? new StoreSetting();
        var cashierName = await _db.Users.AsNoTracking().Where(u => u.Id == sale.CashierUserId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        return MapSale(sale, cashierName, settings);
    }

    public async Task<SaleReturnDto> ReturnSaleAsync(
        int saleId,
        CreateSaleReturnRequest request,
        int actorUserId,
        string actorUsername,
        bool callerCanApprove,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Return reason is required.");
        }
        if (request.Lines is null || request.Lines.Count == 0)
        {
            throw new ArgumentException("At least one return line is required.");
        }
        if (!Enum.TryParse<PaymentMethod>(request.RefundMethod ?? "Cash", true, out var refundMethod))
        {
            throw new ArgumentException("Invalid refund method.");
        }

        var approverId = await VerifyApproverAsync(actorUserId, callerCanApprove, request.ApproverUsername, request.ApproverPassword, cancellationToken);

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var sale = await _db.Sales
            .Include(s => s.Lines)
            .Include(s => s.Returns)
            .ThenInclude(r => r.Lines)
            .Include(s => s.Customer)
            .ThenInclude(c => c!.LoyaltyAccount)
            .FirstOrDefaultAsync(s => s.Id == saleId, cancellationToken)
            ?? throw new KeyNotFoundException("Sale not found.");

        if (sale.Status == SaleStatus.Voided || sale.Status == SaleStatus.Returned)
        {
            throw new DomainException($"Cannot return items on a sale with status '{sale.Status}'.");
        }

        var openShift = await _db.CashierShifts
            .FirstOrDefaultAsync(s => s.CashierUserId == actorUserId && s.Status == CashierShiftStatus.Open, cancellationToken)
            ?? await _db.CashierShifts.FirstAsync(s => s.Id == sale.CashierShiftId, cancellationToken);

        var alreadyReturnedByLine = sale.Returns
            .SelectMany(r => r.Lines)
            .GroupBy(l => l.SaleLineId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.ReturnedQuantity));

        var productIds = sale.Lines.Select(l => l.ProductId).Distinct().ToList();
        var balances = await _db.StockBalances
            .Where(b => productIds.Contains(b.ProductId))
            .ToDictionaryAsync(b => b.ProductId, cancellationToken);

        var returnNumber = await _docNumbers.NextNumberAsync("SaleReturn", "RET-", cancellationToken);
        var saleReturn = new SaleReturn
        {
            ReturnNumber = returnNumber,
            SaleId = sale.Id,
            CashierShiftId = openShift.Id,
            ReturnDateUtc = DateTime.UtcNow,
            Reason = request.Reason.Trim(),
            RefundMethod = refundMethod,
            ApprovedByUserId = approverId
        };

        decimal totalRefund = 0m;
        foreach (var reqLine in request.Lines)
        {
            if (reqLine.Quantity <= 0) throw new ArgumentException("Return quantity must be greater than zero.");

            var saleLine = sale.Lines.FirstOrDefault(l => l.Id == reqLine.SaleLineId)
                ?? throw new ArgumentException("Sale line not found.");

            var prevReturned = alreadyReturnedByLine.GetValueOrDefault(saleLine.Id, 0m);
            var remaining = saleLine.Quantity - prevReturned;
            if (reqLine.Quantity > remaining)
            {
                throw new DomainException($"Cannot return {reqLine.Quantity:0.###} of '{saleLine.ProductNameSnapshot}'. Remaining returnable: {remaining:0.###}.");
            }

            var lineRefund = decimal.Round((saleLine.LineTotal / saleLine.Quantity) * reqLine.Quantity, 2);
            totalRefund += lineRefund;

            saleReturn.Lines.Add(new SaleReturnLine
            {
                SaleReturnId = saleReturn.Id,
                SaleLineId = saleLine.Id,
                ProductId = saleLine.ProductId,
                ReturnedQuantity = decimal.Round(reqLine.Quantity, 3),
                UnitPrice = saleLine.UnitPrice,
                UnitCost = saleLine.UnitCost,
                RefundAmount = lineRefund
            });

            var balance = balances[saleLine.ProductId];
            balance.QuantityOnHand = decimal.Round(balance.QuantityOnHand + reqLine.Quantity, 3);

            _db.StockMovements.Add(new StockMovement
            {
                ProductId = saleLine.ProductId,
                MovementType = StockMovementType.SaleReturn,
                QuantityDelta = decimal.Round(reqLine.Quantity, 3),
                QuantityAfter = balance.QuantityOnHand,
                UnitCost = saleLine.UnitCost,
                ReferenceType = "SaleReturn",
                ReferenceId = saleReturn.Id,
                ReferenceNumber = returnNumber,
                Notes = request.Reason.Trim()
            });

            alreadyReturnedByLine[saleLine.Id] = prevReturned + reqLine.Quantity;
        }

        saleReturn.RefundAmount = totalRefund;

        // Proportional loyalty points reversal
        if (sale.Customer?.LoyaltyAccount is not null && sale.LoyaltyPointsEarned > 0 && sale.TotalAmount > 0)
        {
            var ratio = Math.Min(1m, totalRefund / sale.TotalAmount);
            var pointsToReverse = Math.Floor(sale.LoyaltyPointsEarned * ratio);
            if (pointsToReverse > 0)
            {
                var account = sale.Customer.LoyaltyAccount;
                account.PointsBalance = Math.Max(0m, decimal.Round(account.PointsBalance - pointsToReverse, 2));
                saleReturn.LoyaltyPointsReversed = pointsToReverse;
                _db.LoyaltyTransactions.Add(new LoyaltyTransaction
                {
                    LoyaltyAccountId = account.Id,
                    TransactionType = LoyaltyTransactionType.Reversal,
                    PointsDelta = -pointsToReverse,
                    BalanceAfter = account.PointsBalance,
                    ReferenceSaleId = sale.Id,
                    Reason = $"Return {returnNumber}",
                    ApprovedByUserId = approverId
                });
            }
        }

        if (refundMethod == PaymentMethod.Cash && openShift.Status == CashierShiftStatus.Open)
        {
            openShift.ExpectedCash = decimal.Round(openShift.ExpectedCash - totalRefund, 2);
        }

        var fullyReturned = sale.Lines.All(l => alreadyReturnedByLine.GetValueOrDefault(l.Id, 0m) >= l.Quantity);
        sale.Status = fullyReturned ? SaleStatus.Returned : SaleStatus.PartiallyReturned;

        _db.SaleReturns.Add(saleReturn);
        _audit.AddLog(approverId, actorUsername, "Pos.SaleReturn", nameof(SaleReturn), saleReturn.Id, null,
            new { saleReturn.ReturnNumber, sale.ReceiptNumber, saleReturn.RefundAmount, saleReturn.Reason });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return new SaleReturnDto
        {
            Id = saleReturn.Id,
            ReturnNumber = saleReturn.ReturnNumber,
            SaleId = saleReturn.SaleId,
            ReturnDateUtc = saleReturn.ReturnDateUtc,
            Reason = saleReturn.Reason,
            RefundAmount = saleReturn.RefundAmount,
            RefundMethod = saleReturn.RefundMethod.ToString(),
            LoyaltyPointsReversed = saleReturn.LoyaltyPointsReversed
        };
    }

    public async Task<List<HeldSaleDto>> GetHeldSalesAsync(int cashierUserId, CancellationToken cancellationToken)
    {
        return await _db.HeldSales
            .AsNoTracking()
            .Where(h => !h.IsResumed && h.CashierUserId == cashierUserId)
            .OrderByDescending(h => h.HeldAtUtc)
            .Select(h => new HeldSaleDto
            {
                Id = h.Id,
                ReferenceCode = h.ReferenceCode,
                CustomerId = h.CustomerId,
                CartJson = h.CartJson,
                Notes = h.Notes,
                HeldAtUtc = h.HeldAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<HeldSaleDto> HoldSaleAsync(HoldSaleRequest request, int cashierUserId, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.CartJson))
        {
            throw new ArgumentException("Cart content is required to hold a sale.");
        }

        var openShift = await _db.CashierShifts
            .FirstOrDefaultAsync(s => s.CashierUserId == cashierUserId && s.Status == CashierShiftStatus.Open, cancellationToken)
            ?? throw new DomainException("Open a shift before holding a sale.");

        var refCode = await _docNumbers.NextNumberAsync("HeldSale", "HLD-", cancellationToken);

        var held = new HeldSale
        {
            ReferenceCode = refCode,
            CashierShiftId = openShift.Id,
            CashierUserId = cashierUserId,
            CustomerId = request.CustomerId,
            CartJson = request.CartJson,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            HeldAtUtc = DateTime.UtcNow,
            IsResumed = false
        };

        _db.HeldSales.Add(held);
        await _db.SaveChangesAsync(cancellationToken);

        return new HeldSaleDto
        {
            Id = held.Id,
            ReferenceCode = held.ReferenceCode,
            CustomerId = held.CustomerId,
            CartJson = held.CartJson,
            Notes = held.Notes,
            HeldAtUtc = held.HeldAtUtc
        };
    }

    public async Task DiscardHeldSaleAsync(int id, int cashierUserId, CancellationToken cancellationToken)
    {
        var held = await _db.HeldSales.FirstOrDefaultAsync(h => h.Id == id && h.CashierUserId == cashierUserId, cancellationToken)
            ?? throw new KeyNotFoundException("Held sale not found.");

        _db.HeldSales.Remove(held); // Soft-deleted via interceptor
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> VerifyApproverAsync(
        int actorUserId,
        bool callerCanApprove,
        string? approverUsername,
        string? approverPassword,
        CancellationToken cancellationToken)
    {
        if (callerCanApprove && string.IsNullOrWhiteSpace(approverUsername))
        {
            return actorUserId;
        }

        if (string.IsNullOrWhiteSpace(approverUsername) || string.IsNullOrEmpty(approverPassword))
        {
            throw new UnauthorizedAccessException("Supervisor or Manager approval credentials are required.");
        }

        var approver = await _db.Users
            .Include(u => u.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Username == approverUsername.Trim() && u.IsActive, cancellationToken);

        if (approver is null || !_passwordService.VerifyPassword(approver, approverPassword, out _))
        {
            throw new UnauthorizedAccessException("Invalid approver credentials.");
        }

        var hasPerm = approver.Role.RolePermissions
            .Any(rp => rp.Permission.Code == Permissions.Pos.ApproveVoidReturn);

        if (!hasPerm)
        {
            throw new UnauthorizedAccessException("The specified approver does not have void/return approval permission.");
        }

        return approver.Id;
    }

    private static CashierShiftDto MapShift(CashierShift s, string cashierName) => new()
    {
        Id = s.Id,
        ShiftNumber = s.ShiftNumber,
        CashierUserId = s.CashierUserId,
        CashierName = cashierName,
        OpenedAtUtc = s.OpenedAtUtc,
        ClosedAtUtc = s.ClosedAtUtc,
        OpeningCash = s.OpeningCash,
        ExpectedCash = s.ExpectedCash,
        CountedCash = s.CountedCash,
        CashVariance = s.CashVariance,
        Status = s.Status.ToString(),
        Notes = s.Notes
    };

    private static SaleDto MapSale(Sale s, string cashierName, StoreSetting settings) => new()
    {
        Id = s.Id,
        ReceiptNumber = s.ReceiptNumber,
        IdempotencyKey = s.IdempotencyKey,
        CashierShiftId = s.CashierShiftId,
        CashierName = cashierName,
        CustomerId = s.CustomerId,
        CustomerName = s.Customer is null ? "Walk-in Customer" : $"{s.Customer.FirstName} {s.Customer.LastName}".Trim(),
        SaleDateUtc = s.SaleDateUtc,
        Subtotal = s.Subtotal,
        DiscountAmount = s.DiscountAmount,
        LoyaltyDiscountAmount = s.LoyaltyDiscountAmount,
        LoyaltyPointsRedeemed = s.LoyaltyPointsRedeemed,
        LoyaltyPointsEarned = s.LoyaltyPointsEarned,
        TaxRate = s.TaxRate,
        IsTaxInclusive = s.IsTaxInclusive,
        TaxAmount = s.TaxAmount,
        TotalAmount = s.TotalAmount,
        AmountTendered = s.AmountTendered,
        ChangeAmount = s.ChangeAmount,
        Status = s.Status.ToString(),
        StoreName = settings.StoreName,
        ReceiptFooterText = settings.IsTaxAuthorityRegistered
            ? (settings.ReceiptFooterText ?? "Thank you for your purchase!")
            : "THIS IS NOT AN OFFICIAL RECEIPT",
        IsTaxAuthorityRegistered = settings.IsTaxAuthorityRegistered,
        Lines = s.Lines.Select(l => new SaleLineDto
        {
            Id = l.Id,
            ProductId = l.ProductId,
            ProductName = l.ProductNameSnapshot,
            Quantity = l.Quantity,
            UnitPrice = l.UnitPrice,
            UnitCost = l.UnitCost,
            DiscountAmount = l.DiscountAmount,
            TaxAmount = l.TaxAmount,
            LineTotal = l.LineTotal
        }).ToList(),
        Payments = s.Payments.Select(p => new PaymentDto
        {
            Id = p.Id,
            PaymentMethod = p.PaymentMethod.ToString(),
            Amount = p.Amount,
            ReferenceNumber = p.ReferenceNumber
        }).ToList()
    };
}
