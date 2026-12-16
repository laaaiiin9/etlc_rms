using etlc_rms.domain.Entities.Crm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace etlc_rms.infrastructure.Data.Configurations.Crm;

public class CustomerTicketConfiguration : IEntityTypeConfiguration<CustomerTicket>
{
    public void Configure(EntityTypeBuilder<CustomerTicket> builder)
    {
        builder.ToTable("CustomerTickets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn();

        builder.Property(x => x.TicketNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.Subject).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.ResolutionNotes).HasMaxLength(1000);

        builder.HasIndex(x => x.TicketNumber).IsUnique();
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.Status);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId);
    }
}

public class WarrantyRecordConfiguration : IEntityTypeConfiguration<WarrantyRecord>
{
    public void Configure(EntityTypeBuilder<WarrantyRecord> builder)
    {
        builder.ToTable("WarrantyRecords");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn();

        builder.Property(x => x.WarrantyNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.SerialNumber).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ClaimNotes).HasMaxLength(1000);

        builder.HasIndex(x => x.WarrantyNumber).IsUnique();
        builder.HasIndex(x => x.SerialNumber);
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.ProductId);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId);
    }
}

public class InstallmentPlanConfiguration : IEntityTypeConfiguration<InstallmentPlan>
{
    public void Configure(EntityTypeBuilder<InstallmentPlan> builder)
    {
        builder.ToTable("InstallmentPlans");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn();

        builder.Property(x => x.PlanNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.ProductDescription).IsRequired().HasMaxLength(300);
        builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
        builder.Property(x => x.DownPayment).HasPrecision(18, 2);
        builder.Property(x => x.FinancedAmount).HasPrecision(18, 2);
        builder.Property(x => x.InterestRatePercent).HasPrecision(18, 2);
        builder.Property(x => x.MonthlyAmortization).HasPrecision(18, 2);
        builder.Property(x => x.RemainingBalance).HasPrecision(18, 2);
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasIndex(x => x.PlanNumber).IsUnique();
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.NextDueDateUtc);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId);
    }
}

public class InstallmentPaymentConfiguration : IEntityTypeConfiguration<InstallmentPayment>
{
    public void Configure(EntityTypeBuilder<InstallmentPayment> builder)
    {
        builder.ToTable("InstallmentPayments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityColumn();

        builder.Property(x => x.ReceiptNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.AmountPaid).HasPrecision(18, 2);
        builder.Property(x => x.ReferenceNumber).HasMaxLength(100);
        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasIndex(x => x.ReceiptNumber).IsUnique();
        builder.HasIndex(x => x.InstallmentPlanId);

        builder.HasOne(x => x.InstallmentPlan)
            .WithMany(p => p.Payments)
            .HasForeignKey(x => x.InstallmentPlanId);
    }
}
