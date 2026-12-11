using etlc_rms.domain.Entities.Crm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace etlc_rms.infrastructure.Data.Configurations.Crm;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.CustomerNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Phone).HasMaxLength(32);
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasIndex(x => x.CustomerNumber).IsUnique();
        builder.HasIndex(x => x.Phone);
    }
}

public class LoyaltyAccountConfiguration : IEntityTypeConfiguration<LoyaltyAccount>
{
    public void Configure(EntityTypeBuilder<LoyaltyAccount> builder)
    {
        builder.ToTable("LoyaltyAccounts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.PointsBalance).HasPrecision(18, 2);
        builder.Property(x => x.LifetimePointsEarned).HasPrecision(18, 2);
        builder.Property(x => x.LifetimePointsRedeemed).HasPrecision(18, 2);

        builder.HasIndex(x => x.CustomerId).IsUnique();
        builder.HasOne(x => x.Customer)
            .WithOne(c => c.LoyaltyAccount)
            .HasForeignKey<LoyaltyAccount>(x => x.CustomerId);
    }
}

public class LoyaltyTransactionConfiguration : IEntityTypeConfiguration<LoyaltyTransaction>
{
    public void Configure(EntityTypeBuilder<LoyaltyTransaction> builder)
    {
        builder.ToTable("LoyaltyTransactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.PointsDelta).HasPrecision(18, 2);
        builder.Property(x => x.BalanceAfter).HasPrecision(18, 2);
        builder.Property(x => x.Reason).HasMaxLength(256);

        builder.HasIndex(x => x.LoyaltyAccountId);
        builder.HasIndex(x => x.ReferenceSaleId);

        builder.HasOne(x => x.LoyaltyAccount)
            .WithMany(a => a.Transactions)
            .HasForeignKey(x => x.LoyaltyAccountId);
    }
}

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Code).IsRequired().HasMaxLength(32);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.DiscountValue).HasPrecision(18, 2);
        builder.Property(x => x.MinimumPurchaseAmount).HasPrecision(18, 2);

        builder.HasIndex(x => x.Code).IsUnique();
    }
}
