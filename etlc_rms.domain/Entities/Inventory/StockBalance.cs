using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Inventory;

public class StockBalance : BaseEntity
{
    public Guid ProductId { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal AverageUnitCost { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Product Product { get; set; } = null!;
}
