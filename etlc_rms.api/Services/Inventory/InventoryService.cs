using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Common;
using etlc_rms.contracts.Common;
using etlc_rms.contracts.Inventory;
using etlc_rms.domain.Common;
using etlc_rms.domain.Entities.Inventory;
using etlc_rms.domain.Enums;
using etlc_rms.domain.Exceptions;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Inventory;

public interface IInventoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync(string? search, bool activeOnly, bool includeArchived, CancellationToken cancellationToken);
    Task<CategoryDto> CreateCategoryAsync(SaveCategoryRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<CategoryDto> UpdateCategoryAsync(int id, SaveCategoryRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ArchiveCategoryAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task RestoreCategoryAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<PagedResult<ProductDto>> GetProductsAsync(PagedRequest request, int? categoryId, string? stockFilter, bool activeOnly, bool includeArchived, CancellationToken cancellationToken);
    Task<ProductDto> GetProductByIdAsync(int id, CancellationToken cancellationToken);
    Task<ProductDto> CreateProductAsync(SaveProductRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<ProductDto> UpdateProductAsync(int id, SaveProductRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task ArchiveProductAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task RestoreProductAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);

    Task<PagedResult<StockMovementDto>> GetMovementsAsync(PagedRequest request, int? productId, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken);

    Task<PagedResult<StockAdjustmentDto>> GetAdjustmentsAsync(PagedRequest request, string? status, CancellationToken cancellationToken);
    Task<StockAdjustmentDto> CreateAdjustmentAsync(CreateStockAdjustmentRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<StockAdjustmentDto> ApproveAdjustmentAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken);
    Task<StockAdjustmentDto> RejectAdjustmentAsync(int id, RejectAdjustmentRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
}

public sealed class InventoryService : IInventoryService
{
    private readonly RmsDbContext _db;
    private readonly IDocumentNumberService _docNumbers;
    private readonly IAuditService _audit;

    public InventoryService(RmsDbContext db, IDocumentNumberService docNumbers, IAuditService audit)
    {
        _db = db;
        _docNumbers = docNumbers;
        _audit = audit;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync(string? search, bool activeOnly, bool includeArchived, CancellationToken cancellationToken)
    {
        await EnsureFixedSectionsAsync(cancellationToken);

        var fixedCodes = new[] { "APPL", "FURN" };
        var query = _db.Categories
            .AsNoTracking()
            .Where(c => fixedCodes.Contains(c.Code));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.Code.Contains(term) || c.Name.Contains(term));
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                IsDeleted = c.IsDeleted
            })
            .ToListAsync(cancellationToken);
    }

    private async Task EnsureFixedSectionsAsync(CancellationToken cancellationToken)
    {
        var fixedSections = new (string Code, string Name, string Description)[]
        {
            ("APPL", "Appliances", "Home and kitchen appliances"),
            ("FURN", "Home Furniture", "Living room, bedroom, and dining furniture")
        };

        var existing = await _db.Categories.IgnoreQueryFilters()
            .Where(c => c.Code == "APPL" || c.Code == "FURN")
            .ToListAsync(cancellationToken);

        bool changed = false;
        foreach (var sec in fixedSections)
        {
            var match = existing.FirstOrDefault(c => c.Code == sec.Code);
            if (match is null)
            {
                _db.Categories.Add(new Category
                {
                    Code = sec.Code,
                    Name = sec.Name,
                    Description = sec.Description,
                    IsActive = true
                });
                changed = true;
            }
            else if (match.IsDeleted || !match.IsActive || match.Name != sec.Name)
            {
                match.IsDeleted = false;
                match.IsActive = true;
                match.Name = sec.Name;
                changed = true;
            }
        }

        if (changed)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<CategoryDto> CreateCategoryAsync(SaveCategoryRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateCategoryRequest(request);
        var code = request.Code.Trim().ToUpperInvariant();

        var exists = await _db.Categories.IgnoreQueryFilters().AnyAsync(c => c.Code == code, cancellationToken);
        if (exists)
        {
            throw new DomainException($"Category code '{code}' already exists.", "CONFLICT");
        }

        var category = new Category
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IsActive = request.IsActive
        };

        _db.Categories.Add(category);
        _audit.AddLog(actorUserId, actorUsername, "Inventory.CreateCategory", nameof(Category), category.Id, null, new { category.Code, category.Name });
        await _db.SaveChangesAsync(cancellationToken);

        return MapCategory(category);
    }

    public async Task<CategoryDto> UpdateCategoryAsync(int id, SaveCategoryRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateCategoryRequest(request);
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Category not found.");

        var code = request.Code.Trim().ToUpperInvariant();
        var duplicate = await _db.Categories.IgnoreQueryFilters().AnyAsync(c => c.Code == code && c.Id != id, cancellationToken);
        if (duplicate)
        {
            throw new DomainException($"Category code '{code}' already exists.", "CONFLICT");
        }

        var oldValues = new { category.Code, category.Name, category.IsActive };
        category.Code = code;
        category.Name = request.Name.Trim();
        category.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        category.IsActive = request.IsActive;

        _audit.AddLog(actorUserId, actorUsername, "Inventory.UpdateCategory", nameof(Category), category.Id, oldValues, new { category.Code, category.Name, category.IsActive });
        await _db.SaveChangesAsync(cancellationToken);

        return MapCategory(category);
    }

    public async Task ArchiveCategoryAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Category not found.");

        var inUse = await _db.Products.AnyAsync(p => p.CategoryId == id, cancellationToken);
        if (inUse)
        {
            throw new DomainException("Cannot archive a category that still has active products assigned to it.");
        }

        category.IsActive = false;
        _db.Categories.Remove(category);
        _audit.AddLog(actorUserId, actorUsername, "Inventory.ArchiveCategory", nameof(Category), category.Id, new { category.Code, category.Name }, new { IsDeleted = true });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreCategoryAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var category = await _db.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Category not found.");

        category.IsDeleted = false;
        category.IsActive = true;

        var archivedProducts = await _db.Products.IgnoreQueryFilters()
            .Where(p => p.CategoryId == id && p.IsDeleted)
            .ToListAsync(cancellationToken);
        foreach (var p in archivedProducts)
        {
            p.IsDeleted = false;
            p.IsActive = true;
        }

        _audit.AddLog(actorUserId, actorUsername, "Inventory.RestoreCategory", nameof(Category), category.Id,
            new { IsDeleted = true },
            new { IsDeleted = false, RestoredConnectedProducts = archivedProducts.Count });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(
        PagedRequest request,
        int? categoryId,
        string? stockFilter,
        bool activeOnly,
        bool includeArchived,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = (includeArchived ? _db.Products.IgnoreQueryFilters() : _db.Products)
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.StockBalance)
            .AsQueryable();

        if (activeOnly)
        {
            query = query.Where(p => p.IsActive && !p.IsDeleted);
        }

        if (categoryId.HasValue && categoryId.Value != 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            if (int.TryParse(term, out var idTerm))
            {
                query = query.Where(p =>
                    p.Id == idTerm ||
                    p.ProductCode.Contains(term) ||
                    p.Name.Contains(term));
            }
            else
            {
                query = query.Where(p =>
                    p.ProductCode.Contains(term) ||
                    (p.Barcode != null && p.Barcode.Contains(term)) ||
                    p.Name.Contains(term));
            }
        }

        if (string.Equals(stockFilter, "LowStock", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.StockBalance != null && p.StockBalance.QuantityOnHand > 0 && p.StockBalance.QuantityOnHand <= p.ReorderLevel);
        }
        else if (string.Equals(stockFilter, "OutOfStock", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.StockBalance == null || p.StockBalance.QuantityOnHand <= 0);
        }
        else if (string.Equals(stockFilter, "InStock", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.StockBalance != null && p.StockBalance.QuantityOnHand > p.ReorderLevel);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var entities = await query
            .OrderBy(p => p.IsDeleted)
            .ThenBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>
        {
            Items = entities.Select(MapProduct).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto> GetProductByIdAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.StockBalance)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        return MapProduct(product);
    }

    public async Task<ProductDto> CreateProductAsync(SaveProductRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateProductRequest(request);
        if (request.SellingPrice <= 0m)
            throw new DomainException("Selling price must be greater than 0.00.");
        if (request.AverageCost <= 0m)
            throw new DomainException("Initial unit cost must be greater than 0.00.");
        if (request.ReorderLevel <= 0m)
            throw new DomainException("Reorder level must be greater than 0.");

        var normalizedName = request.Name.Trim();
        if (await _db.Products.IgnoreQueryFilters().AnyAsync(p => p.Name.ToLower() == normalizedName.ToLower(), cancellationToken))
        {
            throw new DomainException($"Product name '{normalizedName}' already exists.", "CONFLICT");
        }
        var code = string.IsNullOrWhiteSpace(request.ProductCode)
            ? "PRD-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant()
            : request.ProductCode.Trim().ToUpperInvariant();
        var barcode = string.IsNullOrWhiteSpace(request.Barcode) ? null : request.Barcode.Trim();

        if (await _db.Products.IgnoreQueryFilters().AnyAsync(p => p.ProductCode == code, cancellationToken))
        {
            throw new DomainException($"Product code '{code}' already exists.", "CONFLICT");
        }

        if (barcode is not null && await _db.Products.IgnoreQueryFilters().AnyAsync(p => p.Barcode == barcode, cancellationToken))
        {
            throw new DomainException($"Barcode '{barcode}' is already assigned to another product.", "CONFLICT");
        }

        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken)
            ?? throw new ArgumentException("Selected category does not exist.");

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var product = new Product
        {
            ProductCode = code,
            Barcode = barcode,
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CategoryId = category.Id,
            UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PCS" : request.UnitOfMeasure.Trim().ToUpperInvariant(),
            SellingPrice = decimal.Round(request.SellingPrice, 2),
            AverageCost = decimal.Round(request.AverageCost, 2),
            ReorderLevel = decimal.Round(request.ReorderLevel, 0, MidpointRounding.AwayFromZero),
            IsTaxable = request.IsTaxable,
            IsActive = request.IsActive
        };

        var balance = new StockBalance
        {
            Product = product,
            QuantityOnHand = 0m,
            AverageUnitCost = product.AverageCost
        };

        _db.Products.Add(product);
        _db.StockBalances.Add(balance);

        _audit.AddLog(actorUserId, actorUsername, "Inventory.CreateProduct", nameof(Product), product.Id, null,
            new { product.ProductCode, product.Name, product.SellingPrice, product.AverageCost });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        product.Category = category;
        product.StockBalance = balance;
        return MapProduct(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, SaveProductRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        ValidateProductRequest(request);
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.StockBalance)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        var code = string.IsNullOrWhiteSpace(request.ProductCode)
            ? product.ProductCode
            : request.ProductCode.Trim().ToUpperInvariant();
        var barcode = string.IsNullOrWhiteSpace(request.Barcode) ? null : request.Barcode.Trim();

        if (await _db.Products.IgnoreQueryFilters().AnyAsync(p => p.ProductCode == code && p.Id != id, cancellationToken))
        {
            throw new DomainException($"Product code '{code}' already exists.", "CONFLICT");
        }

        if (request.SellingPrice <= 0m)
            throw new DomainException("Selling price must be greater than 0.00.");
        if (request.AverageCost <= 0m)
            throw new DomainException("Initial unit cost must be greater than 0.00.");
        if (request.ReorderLevel <= 0m)
            throw new DomainException("Reorder level must be greater than 0.");

        var normalizedUpdateName = request.Name.Trim();
        if (await _db.Products.IgnoreQueryFilters().AnyAsync(p => p.Name.ToLower() == normalizedUpdateName.ToLower() && p.Id != id, cancellationToken))
        {
            throw new DomainException($"Product name '{normalizedUpdateName}' already exists.", "CONFLICT");
        }

        if (barcode is not null && await _db.Products.IgnoreQueryFilters().AnyAsync(p => p.Barcode == barcode && p.Id != id, cancellationToken))
        {
            throw new DomainException($"Barcode '{barcode}' is already assigned to another product.", "CONFLICT");
        }

        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken)
            ?? throw new ArgumentException("Selected category does not exist.");

        var oldPrice = product.SellingPrice;
        var newPrice = decimal.Round(request.SellingPrice, 2);

        product.ProductCode = code;
        product.Barcode = barcode;
        product.Name = request.Name.Trim();
        product.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        product.CategoryId = category.Id;
        product.Category = category;
        product.UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PCS" : request.UnitOfMeasure.Trim().ToUpperInvariant();
        product.SellingPrice = newPrice;
        product.ReorderLevel = decimal.Round(request.ReorderLevel, 0, MidpointRounding.AwayFromZero);
        product.IsTaxable = request.IsTaxable;
        product.IsActive = request.IsActive;

        if (oldPrice != newPrice)
        {
            _audit.AddLog(actorUserId, actorUsername, "Inventory.PriceChange", nameof(Product), product.Id,
                new { SellingPrice = oldPrice },
                new { SellingPrice = newPrice });
        }
        else
        {
            _audit.AddLog(actorUserId, actorUsername, "Inventory.UpdateProduct", nameof(Product), product.Id, null,
                new { product.ProductCode, product.Name, product.IsActive });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return MapProduct(product);
    }

    public async Task ArchiveProductAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        product.IsActive = false;
        _db.Products.Remove(product);
        _audit.AddLog(actorUserId, actorUsername, "Inventory.ArchiveProduct", nameof(Product), product.Id, new { product.ProductCode, product.Name }, new { IsDeleted = true });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreProductAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        var product = await _db.Products.IgnoreQueryFilters()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        product.IsDeleted = false;
        product.IsActive = true;

        bool restoredCategory = false;
        var category = await _db.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == product.CategoryId, cancellationToken);
        if (category is not null && category.IsDeleted)
        {
            category.IsDeleted = false;
            category.IsActive = true;
            restoredCategory = true;
        }

        _audit.AddLog(actorUserId, actorUsername, "Inventory.RestoreProduct", nameof(Product), product.Id,
            new { IsDeleted = true },
            new { IsDeleted = false, RestoredParentCategory = restoredCategory });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<StockMovementDto>> GetMovementsAsync(
        PagedRequest request,
        int? productId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .AsQueryable();

        if (productId.HasValue && productId.Value != 0)
        {
            query = query.Where(m => m.ProductId == productId.Value);
        }
        if (fromUtc.HasValue)
        {
            query = query.Where(m => m.CreatedAtUtc >= fromUtc.Value);
        }
        if (toUtc.HasValue)
        {
            query = query.Where(m => m.CreatedAtUtc <= toUtc.Value);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(m =>
                m.Product.Name.Contains(term) ||
                m.Product.ProductCode.Contains(term) ||
                (m.ReferenceNumber != null && m.ReferenceNumber.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new StockMovementDto
            {
                Id = m.Id,
                ProductId = m.ProductId,
                ProductCode = m.Product.ProductCode,
                ProductName = m.Product.Name,
                MovementType = m.MovementType.ToString(),
                QuantityDelta = m.QuantityDelta,
                QuantityAfter = m.QuantityAfter,
                UnitCost = m.UnitCost,
                ReferenceType = m.ReferenceType,
                ReferenceNumber = m.ReferenceNumber,
                Notes = m.Notes,
                CreatedAtUtc = m.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<StockMovementDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<StockAdjustmentDto>> GetAdjustmentsAsync(
        PagedRequest request,
        string? status,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        var query = _db.StockAdjustments
            .AsNoTracking()
            .Include(a => a.Lines)
            .ThenInclude(l => l.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<StockAdjustmentStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(a => a.Status == parsedStatus);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var entities = await query
            .OrderByDescending(a => a.AdjustmentDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<StockAdjustmentDto>
        {
            Items = entities.Select(MapAdjustment).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<StockAdjustmentDto> CreateAdjustmentAsync(
        CreateStockAdjustmentRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Adjustment reason is required.");
        }

        if (request.Lines is null || request.Lines.Count == 0)
        {
            throw new ArgumentException("At least one product line is required.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var productIds = request.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _db.Products
            .Include(p => p.StockBalance)
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new ArgumentException("One or more selected products were not found.");
        }

        var threshold = await _db.StoreSettings
            .AsNoTracking()
            .Select(s => s.StockAdjustmentApprovalThreshold)
            .FirstOrDefaultAsync(cancellationToken);

        var adjustmentNumber = await _docNumbers.NextNumberAsync("StockAdjustment", "ADJ-", cancellationToken);

        var adjustment = new StockAdjustment
        {
            AdjustmentNumber = adjustmentNumber,
            AdjustmentDateUtc = DateTime.UtcNow,
            Reason = request.Reason.Trim(),
            Status = StockAdjustmentStatus.PendingApproval
        };

        decimal totalImpact = 0m;
        foreach (var lineReq in request.Lines)
        {
            if (lineReq.CountedQuantity < 0)
            {
                throw new DomainException("Counted quantity cannot be negative.");
            }

            var product = products[lineReq.ProductId];
            var balance = product.StockBalance;
            if (balance is null)
            {
                balance = new StockBalance
                {
                    Product = product,
            QuantityOnHand = 0m,
                    AverageUnitCost = product.AverageCost
                };
                _db.StockBalances.Add(balance);
                product.StockBalance = balance;
            }

            var delta = decimal.Round(lineReq.CountedQuantity - balance.QuantityOnHand, 3);
            if (delta == 0m)
            {
                continue;
            }

            var unitCost = balance.AverageUnitCost > 0 ? balance.AverageUnitCost : product.AverageCost;
            var costImpact = decimal.Round(Math.Abs(delta) * unitCost, 2);
            totalImpact += costImpact;

            adjustment.Lines.Add(new StockAdjustmentLine
            {
                StockAdjustmentId = adjustment.Id,
                ProductId = product.Id,
                Product = product,
                SystemQuantity = balance.QuantityOnHand,
                CountedQuantity = decimal.Round(lineReq.CountedQuantity, 3),
                QuantityDelta = delta,
                UnitCost = unitCost,
                TotalCostImpact = costImpact,
                LineReason = string.IsNullOrWhiteSpace(lineReq.LineReason) ? null : lineReq.LineReason.Trim()
            });
        }

        if (adjustment.Lines.Count == 0)
        {
            throw new DomainException("No stock quantity changes were specified.");
        }

        adjustment.TotalCostImpact = totalImpact;
        _db.StockAdjustments.Add(adjustment);
        await _db.SaveChangesAsync(cancellationToken);

        if (totalImpact <= threshold)
        {
            adjustment.Status = StockAdjustmentStatus.Approved;
            adjustment.ApprovedByUserId = actorUserId;
            adjustment.ApprovedAtUtc = DateTime.UtcNow;
            ApplyAdjustmentToStock(adjustment, products);
        }

        _audit.AddLog(actorUserId, actorUsername, "Inventory.CreateStockAdjustment", nameof(StockAdjustment), adjustment.Id, null,
            new { adjustment.AdjustmentNumber, adjustment.Status, adjustment.TotalCostImpact, adjustment.Reason });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return MapAdjustment(adjustment);
    }

    public async Task<StockAdjustmentDto> ApproveAdjustmentAsync(int id, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        var adjustment = await _db.StockAdjustments
            .Include(a => a.Lines)
            .ThenInclude(l => l.Product)
            .ThenInclude(p => p.StockBalance)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Stock adjustment not found.");

        if (adjustment.Status != StockAdjustmentStatus.PendingApproval)
        {
            throw new DomainException($"Adjustment '{adjustment.AdjustmentNumber}' is already {adjustment.Status}.");
        }

        var products = adjustment.Lines
            .Select(l => l.Product)
            .GroupBy(p => p.Id)
            .ToDictionary(g => g.Key, g => g.First());

        adjustment.Status = StockAdjustmentStatus.Approved;
        adjustment.ApprovedByUserId = actorUserId;
        adjustment.ApprovedAtUtc = DateTime.UtcNow;

        ApplyAdjustmentToStock(adjustment, products);

        _audit.AddLog(actorUserId, actorUsername, "Inventory.ApproveStockAdjustment", nameof(StockAdjustment), adjustment.Id,
            new { Status = "PendingApproval" },
            new { Status = "Approved", adjustment.TotalCostImpact });

        await _db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return MapAdjustment(adjustment);
    }

    public async Task<StockAdjustmentDto> RejectAdjustmentAsync(int id, RejectAdjustmentRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Rejection reason is required.");
        }

        var adjustment = await _db.StockAdjustments
            .Include(a => a.Lines)
            .ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Stock adjustment not found.");

        if (adjustment.Status != StockAdjustmentStatus.PendingApproval)
        {
            throw new DomainException($"Adjustment '{adjustment.AdjustmentNumber}' is already {adjustment.Status}.");
        }

        adjustment.Status = StockAdjustmentStatus.Rejected;
        adjustment.ApprovedByUserId = actorUserId;
        adjustment.ApprovedAtUtc = DateTime.UtcNow;
        adjustment.RejectionReason = request.Reason.Trim();

        _audit.AddLog(actorUserId, actorUsername, "Inventory.RejectStockAdjustment", nameof(StockAdjustment), adjustment.Id,
            new { Status = "PendingApproval" },
            new { Status = "Rejected", adjustment.RejectionReason });

        await _db.SaveChangesAsync(cancellationToken);
        return MapAdjustment(adjustment);
    }

    private void ApplyAdjustmentToStock(StockAdjustment adjustment, Dictionary<int, Product> products)
    {
        foreach (var line in adjustment.Lines)
        {
            var product = products[line.ProductId];
            var balance = product.StockBalance!;
            var newQty = decimal.Round(balance.QuantityOnHand + line.QuantityDelta, 3);
            if (newQty < 0)
            {
                throw new InsufficientStockException(product.Id, product.Name, Math.Abs(line.QuantityDelta), balance.QuantityOnHand);
            }

            balance.QuantityOnHand = newQty;

            _db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = line.QuantityDelta >= 0 ? StockMovementType.AdjustmentIn : StockMovementType.AdjustmentOut,
                QuantityDelta = line.QuantityDelta,
                QuantityAfter = newQty,
                UnitCost = line.UnitCost,
                ReferenceType = "StockAdjustment",
                ReferenceId = adjustment.Id,
                ReferenceNumber = adjustment.AdjustmentNumber,
                Notes = line.LineReason ?? adjustment.Reason
            });
        }
    }

    private static void ValidateCategoryRequest(SaveCategoryRequest request)
    {
        if (request is null)
        {
            throw new ArgumentException("Request body is required.");
        }
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            throw new ArgumentException("Category code is required.");
        }
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Category name is required.");
        }
    }

    private static void ValidateProductRequest(SaveProductRequest request)
    {
        if (request is null)
        {
            throw new ArgumentException("Request body is required.");
        }
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Product name is required.");
        }
        if (request.SellingPrice < 0)
        {
            throw new ArgumentException("Selling price cannot be negative.");
        }
        if (request.AverageCost < 0)
        {
            throw new ArgumentException("Cost cannot be negative.");
        }
        if (request.ReorderLevel < 0)
        {
            throw new ArgumentException("Reorder level cannot be negative.");
        }
    }

    private static CategoryDto MapCategory(Category c) => new()
    {
        Id = c.Id,
        Code = c.Code,
        Name = c.Name,
        Description = c.Description,
        IsActive = c.IsActive,
        IsDeleted = c.IsDeleted
    };

    private static ProductDto MapProduct(Product p)
    {
        var qty = p.StockBalance?.QuantityOnHand ?? 0m;
        var status = qty <= 0m ? "Out of Stock" : (qty <= p.ReorderLevel ? "Low Stock" : "In Stock");

        return new ProductDto
        {
            Id = p.Id,
            ProductCode = p.ProductCode,
            Barcode = p.Barcode,
            Name = p.Name,
            Description = p.Description,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name ?? string.Empty,
            UnitOfMeasure = p.UnitOfMeasure,
            SellingPrice = p.SellingPrice,
            AverageCost = p.StockBalance?.AverageUnitCost ?? p.AverageCost,
            ReorderLevel = p.ReorderLevel,
            QuantityOnHand = qty,
            StockStatus = status,
            IsTaxable = p.IsTaxable,
            IsActive = p.IsActive,
            IsDeleted = p.IsDeleted
        };
    }

    private static StockAdjustmentDto MapAdjustment(StockAdjustment a) => new()
    {
        Id = a.Id,
        AdjustmentNumber = a.AdjustmentNumber,
        AdjustmentDateUtc = a.AdjustmentDateUtc,
        Reason = a.Reason,
        Status = a.Status.ToString(),
        TotalCostImpact = a.TotalCostImpact,
        ApprovedAtUtc = a.ApprovedAtUtc,
        RejectionReason = a.RejectionReason,
        Lines = a.Lines.Select(l => new StockAdjustmentLineDto
        {
            Id = l.Id,
            ProductId = l.ProductId,
            ProductCode = l.Product?.ProductCode ?? string.Empty,
            ProductName = l.Product?.Name ?? string.Empty,
            SystemQuantity = l.SystemQuantity,
            CountedQuantity = l.CountedQuantity,
            QuantityDelta = l.QuantityDelta,
            UnitCost = l.UnitCost,
            TotalCostImpact = l.TotalCostImpact,
            LineReason = l.LineReason
        }).ToList()
    };
}
