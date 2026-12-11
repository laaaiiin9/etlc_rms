using System;
using System.Collections.Generic;

namespace etlc_rms.contracts.Inventory
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class SaveCategoryRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal AverageCost { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal QuantityOnHand { get; set; }
        public string StockStatus { get; set; }
        public bool IsTaxable { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class SaveProductRequest
    {
        public string ProductCode { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal AverageCost { get; set; }
        public decimal ReorderLevel { get; set; }
        public bool IsTaxable { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class StockMovementDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string MovementType { get; set; }
        public decimal QuantityDelta { get; set; }
        public decimal QuantityAfter { get; set; }
        public decimal UnitCost { get; set; }
        public string ReferenceType { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class CreateStockAdjustmentLineRequest
    {
        public int ProductId { get; set; }
        public decimal CountedQuantity { get; set; }
        public string LineReason { get; set; }
    }

    public class CreateStockAdjustmentRequest
    {
        public string Reason { get; set; }
        public List<CreateStockAdjustmentLineRequest> Lines { get; set; }

        public CreateStockAdjustmentRequest()
        {
            Lines = new List<CreateStockAdjustmentLineRequest>();
        }
    }

    public class RejectAdjustmentRequest
    {
        public string Reason { get; set; }
    }

    public class StockAdjustmentLineDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal SystemQuantity { get; set; }
        public decimal CountedQuantity { get; set; }
        public decimal QuantityDelta { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCostImpact { get; set; }
        public string LineReason { get; set; }
    }

    public class StockAdjustmentDto
    {
        public int Id { get; set; }
        public string AdjustmentNumber { get; set; }
        public DateTime AdjustmentDateUtc { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public decimal TotalCostImpact { get; set; }
        public DateTime? ApprovedAtUtc { get; set; }
        public string RejectionReason { get; set; }
        public List<StockAdjustmentLineDto> Lines { get; set; }

        public StockAdjustmentDto()
        {
            Lines = new List<StockAdjustmentLineDto>();
        }
    }
}
