using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Inventory;

public class Product : BaseEntity
{
    public string ProductCode { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public string UnitOfMeasure { get; set; } = "PCS";
    public decimal SellingPrice { get; set; }
    public decimal AverageCost { get; set; }
    public decimal ReorderLevel { get; set; }
    public bool IsTaxable { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public Category Category { get; set; } = null!;
    public StockBalance? StockBalance { get; set; }
}
