namespace etlc_rms.domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public Guid ProductId { get; }
    public decimal RequestedQuantity { get; }
    public decimal AvailableQuantity { get; }

    public InsufficientStockException(Guid productId, string productName, decimal requestedQuantity, decimal availableQuantity)
        : base($"Insufficient stock for '{productName}'. Requested: {requestedQuantity:0.###}, Available: {availableQuantity:0.###}.", "INSUFFICIENT_STOCK")
    {
        ProductId = productId;
        RequestedQuantity = requestedQuantity;
        AvailableQuantity = availableQuantity;
    }
}
