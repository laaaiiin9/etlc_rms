using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Inventory;
using etlc_rms.domain.Entities.Purchasing;
using etlc_rms.domain.Entities.Settings;
using etlc_rms.domain.Enums;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Documents;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Purchasing;

public interface IPurchasingService
{
    Task<PagedResult<PurchaseOrderDto>> GetOrdersAsync(PagedRequest request, string? status, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> GetOrderByIdAsync(int id, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> CreateOrderAsync(SavePurchaseOrderRequest request, int actorUserId, string actorUsername, bool autoApprove, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> UpdateOrderAsync(int id, SavePurchaseOrderRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> SubmitOrderAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> ApproveOrderAsync(int id, int actorUserId, string actorUsername, bool isManager, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> RejectOrderAsync(int id, RejectPurchaseOrderRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> MarkSentAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> CancelOrderAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<PurchaseOrderDto> CloseOrderAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<(byte[] PdfBytes, string FileName)> GenerateOrderPdfAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<GoodsReceiptDto>> GetReceiptsAsync(PagedRequest request, int? purchaseOrderId, CancellationToken cancellationToken);
    Task<GoodsReceiptDto> CreateReceiptAsync(CreateGoodsReceiptRequest request, int actorUserId, string actorUsername, bool canApproveOverReceive, CancellationToken cancellationToken);
}

public sealed class PurchasingService : IPurchasingService
{
    private readonly RmsDbContext _db;
    private readonly IDocumentNumberService _docNumbers;
    private readonly IPdfDocumentService _pdf;
    private readonly IAuditService _audit;

    public PurchasingService(
        RmsDbContext db,
        IDocumentNumberService docNumbers,
        IPdfDocumentService pdf,
        IAuditService audit)
    {
        _db = db;
        _docNumbers = docNumbers;
        _pdf = pdf;
        _audit = audit;
    }

    public async Task<PagedResult<PurchaseOrderDto>> GetOrdersAsync(PagedRequest request, string? status, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.PurchaseOrders
            .AsNoTracking()
            .Include(po => po.Supplier)
            .Include(po => po.Lines)
            .ThenInclude(l => l.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PurchaseOrderStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(po => po.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(po => po.OrderNumber.Contains(term) || po.Supplier.Name.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var orders = await query
            .OrderByDescending(po => po.OrderDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseOrderDto>
        {
            Items = orders.Select(MapOrder).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PurchaseOrderDto> GetOrderByIdAsync(int id, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");
        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> CreateOrderAsync(SavePurchaseOrderRequest request, int actorUserId, string actorUsername, bool autoApprove, CancellationToken cancellationToken)
    {
        ValidateOrderRequest(request);

        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == request.SupplierId && s.IsActive, cancellationToken)
            ?? throw new ArgumentException("Selected supplier is not active or does not exist.");

        var productIds = request.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id) && p.IsActive)
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new ArgumentException("One or more selected products are inactive or do not exist.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var orderNumber = await _docNumbers.NextNumberAsync("PurchaseOrder", "PO-", cancellationToken);

        var po = new PurchaseOrder
        {
            OrderNumber = orderNumber,
            SupplierId = supplier.Id,
            Supplier = supplier,
            OrderDateUtc = now,
            ExpectedDeliveryDateUtc = request.ExpectedDeliveryDateUtc,
            Status = autoApprove ? PurchaseOrderStatus.Approved : PurchaseOrderStatus.Draft,
            SubmittedByUserId = autoApprove ? actorUserId : null,
            SubmittedAtUtc = autoApprove ? now : null,
            ApprovedByUserId = autoApprove ? actorUserId : null,
            ApprovedAtUtc = autoApprove ? now : null,
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            CreatedBy = actorUserId
        };

        decimal subtotal = 0m;
        foreach (var reqLine in request.Lines)
        {
            var qty = decimal.Round(reqLine.OrderedQuantity, 3);
            var cost = decimal.Round(reqLine.UnitCost, 2);
            var lineTotal = decimal.Round(qty * cost, 2);
            subtotal += lineTotal;

            po.Lines.Add(new PurchaseOrderLine
            {
                ProductId = reqLine.ProductId,
                Product = products[reqLine.ProductId],
                OrderedQuantity = qty,
                ReceivedQuantity = 0m,
                UnitCost = cost,
                LineTotal = lineTotal
            });
        }

        po.Subtotal = subtotal;
        po.TaxAmount = 0m;
        po.TotalAmount = subtotal;

        _db.PurchaseOrders.Add(po);
        _audit.AddLog(actorUserId, actorUsername, "Purchasing.CreatePO", nameof(PurchaseOrder), po.Id, null, new { po.OrderNumber, Supplier = supplier.Name, po.TotalAmount, Status = po.Status.ToString() });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> UpdateOrderAsync(int id, SavePurchaseOrderRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateOrderRequest(request);

        var po = await LoadOrderQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status is not (PurchaseOrderStatus.Draft or PurchaseOrderStatus.Rejected))
        {
            throw new DomainException("Only Draft or Rejected purchase orders can be edited.");
        }

        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == request.SupplierId && s.IsActive, cancellationToken)
            ?? throw new ArgumentException("Selected supplier is not active or does not exist.");

        var productIds = request.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id) && p.IsActive)
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new ArgumentException("One or more selected products are inactive or do not exist.");
        }

        foreach (var existingLine in po.Lines.ToList())
        {
            _db.PurchaseOrderLines.Remove(existingLine);
        }

        po.SupplierId = supplier.Id;
        po.Supplier = supplier;
        po.ExpectedDeliveryDateUtc = request.ExpectedDeliveryDateUtc;
        po.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        po.Status = PurchaseOrderStatus.Draft;
        po.RejectionReason = null;

        decimal subtotal = 0m;
        foreach (var reqLine in request.Lines)
        {
            var qty = decimal.Round(reqLine.OrderedQuantity, 3);
            var cost = decimal.Round(reqLine.UnitCost, 2);
            var lineTotal = decimal.Round(qty * cost, 2);
            subtotal += lineTotal;

            _db.PurchaseOrderLines.Add(new PurchaseOrderLine
            {
                ProductId = reqLine.ProductId,
                Product = products[reqLine.ProductId],
                OrderedQuantity = qty,
                ReceivedQuantity = 0m,
                UnitCost = cost,
                LineTotal = lineTotal
            });
        }

        po.Subtotal = subtotal;
        po.TotalAmount = subtotal;

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.UpdatePO", nameof(PurchaseOrder), po.Id, null, new { po.OrderNumber, po.TotalAmount });
        await _db.SaveChangesAsync(cancellationToken);

        return await GetOrderByIdAsync(po.Id, cancellationToken);
    }

    public async Task<PurchaseOrderDto> SubmitOrderAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status is not (PurchaseOrderStatus.Draft or PurchaseOrderStatus.Rejected))
        {
            throw new DomainException($"Cannot submit a purchase order in '{po.Status}' status.");
        }

        po.Status = PurchaseOrderStatus.Submitted;
        po.SubmittedByUserId = actorUserId;
        po.SubmittedAtUtc = DateTime.UtcNow;
        po.RejectionReason = null;

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.SubmitPO", nameof(PurchaseOrder), po.Id, new { Status = "Draft" }, new { Status = "Submitted" });
        await _db.SaveChangesAsync(cancellationToken);
        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> ApproveOrderAsync(int id, int actorUserId, string actorUsername, bool isManager, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status != PurchaseOrderStatus.Submitted)
        {
            throw new DomainException($"Only Submitted purchase orders can be approved (current status: {po.Status}).");
        }

        if (po.CreatedBy == actorUserId && !isManager)
        {
            throw new DomainException("You cannot approve your own purchase order.");
        }

        po.Status = PurchaseOrderStatus.Approved;
        po.ApprovedByUserId = actorUserId;
        po.ApprovedAtUtc = DateTime.UtcNow;
        po.RejectionReason = null;

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.ApprovePO", nameof(PurchaseOrder), po.Id, new { Status = "Submitted" }, new { Status = "Approved" });
        await _db.SaveChangesAsync(cancellationToken);
        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> RejectOrderAsync(int id, RejectPurchaseOrderRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Rejection reason is required.");
        }

        var po = await LoadOrderQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status != PurchaseOrderStatus.Submitted)
        {
            throw new DomainException("Only Submitted purchase orders can be rejected.");
        }

        po.Status = PurchaseOrderStatus.Rejected;
        po.ApprovedByUserId = actorUserId;
        po.ApprovedAtUtc = DateTime.UtcNow;
        po.RejectionReason = request.Reason.Trim();

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.RejectPO", nameof(PurchaseOrder), po.Id, new { Status = "Submitted" }, new { Status = "Rejected", po.RejectionReason });
        await _db.SaveChangesAsync(cancellationToken);
        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> MarkSentAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status != PurchaseOrderStatus.Approved)
        {
            throw new DomainException("Only Approved purchase orders can be marked as Sent.");
        }

        po.Status = PurchaseOrderStatus.Sent;
        po.SentAtUtc = DateTime.UtcNow;

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.MarkSentPO", nameof(PurchaseOrder), po.Id, new { Status = "Approved" }, new { Status = "Sent" });
        await _db.SaveChangesAsync(cancellationToken);
        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> CancelOrderAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery()
            .Include(x => x.GoodsReceipts)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.GoodsReceipts.Count > 0 || po.Status is PurchaseOrderStatus.PartiallyReceived or PurchaseOrderStatus.Received or PurchaseOrderStatus.Closed)
        {
            throw new DomainException("Cannot cancel a purchase order after goods have been received.");
        }

        var oldStatus = po.Status.ToString();
        po.Status = PurchaseOrderStatus.Cancelled;

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.CancelPO", nameof(PurchaseOrder), po.Id, new { Status = oldStatus }, new { Status = "Cancelled" });
        await _db.SaveChangesAsync(cancellationToken);
        return MapOrder(po);
    }

    public async Task<PurchaseOrderDto> CloseOrderAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status is not (PurchaseOrderStatus.Received or PurchaseOrderStatus.PartiallyReceived))
        {
            throw new DomainException("Only Received or Partially Received purchase orders can be closed.");
        }

        var oldStatus = po.Status.ToString();
        po.Status = PurchaseOrderStatus.Closed;

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.ClosePO", nameof(PurchaseOrder), po.Id, new { Status = oldStatus }, new { Status = "Closed" });
        await _db.SaveChangesAsync(cancellationToken);
        return MapOrder(po);
    }

    public async Task<(byte[] PdfBytes, string FileName)> GenerateOrderPdfAsync(int id, CancellationToken cancellationToken)
    {
        var po = await LoadOrderQuery().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status is PurchaseOrderStatus.Draft or PurchaseOrderStatus.Submitted or PurchaseOrderStatus.Rejected or PurchaseOrderStatus.Cancelled)
        {
            throw new DomainException("PDF generation is only enabled after the purchase order is approved.");
        }

        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken) ?? new StoreSetting();

        var lines = new List<string>
        {
            $"Purchase Order #: {po.OrderNumber}",
            $"Order Date:       {po.OrderDateUtc:yyyy-MM-dd HH:mm} UTC",
            $"Status:           {po.Status}",
            $"Supplier:         {po.Supplier.Name} ({po.Supplier.SupplierCode})",
            $"Contact:          {po.Supplier.ContactPerson ?? "-"} | {po.Supplier.Phone ?? "-"}",
            $"Expected Delivery:{(po.ExpectedDeliveryDateUtc.HasValue ? po.ExpectedDeliveryDateUtc.Value.ToString("yyyy-MM-dd") : "-")}",
            "",
            "------------------------------------------------------------------------------",
            string.Format("{0,-12} {1,-30} {2,10} {3,11} {4,11}", "Code", "Product", "Qty", "Unit Cost", "Line Total"),
            "------------------------------------------------------------------------------"
        };

        foreach (var line in po.Lines)
        {
            var prodName = line.Product.Name.Length > 30 ? line.Product.Name.Substring(0, 27) + "..." : line.Product.Name;
            lines.Add(string.Format(
                "{0,-12} {1,-30} {2,10:0.###} {3,11:N2} {4,11:N2}",
                line.Product.ProductCode,
                prodName,
                line.OrderedQuantity,
                line.UnitCost,
                line.LineTotal));
        }

        lines.Add("------------------------------------------------------------------------------");
        lines.Add(string.Format("{0,65} {1,12:N2}", "Subtotal:", po.Subtotal));
        lines.Add(string.Format("{0,65} {1,12:N2}", "Total Amount:", po.TotalAmount));
        if (!string.IsNullOrWhiteSpace(po.Notes))
        {
            lines.Add("");
            lines.Add("Notes: " + po.Notes);
        }

        var pdfBytes = _pdf.GenerateTextReportPdf(
            "PURCHASE ORDER - " + po.OrderNumber,
            $"{settings.StoreName} | {settings.Address ?? "Local Store"}",
            lines);

        return (pdfBytes, $"{po.OrderNumber}.pdf");
    }

    public async Task<PagedResult<GoodsReceiptDto>> GetReceiptsAsync(PagedRequest request, int? purchaseOrderId, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.GoodsReceipts
            .AsNoTracking()
            .Include(gr => gr.PurchaseOrder)
            .ThenInclude(po => po.Supplier)
            .Include(gr => gr.Lines)
            .ThenInclude(l => l.Product)
            .AsQueryable();

        if (purchaseOrderId.HasValue && purchaseOrderId.Value != 0)
        {
            query = query.Where(gr => gr.PurchaseOrderId == purchaseOrderId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(gr => gr.ReceivedDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<GoodsReceiptDto>
        {
            Items = items.Select(MapReceipt).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<GoodsReceiptDto> CreateReceiptAsync(
        CreateGoodsReceiptRequest request,
        int actorUserId,
        string actorUsername,
        bool canApproveOverReceive,
        CancellationToken cancellationToken)
    {
        if (request is null || request.Lines is null || request.Lines.Count == 0)
        {
            throw new ArgumentException("At least one receiving line is required.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var po = await _db.PurchaseOrders
            .Include(x => x.Supplier)
            .Include(x => x.Lines)
            .ThenInclude(l => l.Product)
            .ThenInclude(p => p.StockBalance)
            .FirstOrDefaultAsync(x => x.Id == request.PurchaseOrderId, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase order not found.");

        if (po.Status is not (PurchaseOrderStatus.Approved or PurchaseOrderStatus.Sent or PurchaseOrderStatus.PartiallyReceived))
        {
            throw new DomainException($"Cannot receive goods against a purchase order in '{po.Status}' status.");
        }

        var receiptNumber = await _docNumbers.NextNumberAsync("GoodsReceipt", "GR-", cancellationToken);
        var receipt = new GoodsReceipt
        {
            ReceiptNumber = receiptNumber,
            PurchaseOrderId = po.Id,
            PurchaseOrder = po,
            ReceivedDateUtc = DateTime.UtcNow,
            ReceivedByUserId = actorUserId,
            DeliveryNoteNumber = string.IsNullOrWhiteSpace(request.DeliveryNoteNumber) ? null : request.DeliveryNoteNumber.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim()
        };

        var anyOverReceive = false;

        foreach (var reqLine in request.Lines)
        {
            if (reqLine.AcceptedQuantity < 0 || reqLine.DamagedQuantity < 0 || reqLine.MissingQuantity < 0)
            {
                throw new ArgumentException("Quantities cannot be negative.");
            }

            if (reqLine.AcceptedQuantity == 0 && reqLine.DamagedQuantity == 0 && reqLine.MissingQuantity == 0)
            {
                continue;
            }

            var poLine = po.Lines.FirstOrDefault(l => l.Id == reqLine.PurchaseOrderLineId)
                ?? throw new ArgumentException("Purchase order line not found.");

            var accepted = decimal.Round(reqLine.AcceptedQuantity, 3);
            var damaged = decimal.Round(reqLine.DamagedQuantity, 3);
            var missing = decimal.Round(reqLine.MissingQuantity, 3);

            var newTotalReceived = decimal.Round(poLine.ReceivedQuantity + accepted, 3);
            if (newTotalReceived > poLine.OrderedQuantity)
            {
                if (!request.ApproveOverReceive || !canApproveOverReceive)
                {
                    throw new DomainException(
                        $"Over-receiving blocked for '{poLine.Product.Name}'. Ordered: {poLine.OrderedQuantity:0.###}, Already received: {poLine.ReceivedQuantity:0.###}, Accepted now: {accepted:0.###}. Manager approval is required.");
                }
                anyOverReceive = true;
            }

            poLine.ReceivedQuantity = newTotalReceived;
            var pending = Math.Max(0m, decimal.Round(poLine.OrderedQuantity - newTotalReceived, 3));

            receipt.Lines.Add(new GoodsReceiptLine
            {
                PurchaseOrderLineId = poLine.Id,
                ProductId = poLine.ProductId,
                Product = poLine.Product,
                OrderedQuantity = poLine.OrderedQuantity,
                AcceptedQuantity = accepted,
                DamagedQuantity = damaged,
                MissingQuantity = missing,
                PendingQuantity = pending,
                UnitCost = poLine.UnitCost,
                Notes = string.IsNullOrWhiteSpace(reqLine.Notes) ? null : reqLine.Notes.Trim()
            });

            // ONLY accepted quantity enters stock and updates weighted average cost!
            if (accepted > 0)
            {
                var balance = poLine.Product.StockBalance;
                if (balance is null)
                {
                    balance = new StockBalance
                    {
                        ProductId = poLine.ProductId,
                        QuantityOnHand = 0m,
                        AverageUnitCost = poLine.UnitCost
                    };
                    _db.StockBalances.Add(balance);
                    poLine.Product.StockBalance = balance;
                }

                var currentQty = balance.QuantityOnHand;
                var currentCost = balance.AverageUnitCost;
                var totalQty = decimal.Round(currentQty + accepted, 3);

                var weightedAvgCost = totalQty > 0
                    ? decimal.Round(((currentQty * currentCost) + (accepted * poLine.UnitCost)) / totalQty, 2)
                    : poLine.UnitCost;

                balance.QuantityOnHand = totalQty;
                balance.AverageUnitCost = weightedAvgCost;
                poLine.Product.AverageCost = weightedAvgCost;

                _db.StockMovements.Add(new StockMovement
                {
                    ProductId = poLine.ProductId,
                    MovementType = StockMovementType.GoodsReceipt,
                    QuantityDelta = accepted,
                    QuantityAfter = totalQty,
                    UnitCost = poLine.UnitCost,
                    ReferenceType = "GoodsReceipt",
                    ReferenceId = receipt.Id,
                    ReferenceNumber = receiptNumber,
                    Notes = $"Received from {po.OrderNumber}"
                });
            }
        }

        if (receipt.Lines.Count == 0)
        {
            throw new DomainException("Enter at least one non-zero received, damaged, or missing quantity.");
        }

        if (anyOverReceive)
        {
            receipt.OverReceiveApproved = true;
            receipt.OverReceiveApprovedByUserId = actorUserId;
        }

        var allReceived = po.Lines.All(l => l.ReceivedQuantity >= l.OrderedQuantity);
        po.Status = allReceived ? PurchaseOrderStatus.Received : PurchaseOrderStatus.PartiallyReceived;

        _db.GoodsReceipts.Add(receipt);
        _audit.AddLog(actorUserId, actorUsername, "Purchasing.ReceiveGoods", nameof(GoodsReceipt), receipt.Id, null,
            new { receipt.ReceiptNumber, po.OrderNumber, po.Status, receipt.OverReceiveApproved });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return MapReceipt(receipt);
    }

    private IQueryable<PurchaseOrder> LoadOrderQuery()
    {
        return _db.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Lines)
            .ThenInclude(l => l.Product);
    }

    private static void ValidateOrderRequest(SavePurchaseOrderRequest request)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (request.SupplierId == 0) throw new ArgumentException("Supplier is required.");
        if (request.Lines is null || request.Lines.Count == 0) throw new ArgumentException("At least one order line is required.");
        if (request.ExpectedDeliveryDateUtc.HasValue && request.ExpectedDeliveryDateUtc.Value.Date < DateTime.UtcNow.Date)
        {
            throw new ArgumentException("Expected delivery date cannot be in the past.");
        }
        if (request.Lines.Any(l => l.OrderedQuantity <= 0 || l.UnitCost < 0))
        {
            throw new ArgumentException("Each line must have a positive quantity and non-negative unit cost.");
        }
    }

    private static PurchaseOrderDto MapOrder(PurchaseOrder po) => new()
    {
        Id = po.Id,
        OrderNumber = po.OrderNumber,
        SupplierId = po.SupplierId,
        SupplierName = po.Supplier?.Name ?? string.Empty,
        OrderDateUtc = po.OrderDateUtc,
        ExpectedDeliveryDateUtc = po.ExpectedDeliveryDateUtc,
        Status = po.Status.ToString(),
        Subtotal = po.Subtotal,
        TaxAmount = po.TaxAmount,
        TotalAmount = po.TotalAmount,
        Notes = po.Notes,
        ApprovedAtUtc = po.ApprovedAtUtc,
        RejectionReason = po.RejectionReason,
        SentAtUtc = po.SentAtUtc,
        Lines = po.Lines.Select(l => new PurchaseOrderLineDto
        {
            Id = l.Id,
            ProductId = l.ProductId,
            ProductCode = l.Product?.ProductCode ?? string.Empty,
            ProductName = l.Product?.Name ?? string.Empty,
            OrderedQuantity = l.OrderedQuantity,
            ReceivedQuantity = l.ReceivedQuantity,
            UnitCost = l.UnitCost,
            LineTotal = l.LineTotal
        }).ToList()
    };

    private static GoodsReceiptDto MapReceipt(GoodsReceipt gr) => new()
    {
        Id = gr.Id,
        ReceiptNumber = gr.ReceiptNumber,
        PurchaseOrderId = gr.PurchaseOrderId,
        OrderNumber = gr.PurchaseOrder?.OrderNumber ?? string.Empty,
        SupplierName = gr.PurchaseOrder?.Supplier?.Name ?? string.Empty,
        ReceivedDateUtc = gr.ReceivedDateUtc,
        DeliveryNoteNumber = gr.DeliveryNoteNumber,
        Notes = gr.Notes,
        OverReceiveApproved = gr.OverReceiveApproved,
        Lines = gr.Lines.Select(l => new GoodsReceiptLineDto
        {
            Id = l.Id,
            PurchaseOrderLineId = l.PurchaseOrderLineId,
            ProductId = l.ProductId,
            ProductCode = l.Product?.ProductCode ?? string.Empty,
            ProductName = l.Product?.Name ?? string.Empty,
            OrderedQuantity = l.OrderedQuantity,
            AcceptedQuantity = l.AcceptedQuantity,
            DamagedQuantity = l.DamagedQuantity,
            MissingQuantity = l.MissingQuantity,
            PendingQuantity = l.PendingQuantity,
            UnitCost = l.UnitCost,
            Notes = l.Notes
        }).ToList()
    };
}
