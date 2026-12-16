using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Disbursement;
using etlc_rms.domain.Entities.Disbursement;
using etlc_rms.domain.Enums;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Files;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Disbursement;

public interface IDisbursementService
{
    Task<PagedResult<SupplierInvoiceDto>> GetInvoicesAsync(PagedRequest request, string? status, bool? discrepancyOnly, CancellationToken cancellationToken);
    Task<SupplierInvoiceDto> CreateInvoiceAsync(CreateSupplierInvoiceRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<PagedResult<DisbursementDto>> GetDisbursementsAsync(PagedRequest request, string? status, CancellationToken cancellationToken);
    Task<DisbursementDto> CreateDisbursementAsync(CreateDisbursementRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<DisbursementDto> ReverseDisbursementAsync(int id, ReverseDisbursementRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<List<ExpenseCategoryDto>> GetExpenseCategoriesAsync(CancellationToken cancellationToken);
    Task<PagedResult<ExpenseDto>> GetExpensesAsync(PagedRequest request, int? categoryId, string? status, CancellationToken cancellationToken);
    Task<ExpenseDto> CreateExpenseAsync(CreateExpenseRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<ExpenseDto> ReverseExpenseAsync(int id, ReverseDisbursementRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<AttachmentDto> UploadAttachmentAsync(string entityType, int entityId, string fileName, string contentType, Stream content, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<(byte[] Bytes, string FileName, string ContentType)> DownloadAttachmentAsync(int id, CancellationToken cancellationToken);
}

public sealed class DisbursementService : IDisbursementService
{
    private readonly RmsDbContext _db;
    private readonly IDocumentNumberService _docNumbers;
    private readonly IAuditService _audit;
    private readonly IFileStorageService _files;

    public DisbursementService(
        RmsDbContext db,
        IDocumentNumberService docNumbers,
        IAuditService audit,
        IFileStorageService files)
    {
        _db = db;
        _docNumbers = docNumbers;
        _audit = audit;
        _files = files;
    }

    public async Task<PagedResult<SupplierInvoiceDto>> GetInvoicesAsync(
        PagedRequest request,
        string? status,
        bool? discrepancyOnly,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.SupplierInvoices
            .AsNoTracking()
            .Include(i => i.Supplier)
            .Include(i => i.PurchaseOrder)
            .Include(i => i.GoodsReceipt)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<SupplierInvoiceStatus>(status, true, out var parsed))
        {
            query = query.Where(i => i.Status == parsed);
        }

        if (discrepancyOnly == true)
        {
            query = query.Where(i => i.HasMatchDiscrepancy);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(i =>
                i.InvoiceNumber.Contains(term) ||
                i.Supplier.Name.Contains(term) ||
                (i.PurchaseOrder != null && i.PurchaseOrder.OrderNumber.Contains(term)) ||
                (i.GoodsReceipt != null && i.GoodsReceipt.ReceiptNumber.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var entities = await query
            .OrderByDescending(i => i.InvoiceDateUtc)
            .ThenByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<SupplierInvoiceDto>
        {
            Items = entities.Select(MapInvoice).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<SupplierInvoiceDto> CreateInvoiceAsync(
        CreateSupplierInvoiceRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (string.IsNullOrWhiteSpace(request.InvoiceNumber)) throw new ArgumentException("Supplier invoice number is required.");
        if (request.InvoicedAmount <= 0) throw new ArgumentException("Invoiced amount must be greater than zero.");

        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == request.SupplierId, cancellationToken)
            ?? throw new ArgumentException("Selected supplier does not exist.");

        var invoiceNo = request.InvoiceNumber.Trim().ToUpperInvariant();
        if (await _db.SupplierInvoices.IgnoreQueryFilters().AnyAsync(i => i.InvoiceNumber == invoiceNo && i.SupplierId == supplier.Id, cancellationToken))
        {
            throw new DomainException($"Invoice '{invoiceNo}' already exists for this supplier.", "CONFLICT");
        }

        decimal acceptedPayable = decimal.Round(request.InvoicedAmount, 2);
        string? autoDiscrepancyNote = null;

        domain.Entities.Purchasing.PurchaseOrder? po = null;
        domain.Entities.Purchasing.GoodsReceipt? gr = null;

        if (request.GoodsReceiptId.HasValue && request.GoodsReceiptId.Value > 0)
        {
            gr = await _db.GoodsReceipts
                .Include(g => g.Lines)
                .Include(g => g.PurchaseOrder)
                .FirstOrDefaultAsync(g => g.Id == request.GoodsReceiptId.Value, cancellationToken)
                ?? throw new ArgumentException("Selected goods receipt does not exist.");

            po = gr.PurchaseOrder;
            if (po.SupplierId != supplier.Id)
            {
                throw new DomainException("Selected goods receipt belongs to a different supplier.");
            }

            acceptedPayable = decimal.Round(gr.Lines.Sum(l => l.AcceptedQuantity * l.UnitCost), 2);
        }
        else if (request.PurchaseOrderId.HasValue && request.PurchaseOrderId.Value > 0)
        {
            po = await _db.PurchaseOrders
                .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId.Value, cancellationToken)
                ?? throw new ArgumentException("Selected purchase order does not exist.");

            if (po.SupplierId != supplier.Id)
            {
                throw new DomainException("Selected purchase order belongs to a different supplier.");
            }

            acceptedPayable = decimal.Round(po.TotalAmount, 2);
        }

        var invoiced = decimal.Round(request.InvoicedAmount, 2);
        var diff = decimal.Round(invoiced - acceptedPayable, 2);
        bool hasDiscrepancy = Math.Abs(diff) > 0.01m;

        if (hasDiscrepancy)
        {
            autoDiscrepancyNote = $"3-Way Match Discrepancy: Invoiced {invoiced:N2} vs. Accepted Payable {acceptedPayable:N2} (Diff: {diff:+0.00;-0.00;0.00}).";
        }

        var combinedNotes = string.Join(" ", new[] { autoDiscrepancyNote, request.DiscrepancyNotes?.Trim() }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        var invoiceDate = request.InvoiceDateUtc == default ? DateTime.UtcNow : request.InvoiceDateUtc;
        var dueDate = request.DueDateUtc ?? invoiceDate.AddDays(supplier.PaymentTermsDays);

        var invoice = new SupplierInvoice
        {
            InvoiceNumber = invoiceNo,
            SupplierId = supplier.Id,
            PurchaseOrderId = po?.Id,
            GoodsReceiptId = gr?.Id,
            InvoiceDateUtc = invoiceDate,
            DueDateUtc = dueDate,
            InvoicedAmount = invoiced,
            AcceptedPayableAmount = acceptedPayable,
            PaidAmount = 0m,
            BalanceAmount = acceptedPayable,
            HasMatchDiscrepancy = hasDiscrepancy,
            DiscrepancyNotes = string.IsNullOrWhiteSpace(combinedNotes) ? null : combinedNotes,
            Status = SupplierInvoiceStatus.Unpaid,
            CreatedBy = actorUserId
        };

        _db.SupplierInvoices.Add(invoice);
        _audit.AddLog(actorUserId, actorUsername, "Disbursement.CreateInvoice", nameof(SupplierInvoice), invoice.Id, null,
            new { invoice.InvoiceNumber, Supplier = supplier.Name, invoice.InvoicedAmount, invoice.AcceptedPayableAmount, invoice.HasMatchDiscrepancy });

        await _db.SaveChangesAsync(cancellationToken);

        invoice.Supplier = supplier;
        invoice.PurchaseOrder = po;
        invoice.GoodsReceipt = gr;
        return MapInvoice(invoice);
    }

    public async Task<PagedResult<DisbursementDto>> GetDisbursementsAsync(
        PagedRequest request,
        string? status,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.Disbursements
            .AsNoTracking()
            .Include(d => d.SupplierInvoice)
                .ThenInclude(i => i.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DisbursementStatus>(status, true, out var parsed))
        {
            query = query.Where(d => d.Status == parsed);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(d =>
                d.DisbursementNumber.Contains(term) ||
                d.SupplierInvoice.InvoiceNumber.Contains(term) ||
                d.SupplierInvoice.Supplier.Name.Contains(term) ||
                (d.ReferenceNumber != null && d.ReferenceNumber.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var entities = await query
            .OrderByDescending(d => d.PaymentDateUtc)
            .ThenByDescending(d => d.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<DisbursementDto>
        {
            Items = entities.Select(MapDisbursement).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<DisbursementDto> CreateDisbursementAsync(
        CreateDisbursementRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (request.Amount <= 0) throw new ArgumentException("Payment amount must be greater than zero.");
        if (!Enum.TryParse<PaymentMethod>(request.PaymentMethod, true, out var method))
        {
            method = PaymentMethod.BankTransfer;
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var invoice = await _db.SupplierInvoices
            .Include(i => i.Supplier)
            .FirstOrDefaultAsync(i => i.Id == request.SupplierInvoiceId, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier invoice not found.");

        var amount = decimal.Round(request.Amount, 2);
        if (amount > invoice.BalanceAmount)
        {
            throw new DomainException($"Payment amount ({amount:N2}) exceeds remaining invoice balance ({invoice.BalanceAmount:N2}).");
        }

        var voucherNo = await _docNumbers.NextNumberAsync("Disbursement", "DV-", cancellationToken);

        var disbursement = new domain.Entities.Disbursement.Disbursement
        {
            DisbursementNumber = voucherNo,
            SupplierInvoiceId = invoice.Id,
            PaymentDateUtc = request.PaymentDateUtc ?? DateTime.UtcNow,
            Amount = amount,
            PaymentMethod = method,
            ReferenceNumber = string.IsNullOrWhiteSpace(request.ReferenceNumber) ? null : request.ReferenceNumber.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            Status = DisbursementStatus.Posted,
            CreatedBy = actorUserId
        };

        invoice.PaidAmount = decimal.Round(invoice.PaidAmount + amount, 2);
        invoice.BalanceAmount = Math.Max(0m, decimal.Round(invoice.AcceptedPayableAmount - invoice.PaidAmount, 2));
        invoice.Status = invoice.BalanceAmount <= 0m ? SupplierInvoiceStatus.Paid : SupplierInvoiceStatus.PartiallyPaid;

        if (invoice.Status == SupplierInvoiceStatus.Paid && invoice.PurchaseOrderId.HasValue)
        {
            var po = await _db.PurchaseOrders
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Id == invoice.PurchaseOrderId.Value, cancellationToken);

            if (po != null && po.Status != PurchaseOrderStatus.Received && po.Status != PurchaseOrderStatus.Closed && po.Status != PurchaseOrderStatus.Cancelled)
            {
                var pendingLines = po.Lines.Where(l => l.OrderedQuantity - l.ReceivedQuantity > 0m).ToList();
                if (pendingLines.Count > 0)
                {
                    var grNo = await _docNumbers.NextNumberAsync("GoodsReceipt", "GR-", cancellationToken);
                    var now = DateTime.UtcNow;
                    var receipt = new domain.Entities.Purchasing.GoodsReceipt
                    {
                        ReceiptNumber = grNo,
                        PurchaseOrderId = po.Id,
                        ReceivedDateUtc = now,
                        ReceivedByUserId = actorUserId,
                        DeliveryNoteNumber = "AUTO-PAID-" + voucherNo,
                        Notes = "Auto-received upon full disbursement payment.",
                        CreatedBy = actorUserId
                    };

                    foreach (var line in pendingLines)
                    {
                        var qty = line.OrderedQuantity - line.ReceivedQuantity;
                        receipt.Lines.Add(new domain.Entities.Purchasing.GoodsReceiptLine
                        {
                            PurchaseOrderLineId = line.Id,
                            ProductId = line.ProductId,
                            AcceptedQuantity = qty,
                            DamagedQuantity = 0m,
                            MissingQuantity = 0m,
                            UnitCost = line.UnitCost,
                            CreatedBy = actorUserId
                        });

                        line.ReceivedQuantity += qty;

                        var balance = await _db.StockBalances.FirstOrDefaultAsync(b => b.ProductId == line.ProductId, cancellationToken);
                        if (balance != null)
                        {
                            var beforeQty = balance.QuantityOnHand;
                            var newQty = beforeQty + qty;
                            if (newQty > 0m)
                            {
                                balance.AverageUnitCost = decimal.Round(((beforeQty * balance.AverageUnitCost) + (qty * line.UnitCost)) / newQty, 2);
                            }
                            balance.QuantityOnHand = newQty;

                            _db.StockMovements.Add(new domain.Entities.Inventory.StockMovement
                            {
                                ProductId = line.ProductId,
                                MovementType = StockMovementType.GoodsReceipt,
                                QuantityDelta = qty,
                                QuantityAfter = newQty,
                                UnitCost = line.UnitCost,
                                ReferenceType = "GoodsReceipt",
                                ReferenceNumber = grNo,
                                Notes = "Auto-received via Disbursement " + voucherNo,
                                CreatedBy = actorUserId
                            });
                        }
                    }

                    _db.GoodsReceipts.Add(receipt);
                }

                po.Status = PurchaseOrderStatus.Received;
                po.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        _db.Disbursements.Add(disbursement);
        _audit.AddLog(actorUserId, actorUsername, "Disbursement.CreatePayment", nameof(domain.Entities.Disbursement.Disbursement), disbursement.Id, null,
            new { disbursement.DisbursementNumber, invoice.InvoiceNumber, disbursement.Amount, PaymentMethod = method.ToString() });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        disbursement.SupplierInvoice = invoice;
        return MapDisbursement(disbursement);
    }

    public async Task<DisbursementDto> ReverseDisbursementAsync(
        int id,
        ReverseDisbursementRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Reversal reason is required.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var disbursement = await _db.Disbursements
            .Include(d => d.SupplierInvoice)
                .ThenInclude(i => i.Supplier)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Disbursement not found.");

        if (disbursement.Status == DisbursementStatus.Reversed)
        {
            throw new DomainException("This disbursement has already been reversed.");
        }

        disbursement.Status = DisbursementStatus.Reversed;
        disbursement.ReversedByUserId = actorUserId;
        disbursement.ReversedAtUtc = DateTime.UtcNow;
        disbursement.ReversalReason = request.Reason.Trim();

        var invoice = disbursement.SupplierInvoice;
        invoice.PaidAmount = Math.Max(0m, decimal.Round(invoice.PaidAmount - disbursement.Amount, 2));
        invoice.BalanceAmount = decimal.Round(invoice.AcceptedPayableAmount - invoice.PaidAmount, 2);
        invoice.Status = invoice.PaidAmount <= 0m ? SupplierInvoiceStatus.Unpaid : SupplierInvoiceStatus.PartiallyPaid;

        _audit.AddLog(actorUserId, actorUsername, "Disbursement.ReversePayment", nameof(domain.Entities.Disbursement.Disbursement), disbursement.Id,
            new { Status = "Posted" },
            new { Status = "Reversed", disbursement.ReversalReason });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return MapDisbursement(disbursement);
    }

    public async Task<List<ExpenseCategoryDto>> GetExpenseCategoriesAsync(CancellationToken cancellationToken)
    {
        return await _db.ExpenseCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new ExpenseCategoryDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<ExpenseDto>> GetExpensesAsync(
        PagedRequest request,
        int? categoryId,
        string? status,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.Expenses
            .AsNoTracking()
            .Include(e => e.ExpenseCategory)
            .Include(e => e.Attachment)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(e => e.ExpenseCategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DisbursementStatus>(status, true, out var parsed))
        {
            query = query.Where(e => e.Status == parsed);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(e =>
                e.ExpenseNumber.Contains(term) ||
                e.Description.Contains(term) ||
                (e.Payee != null && e.Payee.Contains(term)) ||
                e.ExpenseCategory.Name.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var entities = await query
            .OrderByDescending(e => e.ExpenseDateUtc)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ExpenseDto>
        {
            Items = entities.Select(MapExpense).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ExpenseDto> CreateExpenseAsync(
        CreateExpenseRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (request.Amount <= 0) throw new ArgumentException("Expense amount must be greater than zero.");
        if (string.IsNullOrWhiteSpace(request.Description)) throw new ArgumentException("Expense description is required.");

        var category = await _db.ExpenseCategories.FirstOrDefaultAsync(c => c.Id == request.ExpenseCategoryId, cancellationToken)
            ?? throw new ArgumentException("Selected expense category does not exist.");

        if (!Enum.TryParse<PaymentMethod>(request.PaymentMethod, true, out var method))
        {
            method = PaymentMethod.Cash;
        }

        Attachment? attachment = null;
        if (request.AttachmentId.HasValue && request.AttachmentId.Value > 0)
        {
            attachment = await _db.Attachments.FirstOrDefaultAsync(a => a.Id == request.AttachmentId.Value, cancellationToken);
        }

        var expenseNo = await _docNumbers.NextNumberAsync("Expense", "EXP-", cancellationToken);

        var expense = new Expense
        {
            ExpenseNumber = expenseNo,
            ExpenseCategoryId = category.Id,
            ExpenseDateUtc = request.ExpenseDateUtc ?? DateTime.UtcNow,
            Amount = decimal.Round(request.Amount, 2),
            PaymentMethod = method,
            ReferenceNumber = string.IsNullOrWhiteSpace(request.ReferenceNumber) ? null : request.ReferenceNumber.Trim(),
            Payee = string.IsNullOrWhiteSpace(request.Payee) ? null : request.Payee.Trim(),
            Description = request.Description.Trim(),
            AttachmentId = attachment?.Id,
            Status = DisbursementStatus.Posted,
            CreatedBy = actorUserId
        };

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(cancellationToken);

        if (attachment is not null && attachment.EntityId == 0)
        {
            attachment.EntityId = expense.Id;
        }

        _audit.AddLog(actorUserId, actorUsername, "Disbursement.CreateExpense", nameof(Expense), expense.Id, null,
            new { expense.ExpenseNumber, Category = category.Name, expense.Amount, expense.Payee });

        await _db.SaveChangesAsync(cancellationToken);

        expense.ExpenseCategory = category;
        expense.Attachment = attachment;
        return MapExpense(expense);
    }

    public async Task<ExpenseDto> ReverseExpenseAsync(
        int id,
        ReverseDisbursementRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Reversal reason is required.");
        }

        var expense = await _db.Expenses
            .Include(e => e.ExpenseCategory)
            .Include(e => e.Attachment)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Expense not found.");

        if (expense.Status == DisbursementStatus.Reversed)
        {
            throw new DomainException("This expense has already been reversed.");
        }

        expense.Status = DisbursementStatus.Reversed;
        expense.ReversedByUserId = actorUserId;
        expense.ReversedAtUtc = DateTime.UtcNow;
        expense.ReversalReason = request.Reason.Trim();

        _audit.AddLog(actorUserId, actorUsername, "Disbursement.ReverseExpense", nameof(Expense), expense.Id,
            new { Status = "Posted" },
            new { Status = "Reversed", expense.ReversalReason });

        await _db.SaveChangesAsync(cancellationToken);
        return MapExpense(expense);
    }

    public async Task<AttachmentDto> UploadAttachmentAsync(
        string entityType,
        int entityId,
        string fileName,
        string contentType,
        Stream content,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name is required.");

        var stored = await _files.SaveAsync(fileName, content, cancellationToken);

        var attachment = new Attachment
        {
            EntityType = string.IsNullOrWhiteSpace(entityType) ? "Expense" : entityType.Trim(),
            EntityId = entityId,
            FileName = Path.GetFileName(fileName),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            FileSizeBytes = stored.FileSizeBytes,
            StoragePath = stored.StoragePath,
            Sha256Hash = stored.Sha256Hash,
            CreatedBy = actorUserId
        };

        _db.Attachments.Add(attachment);
        await _db.SaveChangesAsync(cancellationToken);

        return new AttachmentDto
        {
            Id = attachment.Id,
            EntityType = attachment.EntityType,
            EntityId = attachment.EntityId,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            FileSizeBytes = attachment.FileSizeBytes,
            Sha256Hash = attachment.Sha256Hash
        };
    }

    public async Task<(byte[] Bytes, string FileName, string ContentType)> DownloadAttachmentAsync(int id, CancellationToken cancellationToken)
    {
        var attachment = await _db.Attachments.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Attachment not found.");

        var bytes = await _files.ReadAsync(attachment.StoragePath, cancellationToken);
        return (bytes, attachment.FileName, attachment.ContentType);
    }

    private static SupplierInvoiceDto MapInvoice(SupplierInvoice i) => new()
    {
        Id = i.Id,
        InvoiceNumber = i.InvoiceNumber,
        SupplierId = i.SupplierId,
        SupplierName = i.Supplier?.Name ?? string.Empty,
        PurchaseOrderId = i.PurchaseOrderId,
        OrderNumber = i.PurchaseOrder?.OrderNumber,
        GoodsReceiptId = i.GoodsReceiptId,
        ReceiptNumber = i.GoodsReceipt?.ReceiptNumber,
        InvoiceDateUtc = i.InvoiceDateUtc,
        DueDateUtc = i.DueDateUtc,
        InvoicedAmount = i.InvoicedAmount,
        AcceptedPayableAmount = i.AcceptedPayableAmount,
        PaidAmount = i.PaidAmount,
        BalanceAmount = i.BalanceAmount,
        HasMatchDiscrepancy = i.HasMatchDiscrepancy,
        DiscrepancyNotes = i.DiscrepancyNotes,
        Status = i.Status.ToString()
    };

    private static DisbursementDto MapDisbursement(domain.Entities.Disbursement.Disbursement d) => new()
    {
        Id = d.Id,
        DisbursementNumber = d.DisbursementNumber,
        SupplierInvoiceId = d.SupplierInvoiceId,
        InvoiceNumber = d.SupplierInvoice?.InvoiceNumber ?? string.Empty,
        SupplierName = d.SupplierInvoice?.Supplier?.Name ?? string.Empty,
        PaymentDateUtc = d.PaymentDateUtc,
        Amount = d.Amount,
        PaymentMethod = d.PaymentMethod.ToString(),
        ReferenceNumber = d.ReferenceNumber,
        Notes = d.Notes,
        Status = d.Status.ToString(),
        ReversedAtUtc = d.ReversedAtUtc,
        ReversalReason = d.ReversalReason
    };

    private static ExpenseDto MapExpense(Expense e) => new()
    {
        Id = e.Id,
        ExpenseNumber = e.ExpenseNumber,
        ExpenseCategoryId = e.ExpenseCategoryId,
        ExpenseCategoryName = e.ExpenseCategory?.Name ?? string.Empty,
        ExpenseDateUtc = e.ExpenseDateUtc,
        Amount = e.Amount,
        PaymentMethod = e.PaymentMethod.ToString(),
        ReferenceNumber = e.ReferenceNumber,
        Payee = e.Payee,
        Description = e.Description,
        AttachmentId = e.AttachmentId,
        AttachmentFileName = e.Attachment?.FileName,
        Status = e.Status.ToString(),
        ReversedAtUtc = e.ReversedAtUtc,
        ReversalReason = e.ReversalReason
    };
}
