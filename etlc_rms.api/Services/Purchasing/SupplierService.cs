using etlc_rms.api.Services.Audit;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Purchasing;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Purchasing;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Purchasing;

public interface ISupplierService
{
    Task<PagedResult<SupplierDto>> GetSuppliersAsync(PagedRequest request, bool activeOnly, bool includeArchived, CancellationToken cancellationToken);
    Task<SupplierDto> GetSupplierByIdAsync(int id, CancellationToken cancellationToken);
    Task<SupplierDto> CreateSupplierAsync(SaveSupplierRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<SupplierDto> UpdateSupplierAsync(int id, SaveSupplierRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ArchiveSupplierAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task RestoreSupplierAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
}

public sealed class SupplierService : ISupplierService
{
    private readonly RmsDbContext _db;
    private readonly IAuditService _audit;

    public SupplierService(RmsDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<PagedResult<SupplierDto>> GetSuppliersAsync(PagedRequest request, bool activeOnly, bool includeArchived, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = (includeArchived ? _db.Suppliers.IgnoreQueryFilters() : _db.Suppliers).AsNoTracking().AsQueryable();
        if (activeOnly)
        {
            query = query.Where(s => s.IsActive && !s.IsDeleted);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            if (int.TryParse(term, out var idTerm))
            {
                query = query.Where(s =>
                    s.Id == idTerm ||
                    s.SupplierCode.Contains(term) ||
                    s.Name.Contains(term) ||
                    (s.ContactPerson != null && s.ContactPerson.Contains(term)));
            }
            else
            {
                query = query.Where(s =>
                    s.SupplierCode.Contains(term) ||
                    s.Name.Contains(term) ||
                    (s.ContactPerson != null && s.ContactPerson.Contains(term)));
            }
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(s => s.IsDeleted)
            .ThenBy(s => s.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => MapSupplier(s))
            .ToListAsync(cancellationToken);

        return new PagedResult<SupplierDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<SupplierDto> GetSupplierByIdAsync(int id, CancellationToken cancellationToken)
    {
        var supplier = await _db.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier not found.");
        return MapSupplier(supplier);
    }

    public async Task<SupplierDto> CreateSupplierAsync(SaveSupplierRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateRequest(request);
        var code = string.IsNullOrWhiteSpace(request.SupplierCode)
            ? "SUP-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant()
            : request.SupplierCode.Trim().ToUpperInvariant();

        if (await _db.Suppliers.IgnoreQueryFilters().AnyAsync(s => s.SupplierCode == code, cancellationToken))
        {
            throw new DomainException($"Supplier code '{code}' already exists.", "CONFLICT");
        }

        var supplier = new Supplier
        {
            SupplierCode = code,
            Name = request.Name.Trim(),
            ContactPerson = TrimOrNull(request.ContactPerson),
            Phone = TrimOrNull(request.Phone),
            Email = TrimOrNull(request.Email),
            Address = TrimOrNull(request.Address),
            TaxId = TrimOrNull(request.TaxId),
            PaymentTermsDays = request.PaymentTermsDays < 0 ? 0 : request.PaymentTermsDays,
            IsActive = request.IsActive,
            Notes = TrimOrNull(request.Notes)
        };

        _db.Suppliers.Add(supplier);
        _audit.AddLog(actorUserId, actorUsername, "Purchasing.CreateSupplier", nameof(Supplier), supplier.Id, null, new { supplier.SupplierCode, supplier.Name });
        await _db.SaveChangesAsync(cancellationToken);

        return MapSupplier(supplier);
    }

    public async Task<SupplierDto> UpdateSupplierAsync(int id, SaveSupplierRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateRequest(request);
        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier not found.");

        var code = string.IsNullOrWhiteSpace(request.SupplierCode)
            ? supplier.SupplierCode
            : request.SupplierCode.Trim().ToUpperInvariant();
        if (await _db.Suppliers.IgnoreQueryFilters().AnyAsync(s => s.SupplierCode == code && s.Id != id, cancellationToken))
        {
            throw new DomainException($"Supplier code '{code}' already exists.", "CONFLICT");
        }

        supplier.SupplierCode = code;
        supplier.Name = request.Name.Trim();
        supplier.ContactPerson = TrimOrNull(request.ContactPerson);
        supplier.Phone = TrimOrNull(request.Phone);
        supplier.Email = TrimOrNull(request.Email);
        supplier.Address = TrimOrNull(request.Address);
        supplier.TaxId = TrimOrNull(request.TaxId);
        supplier.PaymentTermsDays = request.PaymentTermsDays < 0 ? 0 : request.PaymentTermsDays;
        supplier.IsActive = request.IsActive;
        supplier.Notes = TrimOrNull(request.Notes);

        _audit.AddLog(actorUserId, actorUsername, "Purchasing.UpdateSupplier", nameof(Supplier), supplier.Id, null, new { supplier.SupplierCode, supplier.Name, supplier.IsActive });
        await _db.SaveChangesAsync(cancellationToken);

        return MapSupplier(supplier);
    }

    public async Task ArchiveSupplierAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier not found.");

        supplier.IsActive = false;
        _db.Suppliers.Remove(supplier);
        _audit.AddLog(actorUserId, actorUsername, "Purchasing.ArchiveSupplier", nameof(Supplier), supplier.Id, new { supplier.SupplierCode, supplier.Name }, new { IsDeleted = true });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreSupplierAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var supplier = await _db.Suppliers.IgnoreQueryFilters().FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier not found.");

        supplier.IsDeleted = false;
        supplier.IsActive = true;
        _audit.AddLog(actorUserId, actorUsername, "Purchasing.RestoreSupplier", nameof(Supplier), supplier.Id, new { IsDeleted = true }, new { IsDeleted = false });
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateRequest(SaveSupplierRequest request)
    {
        if (request is null)
        {
            throw new ArgumentException("Request body is required.");
        }
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Supplier name is required.");
        }
    }

    private static string? TrimOrNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static SupplierDto MapSupplier(Supplier s) => new()
    {
        Id = s.Id,
        SupplierCode = s.SupplierCode,
        Name = s.Name,
        ContactPerson = s.ContactPerson,
        Phone = s.Phone,
        Email = s.Email,
        Address = s.Address,
        TaxId = s.TaxId,
        PaymentTermsDays = s.PaymentTermsDays,
        IsActive = s.IsActive,
        IsDeleted = s.IsDeleted,
        Notes = s.Notes
    };
}
