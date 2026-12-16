using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Common;
using etlc_rms.contracts.Crm;
using etlc_rms.domain.Entities.Crm;
using etlc_rms.domain.Enums;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Crm;

public interface ICrmExtendedService
{
    Task<List<CustomerTicketDto>> GetTicketsAsync(string? search, string? status, CancellationToken cancellationToken);
    Task<CustomerTicketDto> CreateTicketAsync(CreateCustomerTicketRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<CustomerTicketDto> UpdateTicketStatusAsync(int id, UpdateCustomerTicketStatusRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<List<WarrantyRecordDto>> GetWarrantiesAsync(string? search, string? status, CancellationToken cancellationToken);
    Task<WarrantyRecordDto> CreateWarrantyAsync(CreateWarrantyRecordRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<WarrantyRecordDto> UpdateWarrantyStatusAsync(int id, UpdateWarrantyStatusRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<List<InstallmentPlanDto>> GetInstallmentPlansAsync(string? search, string? status, CancellationToken cancellationToken);
    Task<InstallmentPlanDto> CreateInstallmentPlanAsync(CreateInstallmentPlanRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<InstallmentPlanDto> RecordInstallmentPaymentAsync(int planId, RecordInstallmentPaymentRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
}

public sealed class CrmExtendedService : ICrmExtendedService
{
    private readonly RmsDbContext _db;
    private readonly IDocumentNumberService _docNumbers;
    private readonly IAuditService _audit;

    public CrmExtendedService(RmsDbContext db, IDocumentNumberService docNumbers, IAuditService audit)
    {
        _db = db;
        _docNumbers = docNumbers;
        _audit = audit;
    }

    public async Task<List<CustomerTicketDto>> GetTicketsAsync(string? search, string? status, CancellationToken cancellationToken)
    {
        var query = _db.CustomerTickets.AsNoTracking().Include(t => t.Customer).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t =>
                t.TicketNumber.Contains(term) ||
                t.Subject.Contains(term) ||
                t.Customer.FirstName.Contains(term) ||
                t.Customer.LastName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<CustomerTicketStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(t => t.Status == parsedStatus);
        }

        var items = await query.OrderByDescending(t => t.CreatedAtUtc).Take(200).ToListAsync(cancellationToken);
        return items.Select(MapTicket).ToList();
    }

    public async Task<CustomerTicketDto> CreateTicketAsync(CreateCustomerTicketRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0)
            throw new DomainException("Please select a customer.");
        if (string.IsNullOrWhiteSpace(request.Subject))
            throw new DomainException("Subject is required.");
        if (string.IsNullOrWhiteSpace(request.Description))
            throw new DomainException("Description is required.");

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken)
            ?? throw new DomainException("Customer not found.");

        if (!Enum.TryParse<CustomerTicketType>(request.Type ?? "Inquiry", true, out var ticketType))
            ticketType = CustomerTicketType.Inquiry;

        var ticketNumber = await _docNumbers.NextNumberAsync("CustomerTicket", "TKT-", cancellationToken);

        var ticket = new CustomerTicket
        {
            TicketNumber = ticketNumber,
            CustomerId = customer.Id,
            Customer = customer,
            Type = ticketType,
            Subject = request.Subject.Trim(),
            Description = request.Description.Trim(),
            Status = CustomerTicketStatus.Open,
            CreatedBy = actorUserId
        };

        _db.CustomerTickets.Add(ticket);
        _audit.AddLog(actorUserId, actorUsername, "Crm.TicketCreated", nameof(CustomerTicket), null, null, new { ticket.TicketNumber, ticket.Type, ticket.Subject });
        await _db.SaveChangesAsync(cancellationToken);

        return MapTicket(ticket);
    }

    public async Task<CustomerTicketDto> UpdateTicketStatusAsync(int id, UpdateCustomerTicketStatusRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var ticket = await _db.CustomerTickets.Include(t => t.Customer).FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new DomainException("Customer ticket not found.");

        if (!Enum.TryParse<CustomerTicketStatus>(request.Status, true, out var newStatus))
            throw new DomainException("Invalid ticket status.");

        var oldStatus = ticket.Status.ToString();
        ticket.Status = newStatus;
        if (!string.IsNullOrWhiteSpace(request.ResolutionNotes))
            ticket.ResolutionNotes = request.ResolutionNotes.Trim();

        if (newStatus is CustomerTicketStatus.Resolved or CustomerTicketStatus.Closed)
        {
            ticket.ResolvedAtUtc = DateTime.UtcNow;
            ticket.ResolvedByUserId = actorUserId;
        }

        ticket.UpdatedAtUtc = DateTime.UtcNow;
        _audit.AddLog(actorUserId, actorUsername, "Crm.TicketStatusUpdated", nameof(CustomerTicket), ticket.Id, new { Status = oldStatus }, new { Status = newStatus.ToString(), ticket.ResolutionNotes });
        await _db.SaveChangesAsync(cancellationToken);

        return MapTicket(ticket);
    }

    public async Task<List<WarrantyRecordDto>> GetWarrantiesAsync(string? search, string? status, CancellationToken cancellationToken)
    {
        var query = _db.WarrantyRecords.AsNoTracking()
            .Include(w => w.Customer)
            .Include(w => w.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(w =>
                w.WarrantyNumber.Contains(term) ||
                w.SerialNumber.Contains(term) ||
                w.Product.Name.Contains(term) ||
                w.Customer.FirstName.Contains(term) ||
                w.Customer.LastName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<WarrantyStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(w => w.Status == parsedStatus);
        }

        var items = await query.OrderByDescending(w => w.CreatedAtUtc).Take(200).ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        return items.Select(w => MapWarranty(w, now)).ToList();
    }

    public async Task<WarrantyRecordDto> CreateWarrantyAsync(CreateWarrantyRecordRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0)
            throw new DomainException("Please select a customer.");
        if (request.ProductId <= 0)
            throw new DomainException("Please select a product.");
        if (string.IsNullOrWhiteSpace(request.SerialNumber))
            throw new DomainException("Serial number is required.");
        if (request.WarrantyMonths <= 0 || request.WarrantyMonths > 120)
            throw new DomainException("Warranty period must be between 1 and 120 months.");

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken)
            ?? throw new DomainException("Customer not found.");
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken)
            ?? throw new DomainException("Product not found.");

        var warrantyNumber = await _docNumbers.NextNumberAsync("WarrantyRecord", "WRN-", cancellationToken);
        var purchaseDate = request.PurchaseDateUtc == default ? DateTime.UtcNow : request.PurchaseDateUtc;
        var expiryDate = purchaseDate.AddMonths(request.WarrantyMonths);

        var record = new WarrantyRecord
        {
            WarrantyNumber = warrantyNumber,
            CustomerId = customer.Id,
            Customer = customer,
            SaleId = request.SaleId,
            ProductId = product.Id,
            Product = product,
            SerialNumber = request.SerialNumber.Trim(),
            PurchaseDateUtc = purchaseDate,
            WarrantyMonths = request.WarrantyMonths,
            ExpiryDateUtc = expiryDate,
            Status = expiryDate < DateTime.UtcNow ? WarrantyStatus.Expired : WarrantyStatus.Active,
            CreatedBy = actorUserId
        };

        _db.WarrantyRecords.Add(record);
        _audit.AddLog(actorUserId, actorUsername, "Crm.WarrantyCreated", nameof(WarrantyRecord), null, null, new { record.WarrantyNumber, record.SerialNumber, record.ProductId });
        await _db.SaveChangesAsync(cancellationToken);

        return MapWarranty(record, DateTime.UtcNow);
    }

    public async Task<WarrantyRecordDto> UpdateWarrantyStatusAsync(int id, UpdateWarrantyStatusRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var record = await _db.WarrantyRecords
            .Include(w => w.Customer)
            .Include(w => w.Product)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken)
            ?? throw new DomainException("Warranty record not found.");

        if (!Enum.TryParse<WarrantyStatus>(request.Status, true, out var newStatus))
            throw new DomainException("Invalid warranty status.");

        var oldStatus = record.Status.ToString();
        record.Status = newStatus;
        if (!string.IsNullOrWhiteSpace(request.ClaimNotes))
            record.ClaimNotes = request.ClaimNotes.Trim();
        if (newStatus == WarrantyStatus.Claimed)
            record.ClaimedAtUtc = DateTime.UtcNow;

        record.UpdatedAtUtc = DateTime.UtcNow;
        _audit.AddLog(actorUserId, actorUsername, "Crm.WarrantyUpdated", nameof(WarrantyRecord), record.Id, new { Status = oldStatus }, new { Status = newStatus.ToString(), record.ClaimNotes });
        await _db.SaveChangesAsync(cancellationToken);

        return MapWarranty(record, DateTime.UtcNow);
    }

    public async Task<List<InstallmentPlanDto>> GetInstallmentPlansAsync(string? search, string? status, CancellationToken cancellationToken)
    {
        var query = _db.InstallmentPlans.AsNoTracking()
            .Include(p => p.Customer)
            .Include(p => p.Payments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.PlanNumber.Contains(term) ||
                p.ProductDescription.Contains(term) ||
                p.Customer.FirstName.Contains(term) ||
                p.Customer.LastName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<InstallmentPlanStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(p => p.Status == parsedStatus);
        }

        var items = await query.OrderByDescending(p => p.CreatedAtUtc).Take(200).ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        return items.Select(p => MapPlan(p, now)).ToList();
    }

    public async Task<InstallmentPlanDto> CreateInstallmentPlanAsync(CreateInstallmentPlanRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request.CustomerId <= 0)
            throw new DomainException("Please select a customer.");
        if (string.IsNullOrWhiteSpace(request.ProductDescription))
            throw new DomainException("Item description is required.");
        if (request.TotalAmount <= 0)
            throw new DomainException("Total amount must be greater than zero.");
        if (request.DownPayment < 0 || request.DownPayment >= request.TotalAmount)
            throw new DomainException("Down payment must be at least 0 and less than the total amount.");
        if (request.TermMonths <= 0 || request.TermMonths > 60)
            throw new DomainException("Term must be between 1 and 60 months.");
        if (request.InterestRatePercent < 0 || request.InterestRatePercent > 100)
            throw new DomainException("Interest rate must be between 0% and 100%.");

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken)
            ?? throw new DomainException("Customer not found.");

        var principal = request.TotalAmount - request.DownPayment;
        var interestAmount = Math.Round(principal * (request.InterestRatePercent / 100m), 2, MidpointRounding.AwayFromZero);
        var financedTotal = principal + interestAmount;
        var monthly = Math.Round(financedTotal / request.TermMonths, 2, MidpointRounding.AwayFromZero);

        var startDate = request.StartDateUtc == default ? DateTime.UtcNow : request.StartDateUtc;
        var planNumber = await _docNumbers.NextNumberAsync("InstallmentPlan", "INS-", cancellationToken);

        var plan = new InstallmentPlan
        {
            PlanNumber = planNumber,
            CustomerId = customer.Id,
            Customer = customer,
            SaleId = request.SaleId,
            ProductDescription = request.ProductDescription.Trim(),
            TotalAmount = request.TotalAmount,
            DownPayment = request.DownPayment,
            FinancedAmount = financedTotal,
            InterestRatePercent = request.InterestRatePercent,
            TermMonths = request.TermMonths,
            MonthlyAmortization = monthly,
            RemainingBalance = financedTotal,
            StartDateUtc = startDate,
            NextDueDateUtc = startDate.AddMonths(1),
            Status = InstallmentPlanStatus.Active,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            CreatedBy = actorUserId
        };

        _db.InstallmentPlans.Add(plan);
        _audit.AddLog(actorUserId, actorUsername, "Crm.InstallmentPlanCreated", nameof(InstallmentPlan), null, null, new { plan.PlanNumber, plan.CustomerId, plan.TotalAmount, plan.FinancedAmount, plan.TermMonths });
        await _db.SaveChangesAsync(cancellationToken);

        return MapPlan(plan, DateTime.UtcNow);
    }

    public async Task<InstallmentPlanDto> RecordInstallmentPaymentAsync(int planId, RecordInstallmentPaymentRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var plan = await _db.InstallmentPlans
            .Include(p => p.Customer)
            .Include(p => p.Payments)
            .FirstOrDefaultAsync(p => p.Id == planId, cancellationToken)
            ?? throw new DomainException("Installment plan not found.");

        if (plan.Status is InstallmentPlanStatus.Completed or InstallmentPlanStatus.Cancelled)
            throw new DomainException("Cannot record payment on a completed or cancelled installment plan.");
        if (request.AmountPaid <= 0)
            throw new DomainException("Payment amount must be greater than zero.");
        if (request.AmountPaid > plan.RemainingBalance)
            throw new DomainException($"Payment amount cannot exceed remaining balance ({plan.RemainingBalance:N2}).");

        if (!Enum.TryParse<PaymentMethod>(request.PaymentMethod ?? "Cash", true, out var method))
            method = PaymentMethod.Cash;

        var receiptNumber = await _docNumbers.NextNumberAsync("InstallmentPayment", "IPR-", cancellationToken);
        var now = DateTime.UtcNow;

        var payment = new InstallmentPayment
        {
            InstallmentPlanId = plan.Id,
            ReceiptNumber = receiptNumber,
            AmountPaid = request.AmountPaid,
            PaymentMethod = method,
            ReferenceNumber = string.IsNullOrWhiteSpace(request.ReferenceNumber) ? null : request.ReferenceNumber.Trim(),
            PaidAtUtc = now,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            CreatedBy = actorUserId
        };

        plan.Payments.Add(payment);
        plan.RemainingBalance = Math.Max(0m, plan.RemainingBalance - request.AmountPaid);
        if (plan.RemainingBalance == 0m)
        {
            plan.Status = InstallmentPlanStatus.Completed;
        }
        else
        {
            plan.NextDueDateUtc = plan.NextDueDateUtc.AddMonths(1);
            plan.Status = plan.NextDueDateUtc < now ? InstallmentPlanStatus.Overdue : InstallmentPlanStatus.Active;
        }
        plan.UpdatedAtUtc = now;

        _audit.AddLog(actorUserId, actorUsername, "Crm.InstallmentPaymentRecorded", nameof(InstallmentPlan), plan.Id, null, new { receiptNumber, request.AmountPaid, plan.RemainingBalance, Status = plan.Status.ToString() });
        await _db.SaveChangesAsync(cancellationToken);

        return MapPlan(plan, now);
    }

    private static CustomerTicketDto MapTicket(CustomerTicket t) => new()
    {
        Id = t.Id,
        TicketNumber = t.TicketNumber,
        CustomerId = t.CustomerId,
        CustomerName = t.Customer != null ? $"{t.Customer.FirstName} {t.Customer.LastName}".Trim() : string.Empty,
        Type = t.Type.ToString(),
        Subject = t.Subject,
        Description = t.Description,
        Status = t.Status.ToString(),
        ResolutionNotes = t.ResolutionNotes ?? string.Empty,
        CreatedAtUtc = t.CreatedAtUtc,
        ResolvedAtUtc = t.ResolvedAtUtc
    };

    private static WarrantyRecordDto MapWarranty(WarrantyRecord w, DateTime now)
    {
        var effectiveStatus = w.Status == WarrantyStatus.Active && w.ExpiryDateUtc < now
            ? WarrantyStatus.Expired
            : w.Status;

        return new WarrantyRecordDto
        {
            Id = w.Id,
            WarrantyNumber = w.WarrantyNumber,
            CustomerId = w.CustomerId,
            CustomerName = w.Customer != null ? $"{w.Customer.FirstName} {w.Customer.LastName}".Trim() : string.Empty,
            SaleId = w.SaleId,
            ProductId = w.ProductId,
            ProductName = w.Product?.Name ?? string.Empty,
            SerialNumber = w.SerialNumber,
            PurchaseDateUtc = w.PurchaseDateUtc,
            WarrantyMonths = w.WarrantyMonths,
            ExpiryDateUtc = w.ExpiryDateUtc,
            Status = effectiveStatus.ToString(),
            ClaimNotes = w.ClaimNotes ?? string.Empty,
            ClaimedAtUtc = w.ClaimedAtUtc
        };
    }

    private static InstallmentPlanDto MapPlan(InstallmentPlan p, DateTime now)
    {
        var effectiveStatus = p.Status == InstallmentPlanStatus.Active && p.RemainingBalance > 0 && p.NextDueDateUtc < now
            ? InstallmentPlanStatus.Overdue
            : p.Status;

        return new InstallmentPlanDto
        {
            Id = p.Id,
            PlanNumber = p.PlanNumber,
            CustomerId = p.CustomerId,
            CustomerName = p.Customer != null ? $"{p.Customer.FirstName} {p.Customer.LastName}".Trim() : string.Empty,
            SaleId = p.SaleId,
            ProductDescription = p.ProductDescription,
            TotalAmount = p.TotalAmount,
            DownPayment = p.DownPayment,
            FinancedAmount = p.FinancedAmount,
            InterestRatePercent = p.InterestRatePercent,
            TermMonths = p.TermMonths,
            MonthlyAmortization = p.MonthlyAmortization,
            RemainingBalance = p.RemainingBalance,
            StartDateUtc = p.StartDateUtc,
            NextDueDateUtc = p.NextDueDateUtc,
            Status = effectiveStatus.ToString(),
            Notes = p.Notes ?? string.Empty,
            Payments = p.Payments
                .OrderByDescending(pay => pay.PaidAtUtc)
                .Select(pay => new InstallmentPaymentDto
                {
                    Id = pay.Id,
                    InstallmentPlanId = pay.InstallmentPlanId,
                    ReceiptNumber = pay.ReceiptNumber,
                    AmountPaid = pay.AmountPaid,
                    PaymentMethod = pay.PaymentMethod.ToString(),
                    ReferenceNumber = pay.ReferenceNumber ?? string.Empty,
                    PaidAtUtc = pay.PaidAtUtc,
                    Notes = pay.Notes ?? string.Empty
                })
                .ToList()
        };
    }
}
