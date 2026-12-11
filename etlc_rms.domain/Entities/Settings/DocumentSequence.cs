using etlc_rms.domain.Common;

namespace etlc_rms.domain.Entities.Settings;

public class DocumentSequence : BaseEntity
{
    public string DocumentType { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public long NextNumber { get; set; } = 1;
    public int PaddingLength { get; set; } = 6;
}
