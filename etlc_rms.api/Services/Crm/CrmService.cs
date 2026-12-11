using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Crm;
using etlc_rms.domain.Enums;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Crm;

public interface ICrmService
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(PagedRequest request, bool activeOnly, bool includeArchived, CancellationToken cancellationToken);
    Task<CustomerProfileDto> GetCustomerProfileAsync(int id, CancellationToken cancellationToken);
    Task<CustomerDto> CreateCustomerAsync(SaveCustomerRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<CustomerDto> UpdateCustomerAsync(int id, SaveCustomerRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ArchiveCustomerAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task RestoreCustomerAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<LoyaltyTransactionDto> AdjustLoyaltyAsync(int customerId, AdjustLoyaltyRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<List<PromotionDto>> GetPromotionsAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<PromotionDto> CreatePromotionAsync(SavePromotionRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<PromotionDto> UpdatePromotionAsync(int id, SavePromotionRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
}

public sealed class CrmService : ICrmService
{
    private readonly RmsDbContext _db;
    private readonly IDocumentNumberService _docNumbers;
    private readonly IAuditService _audit;

    public CrmService(RmsDbContext db, IDocumentNumberService docNumbers, IAuditService audit)
    {
        _db = db;
        _docNumbers = docNumbers;
        _audit = audit;
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(PagedRequest request, bool activeOnly, bool includeArchived, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = (includeArchived ? _db.Customers.IgnoreQueryFilters() : _db.Customers)
            .AsNoTracking()
            .Include(c => c.LoyaltyAccount)
            .AsQueryable();

        if (activeOnly)
        {
            query = query.Where(c => c.IsActive && !c.IsDeleted);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(c =>
                c.CustomerNumber.Contains(term) ||
                c.FirstName.Contains(term) ||
                c.LastName.Contains(term) ||
                (c.Phone != null && c.Phone.Contains(term)) ||
                (c.Email != null && c.Email.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var customers = await query
            .OrderBy(c => c.IsDeleted)
            .ThenBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var customerIds = customers.Select(c => c.Id).ToList();
        var stats = await _db.Sales
            .AsNoTracking()
            .Where(s => s.CustomerId.HasValue && customerIds.Contains(s.CustomerId.Value) && s.Status != SaleStatus.Voided)
            .GroupBy(s => s.CustomerId!.Value)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalSpent = g.Sum(s => s.TotalAmount),
                VisitCount = g.Count(),
                LastVisitUtc = g.Max(s => (DateTime?)s.SaleDateUtc)
            })
            .ToDictionaryAsync(x => x.CustomerId, cancellationToken);

        var items = customers.Select(c =>
        {
            stats.TryGetValue(c.Id, out var st);
            return new CustomerDto
            {
                Id = c.Id,
                CustomerNumber = c.CustomerNumber,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Phone = c.Phone,
                Email = c.Email,
                Address = c.Address,
                BirthDate = c.BirthDate,
                ContactConsent = c.ContactConsent,
                IsActive = c.IsActive,
                IsDeleted = c.IsDeleted,
                Notes = c.Notes,
                PointsBalance = c.LoyaltyAccount?.PointsBalance ?? 0m,
                TotalSpent = st?.TotalSpent ?? 0m,
                VisitCount = st?.VisitCount ?? 0,
                LastVisitUtc = st?.LastVisitUtc
            };
        }).ToList();

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CustomerProfileDto> GetCustomerProfileAsync(int id, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .Include(c => c.LoyaltyAccount)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Customer not found.");

        var purchases = await _db.Sales
            .AsNoTracking()
            .Where(s => s.CustomerId == id)
            .OrderByDescending(s => s.SaleDateUtc)
            .Take(50)
            .Select(s => new CustomerPurchaseSummaryDto
            {
                SaleId = s.Id,
                ReceiptNumber = s.ReceiptNumber,
                SaleDateUtc = s.SaleDateUtc,
                TotalAmount = s.TotalAmount,
                Status = s.Status.ToString()
            })
            .ToListAsync(cancellationToken);

        var loyaltyHistory = customer.LoyaltyAccount is null
            ? new List<LoyaltyTransactionDto>()
            : await _db.LoyaltyTransactions
                .AsNoTracking()
                .Where(t => t.LoyaltyAccountId == customer.LoyaltyAccount.Id)
                .OrderByDescending(t => t.CreatedAtUtc)
                .Take(50)
                .Select(t => new LoyaltyTransactionDto
                {
                    Id = t.Id,
                    TransactionType = t.TransactionType.ToString(),
                    PointsDelta = t.PointsDelta,
                    BalanceAfter = t.BalanceAfter,
                    Reason = t.Reason,
                    CreatedAtUtc = t.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);

        var validSales = purchases.Where(p => p.Status != nameof(SaleStatus.Voided)).ToList();

        return new CustomerProfileDto
        {
            Customer = new CustomerDto
            {
                Id = customer.Id,
                CustomerNumber = customer.CustomerNumber,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Phone = customer.Phone,
                Email = customer.Email,
                Address = customer.Address,
                BirthDate = customer.BirthDate,
                ContactConsent = customer.ContactConsent,
                IsActive = customer.IsActive,
                Notes = customer.Notes,
                PointsBalance = customer.LoyaltyAccount?.PointsBalance ?? 0m,
                TotalSpent = validSales.Sum(p => p.TotalAmount),
                VisitCount = validSales.Count,
                LastVisitUtc = validSales.FirstOrDefault()?.SaleDateUtc
            },
            Purchases = purchases,
            LoyaltyHistory = loyaltyHistory
        };
    }

    public async Task<CustomerDto> CreateCustomerAsync(SaveCustomerRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateCustomer(request);

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var customerNumber = await _docNumbers.NextNumberAsync("Customer", "CUST-", cancellationToken);

        var customer = new Customer
        {
            CustomerNumber = customerNumber,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Phone = TrimOrNull(request.Phone),
            Email = TrimOrNull(request.Email),
            Address = TrimOrNull(request.Address),
            BirthDate = request.BirthDate,
            ContactConsent = request.ContactConsent,
            ConsentRecordedAtUtc = request.ContactConsent ? DateTime.UtcNow : null,
            IsActive = request.IsActive,
            Notes = TrimOrNull(request.Notes)
        };

        var loyalty = new LoyaltyAccount
        {
            Customer = customer,
            PointsBalance = 0m,
            LifetimePointsEarned = 0m,
            LifetimePointsRedeemed = 0m
        };

        _db.Customers.Add(customer);
        _db.LoyaltyAccounts.Add(loyalty);
        _audit.AddLog(actorUserId, actorUsername, "Crm.CreateCustomer", nameof(Customer), customer.Id, null, new { customer.CustomerNumber, customer.FirstName, customer.LastName });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return new CustomerDto
        {
            Id = customer.Id,
            CustomerNumber = customer.CustomerNumber,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            BirthDate = customer.BirthDate,
            ContactConsent = customer.ContactConsent,
            IsActive = customer.IsActive,
            Notes = customer.Notes,
            PointsBalance = 0m
        };
    }

    public async Task<CustomerDto> UpdateCustomerAsync(int id, SaveCustomerRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateCustomer(request);

        var customer = await _db.Customers
            .Include(c => c.LoyaltyAccount)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Customer not found.");

        customer.FirstName = request.FirstName.Trim();
        customer.LastName = request.LastName.Trim();
        customer.Phone = TrimOrNull(request.Phone);
        customer.Email = TrimOrNull(request.Email);
        customer.Address = TrimOrNull(request.Address);
        customer.BirthDate = request.BirthDate;
        if (request.ContactConsent && !customer.ContactConsent)
        {
            customer.ConsentRecordedAtUtc = DateTime.UtcNow;
        }
        customer.ContactConsent = request.ContactConsent;
        customer.IsActive = request.IsActive;
        customer.Notes = TrimOrNull(request.Notes);

        _audit.AddLog(actorUserId, actorUsername, "Crm.UpdateCustomer", nameof(Customer), customer.Id, null, new { customer.CustomerNumber, customer.FirstName, customer.LastName, customer.IsActive });
        await _db.SaveChangesAsync(cancellationToken);

        return new CustomerDto
        {
            Id = customer.Id,
            CustomerNumber = customer.CustomerNumber,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            BirthDate = customer.BirthDate,
            ContactConsent = customer.ContactConsent,
            IsActive = customer.IsActive,
            Notes = customer.Notes,
            PointsBalance = customer.LoyaltyAccount?.PointsBalance ?? 0m
        };
    }

    public async Task ArchiveCustomerAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Customer not found.");

        customer.IsActive = false;
        _db.Customers.Remove(customer);
        _audit.AddLog(actorUserId, actorUsername, "Crm.ArchiveCustomer", nameof(Customer), customer.Id, new { customer.CustomerNumber, customer.FirstName, customer.LastName }, new { IsDeleted = true });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreCustomerAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers.IgnoreQueryFilters()
            .Include(c => c.LoyaltyAccount)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Customer not found.");

        customer.IsDeleted = false;
        customer.IsActive = true;
        if (customer.LoyaltyAccount is not null && customer.LoyaltyAccount.IsDeleted)
        {
            customer.LoyaltyAccount.IsDeleted = false;
        }

        _audit.AddLog(actorUserId, actorUsername, "Crm.RestoreCustomer", nameof(Customer), customer.Id, new { IsDeleted = true }, new { IsDeleted = false });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<LoyaltyTransactionDto> AdjustLoyaltyAsync(
        int customerId,
        AdjustLoyaltyRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null || request.PointsDelta == 0 || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Non-zero points delta and reason are required.");
        }

        var customer = await _db.Customers
            .Include(c => c.LoyaltyAccount)
            .FirstOrDefaultAsync(c => c.Id == customerId, cancellationToken)
            ?? throw new KeyNotFoundException("Customer not found.");

        var account = customer.LoyaltyAccount;
        if (account is null)
        {
            account = new LoyaltyAccount { CustomerId = customer.Id };
            _db.LoyaltyAccounts.Add(account);
        }

        var newBalance = decimal.Round(account.PointsBalance + request.PointsDelta, 2);
        if (newBalance < 0)
        {
            throw new DomainException("Loyalty points balance cannot be negative.");
        }

        var oldBalance = account.PointsBalance;
        account.PointsBalance = newBalance;
        if (request.PointsDelta > 0)
        {
            account.LifetimePointsEarned += request.PointsDelta;
        }
        else
        {
            account.LifetimePointsRedeemed += Math.Abs(request.PointsDelta);
        }

        var tx = new LoyaltyTransaction
        {
            LoyaltyAccountId = account.Id,
            TransactionType = LoyaltyTransactionType.Adjustment,
            PointsDelta = decimal.Round(request.PointsDelta, 2),
            BalanceAfter = newBalance,
            Reason = request.Reason.Trim(),
            ApprovedByUserId = actorUserId
        };

        _db.LoyaltyTransactions.Add(tx);
        _audit.AddLog(actorUserId, actorUsername, "Crm.AdjustLoyalty", nameof(LoyaltyAccount), account.Id,
            new { PointsBalance = oldBalance },
            new { PointsBalance = newBalance, request.PointsDelta, request.Reason });

        await _db.SaveChangesAsync(cancellationToken);

        return new LoyaltyTransactionDto
        {
            Id = tx.Id,
            TransactionType = tx.TransactionType.ToString(),
            PointsDelta = tx.PointsDelta,
            BalanceAfter = tx.BalanceAfter,
            Reason = tx.Reason,
            CreatedAtUtc = tx.CreatedAtUtc
        };
    }

    public async Task<List<PromotionDto>> GetPromotionsAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var query = _db.Promotions.AsNoTracking().AsQueryable();
        if (activeOnly)
        {
            query = query.Where(p => p.IsActive && p.StartDateUtc <= now && p.EndDateUtc >= now);
        }

        return await query
            .OrderByDescending(p => p.StartDateUtc)
            .Select(p => MapPromotion(p))
            .ToListAsync(cancellationToken);
    }

    public async Task<PromotionDto> CreatePromotionAsync(SavePromotionRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var discountType = ValidatePromotion(request);
        var code = request.Code.Trim().ToUpperInvariant();

        if (await _db.Promotions.IgnoreQueryFilters().AnyAsync(p => p.Code == code, cancellationToken))
        {
            throw new DomainException($"Promotion code '{code}' already exists.", "CONFLICT");
        }

        var promo = new Promotion
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = TrimOrNull(request.Description),
            DiscountType = discountType,
            DiscountValue = decimal.Round(request.DiscountValue, 2),
            MinimumPurchaseAmount = request.MinimumPurchaseAmount.HasValue ? decimal.Round(request.MinimumPurchaseAmount.Value, 2) : null,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            IsActive = request.IsActive
        };

        _db.Promotions.Add(promo);
        _audit.AddLog(actorUserId, actorUsername, "Crm.CreatePromotion", nameof(Promotion), promo.Id, null, new { promo.Code, promo.Name, promo.DiscountValue });
        await _db.SaveChangesAsync(cancellationToken);

        return MapPromotion(promo);
    }

    public async Task<PromotionDto> UpdatePromotionAsync(int id, SavePromotionRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var discountType = ValidatePromotion(request);
        var promo = await _db.Promotions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Promotion not found.");

        var code = request.Code.Trim().ToUpperInvariant();
        if (await _db.Promotions.IgnoreQueryFilters().AnyAsync(p => p.Code == code && p.Id != id, cancellationToken))
        {
            throw new DomainException($"Promotion code '{code}' already exists.", "CONFLICT");
        }

        promo.Code = code;
        promo.Name = request.Name.Trim();
        promo.Description = TrimOrNull(request.Description);
        promo.DiscountType = discountType;
        promo.DiscountValue = decimal.Round(request.DiscountValue, 2);
        promo.MinimumPurchaseAmount = request.MinimumPurchaseAmount.HasValue ? decimal.Round(request.MinimumPurchaseAmount.Value, 2) : null;
        promo.StartDateUtc = request.StartDateUtc;
        promo.EndDateUtc = request.EndDateUtc;
        promo.IsActive = request.IsActive;

        _audit.AddLog(actorUserId, actorUsername, "Crm.UpdatePromotion", nameof(Promotion), promo.Id, null, new { promo.Code, promo.Name, promo.IsActive });
        await _db.SaveChangesAsync(cancellationToken);

        return MapPromotion(promo);
    }

    private static void ValidateCustomer(SaveCustomerRequest request)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (string.IsNullOrWhiteSpace(request.FirstName)) throw new ArgumentException("First name is required.");
        if (string.IsNullOrWhiteSpace(request.LastName)) throw new ArgumentException("Last name is required.");
    }

    private static DiscountType ValidatePromotion(SavePromotionRequest request)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (string.IsNullOrWhiteSpace(request.Code)) throw new ArgumentException("Promotion code is required.");
        if (string.IsNullOrWhiteSpace(request.Name)) throw new ArgumentException("Promotion name is required.");
        if (!Enum.TryParse<DiscountType>(request.DiscountType, true, out var discountType))
        {
            throw new ArgumentException("Discount type must be 'Percentage' or 'FixedAmount'.");
        }
        if (request.DiscountValue <= 0) throw new ArgumentException("Discount value must be greater than zero.");
        if (discountType == DiscountType.Percentage && request.DiscountValue > 100)
        {
            throw new ArgumentException("Percentage discount cannot exceed 100%.");
        }
        if (request.EndDateUtc <= request.StartDateUtc)
        {
            throw new ArgumentException("End date must be after start date.");
        }
        return discountType;
    }

    private static string? TrimOrNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static PromotionDto MapPromotion(Promotion p) => new()
    {
        Id = p.Id,
        Code = p.Code,
        Name = p.Name,
        Description = p.Description,
        DiscountType = p.DiscountType.ToString(),
        DiscountValue = p.DiscountValue,
        MinimumPurchaseAmount = p.MinimumPurchaseAmount,
        StartDateUtc = p.StartDateUtc,
        EndDateUtc = p.EndDateUtc,
        IsActive = p.IsActive
    };
}
