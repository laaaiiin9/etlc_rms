using etlc_rms.api.Services.Audit;
using etlc_rms.contracts.Settings;
using etlc_rms.domain.Entities.Settings;
using etlc_rms.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace etlc_rms.api.Services.Settings;

public interface ISettingsService
{
    Task<StoreSettingDto> GetStoreSettingAsync(CancellationToken cancellationToken);
    Task<StoreSettingDto> UpdateStoreSettingAsync(UpdateStoreSettingRequest request, int actorUserId, string actorUsername, CancellationToken cancellationToken);
}

public sealed class SettingsService : ISettingsService
{
    private readonly RmsDbContext _db;
    private readonly IAuditService _audit;

    public SettingsService(RmsDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<StoreSettingDto> GetStoreSettingAsync(CancellationToken cancellationToken)
    {
        var setting = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken)
            ?? new StoreSetting();
        return Map(setting);
    }

    public async Task<StoreSettingDto> UpdateStoreSettingAsync(
        UpdateStoreSettingRequest request,
        int actorUserId,
        string actorUsername,
        CancellationToken cancellationToken)
    {
        if (request is null) throw new ArgumentException("Request body is required.");
        if (string.IsNullOrWhiteSpace(request.StoreName)) throw new ArgumentException("Store name is required.");
        if (request.TaxRatePercent < 0 || request.TaxRatePercent > 100) throw new ArgumentException("Tax rate must be between 0 and 100.");
        if (request.LoyaltyEarnAmountPerPoint <= 0) throw new ArgumentException("Loyalty earn amount must be greater than zero.");
        if (request.LoyaltyPointValue < 0) throw new ArgumentException("Loyalty point value cannot be negative.");

        var setting = await _db.StoreSettings.FirstOrDefaultAsync(cancellationToken);
        if (setting is null)
        {
            setting = new StoreSetting();
            _db.StoreSettings.Add(setting);
        }

        var oldValues = new { setting.StoreName, setting.TaxRatePercent, setting.LoyaltyEarnAmountPerPoint, setting.LoyaltyPointValue };

        setting.StoreName = request.StoreName.Trim();
        setting.BranchName = TrimOrNull(request.BranchName);
        setting.Address = TrimOrNull(request.Address);
        setting.Phone = TrimOrNull(request.Phone);
        setting.Email = TrimOrNull(request.Email);
        setting.TaxId = TrimOrNull(request.TaxId);
        setting.TaxRatePercent = decimal.Round(request.TaxRatePercent, 2);
        setting.IsTaxInclusive = request.IsTaxInclusive;
        setting.IsTaxAuthorityRegistered = request.IsTaxAuthorityRegistered;
        setting.ReceiptHeaderText = TrimOrNull(request.ReceiptHeaderText);
        setting.ReceiptFooterText = TrimOrNull(request.ReceiptFooterText);
        setting.DefaultPrinterName = TrimOrNull(request.DefaultPrinterName);
        setting.LoyaltyEarnAmountPerPoint = decimal.Round(request.LoyaltyEarnAmountPerPoint, 2);
        setting.LoyaltyPointValue = decimal.Round(request.LoyaltyPointValue, 2);
        setting.StockAdjustmentApprovalThreshold = decimal.Round(Math.Max(0m, request.StockAdjustmentApprovalThreshold), 2);

        _audit.AddLog(actorUserId, actorUsername, "Settings.UpdateStore", nameof(StoreSetting), setting.Id, oldValues,
            new { setting.StoreName, setting.TaxRatePercent, setting.LoyaltyEarnAmountPerPoint, setting.LoyaltyPointValue });

        await _db.SaveChangesAsync(cancellationToken);
        return Map(setting);
    }

    private static string? TrimOrNull(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

    private static StoreSettingDto Map(StoreSetting s) => new()
    {
        Id = s.Id,
        StoreName = s.StoreName,
        BranchName = s.BranchName,
        Address = s.Address,
        Phone = s.Phone,
        Email = s.Email,
        TaxId = s.TaxId,
        CurrencyCode = s.CurrencyCode,
        CurrencySymbol = s.CurrencySymbol,
        TaxRatePercent = s.TaxRatePercent,
        IsTaxInclusive = s.IsTaxInclusive,
        IsTaxAuthorityRegistered = s.IsTaxAuthorityRegistered,
        ReceiptHeaderText = s.ReceiptHeaderText,
        ReceiptFooterText = s.ReceiptFooterText,
        DefaultPrinterName = s.DefaultPrinterName,
        LoyaltyEarnAmountPerPoint = s.LoyaltyEarnAmountPerPoint,
        LoyaltyPointValue = s.LoyaltyPointValue,
        StockAdjustmentApprovalThreshold = s.StockAdjustmentApprovalThreshold
    };
}
