using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Purchasing
{
    public class PurchaseOrderLineRequest
    {
        public int ProductId { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    public class SavePurchaseOrderRequest
    {
        public int SupplierId { get; set; }
        public DateTime? ExpectedDeliveryDateUtc { get; set; }
        public string Notes { get; set; }
        public List<PurchaseOrderLineRequest> Lines { get; set; }

        public SavePurchaseOrderRequest()
        {
            Lines = new List<PurchaseOrderLineRequest>();
        }
    }

    public class RejectPurchaseOrderRequest
    {
        public string Reason { get; set; }
    }

    public class PurchaseOrderLineDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public decimal PendingQuantity { get { return Math.Max(0m, OrderedQuantity - ReceivedQuantity); } }
        public decimal UnitCost { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class PurchaseOrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public DateTime OrderDateUtc { get; set; }
        public DateTime? ExpectedDeliveryDateUtc { get; set; }
        public string Status { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Notes { get; set; }
        public DateTime? ApprovedAtUtc { get; set; }
        public string RejectionReason { get; set; }
        public DateTime? SentAtUtc { get; set; }
        public List<PurchaseOrderLineDto> Lines { get; set; }

        public PurchaseOrderDto()
        {
            Lines = new List<PurchaseOrderLineDto>();
        }
    }

    public class GoodsReceiptLineRequest
    {
        public int PurchaseOrderLineId { get; set; }
        public decimal AcceptedQuantity { get; set; }
        public decimal DamagedQuantity { get; set; }
        public decimal MissingQuantity { get; set; }
        public string Notes { get; set; }
    }

    public class CreateGoodsReceiptRequest
    {
        public int PurchaseOrderId { get; set; }
        public string DeliveryNoteNumber { get; set; }
        public string Notes { get; set; }
        public bool ApproveOverReceive { get; set; }
        public List<GoodsReceiptLineRequest> Lines { get; set; }

        public CreateGoodsReceiptRequest()
        {
            Lines = new List<GoodsReceiptLineRequest>();
        }
    }

    public class GoodsReceiptLineDto
    {
        public int Id { get; set; }
        public int PurchaseOrderLineId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal AcceptedQuantity { get; set; }
        public decimal DamagedQuantity { get; set; }
        public decimal MissingQuantity { get; set; }
        public decimal PendingQuantity { get; set; }
        public decimal UnitCost { get; set; }
        public string Notes { get; set; }
    }

    public class GoodsReceiptDto
    {
        public int Id { get; set; }
        public string ReceiptNumber { get; set; }
        public int PurchaseOrderId { get; set; }
        public string OrderNumber { get; set; }
        public string SupplierName { get; set; }
        public DateTime ReceivedDateUtc { get; set; }
        public string DeliveryNoteNumber { get; set; }
        public string Notes { get; set; }
        public bool OverReceiveApproved { get; set; }
        public List<GoodsReceiptLineDto> Lines { get; set; }

        public GoodsReceiptDto()
        {
            Lines = new List<GoodsReceiptLineDto>();
        }
    }
}
