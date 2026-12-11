using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Settings;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Common;

public interface IDocumentNumberService
{
    Task<string> NextNumberAsync(string documentType, string defaultPrefix, CancellationToken cancellationToken = default);
}

public sealed class DocumentNumberService : IDocumentNumberService
{
    private readonly RmsDbContext _db;

    public DocumentNumberService(RmsDbContext db)
    {
        _db = db;
    }

    public async Task<string> NextNumberAsync(string documentType, string defaultPrefix, CancellationToken cancellationToken = default)
    {
        var sequence = await _db.DocumentSequences
            .FirstOrDefaultAsync(s => s.DocumentType == documentType, cancellationToken);

        if (sequence is null)
        {
            sequence = new DocumentSequence
            {
                DocumentType = documentType,
                Prefix = defaultPrefix,
                NextNumber = 1,
                PaddingLength = 6
            };
            _db.DocumentSequences.Add(sequence);
        }

        var current = sequence.NextNumber;
        sequence.NextNumber = current + 1;

        var formatted = current.ToString().PadLeft(sequence.PaddingLength, '0');
        return $"{sequence.Prefix}{formatted}";
    }
}
