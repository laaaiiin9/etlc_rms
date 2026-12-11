using etlc_rms.domain.Entities.Audit;
using etlc_rms.domain.Entities.Settings;
using etlc_rms.domain.Entities.Sync;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace etlc_rms.infrastructure.Data.Configurations.Settings;

public class StoreSettingConfiguration : IEntityTypeConfiguration<StoreSetting>
{
    public void Configure(EntityTypeBuilder<StoreSetting> builder)
    {
        builder.ToTable("StoreSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.StoreName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.BranchName).HasMaxLength(150);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.Phone).HasMaxLength(32);
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.TaxId).HasMaxLength(64);
        builder.Property(x => x.CurrencyCode).IsRequired().HasMaxLength(8);
        builder.Property(x => x.CurrencySymbol).IsRequired().HasMaxLength(8);
        builder.Property(x => x.TaxRatePercent).HasPrecision(18, 2);
        builder.Property(x => x.ReceiptHeaderText).HasMaxLength(500);
        builder.Property(x => x.ReceiptFooterText).HasMaxLength(500);
        builder.Property(x => x.DefaultPrinterName).HasMaxLength(200);
        builder.Property(x => x.LoyaltyEarnAmountPerPoint).HasPrecision(18, 2);
        builder.Property(x => x.LoyaltyPointValue).HasPrecision(18, 2);
        builder.Property(x => x.StockAdjustmentApprovalThreshold).HasPrecision(18, 2);
    }
}

public class DocumentSequenceConfiguration : IEntityTypeConfiguration<DocumentSequence>
{
    public void Configure(EntityTypeBuilder<DocumentSequence> builder)
    {
        builder.ToTable("DocumentSequences");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.DocumentType).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Prefix).IsRequired().HasMaxLength(16);

        builder.HasIndex(x => x.DocumentType).IsUnique();
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Username).HasMaxLength(64);
        builder.Property(x => x.Action).IsRequired().HasMaxLength(100);
        builder.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.CorrelationId).HasMaxLength(64);
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasIndex(x => x.OccurredAtUtc);
        builder.HasIndex(x => new { x.EntityName, x.EntityId });
    }
}

public class SyncOutboxConfiguration : IEntityTypeConfiguration<SyncOutbox>
{
    public void Configure(EntityTypeBuilder<SyncOutbox> builder)
    {
        builder.ToTable("SyncOutbox");
        builder.HasKey(x => x.Sequence);
        builder.Property(x => x.Sequence).ValueGeneratedOnAdd();

        builder.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.PayloadJson).IsRequired();
        builder.Property(x => x.LastError).HasMaxLength(1000);

        builder.HasIndex(x => x.MessageId).IsUnique();
        builder.HasIndex(x => x.SentAtUtc);
    }
}

public class SyncInboxConfiguration : IEntityTypeConfiguration<SyncInbox>
{
    public void Configure(EntityTypeBuilder<SyncInbox> builder)
    {
        builder.ToTable("SyncInbox");
        builder.HasKey(x => x.MessageId);
        builder.Property(x => x.MessageId).ValueGeneratedNever();

        builder.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
    }
}

public class SyncStateConfiguration : IEntityTypeConfiguration<SyncState>
{
    public void Configure(EntityTypeBuilder<SyncState> builder)
    {
        builder.ToTable("SyncState");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.DeviceName).IsRequired().HasMaxLength(128);
        builder.Property(x => x.LastError).HasMaxLength(1000);
    }
}
