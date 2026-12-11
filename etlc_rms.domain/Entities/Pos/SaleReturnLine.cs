using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Inventory;

namespace etlc_rms.domain.Entities.Pos;

public class SaleReturnLine : BaseEntity
{
    public int SaleReturnId { get; set; }
    public int SaleLineId { get; set; }
    public int ProductId { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal UnitCost { get; set; }
    public decimal RefundAmount { get; set; }

    public SaleReturn SaleReturn { get; set; } = null!;
    public SaleLine SaleLine { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
