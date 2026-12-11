using etlc_rms.domain.Entities.Disbursement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace etlc_rms.infrastructure.Data.Configurations.Disbursement;

public class SupplierInvoiceConfiguration : IEntityTypeConfiguration<SupplierInvoice>
{
    public void Configure(EntityTypeBuilder<SupplierInvoice> builder)
    {
        builder.ToTable("SupplierInvoices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.InvoiceNumber).IsRequired().HasMaxLength(64);
        builder.Property(x => x.InvoicedAmount).HasPrecision(18, 2);
        builder.Property(x => x.AcceptedPayableAmount).HasPrecision(18, 2);
        builder.Property(x => x.PaidAmount).HasPrecision(18, 2);
        builder.Property(x => x.BalanceAmount).HasPrecision(18, 2);
        builder.Property(x => x.DiscrepancyNotes).HasMaxLength(500);
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasIndex(x => x.InvoiceNumber).IsUnique();
        builder.HasIndex(x => x.SupplierId);

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId);

        builder.HasOne(x => x.PurchaseOrder)
            .WithMany()
            .HasForeignKey(x => x.PurchaseOrderId);

        builder.HasOne(x => x.GoodsReceipt)
            .WithMany()
            .HasForeignKey(x => x.GoodsReceiptId);
    }
}

public class DisbursementConfiguration : IEntityTypeConfiguration<domain.Entities.Disbursement.Disbursement>
{
    public void Configure(EntityTypeBuilder<domain.Entities.Disbursement.Disbursement> builder)
    {
        builder.ToTable("Disbursements");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.DisbursementNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.ReferenceNumber).HasMaxLength(128);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.ReversalReason).HasMaxLength(500);

        builder.HasIndex(x => x.DisbursementNumber).IsUnique();
        builder.HasIndex(x => x.SupplierInvoiceId);

        builder.HasOne(x => x.SupplierInvoice)
            .WithMany(i => i.Disbursements)
            .HasForeignKey(x => x.SupplierInvoiceId);
    }
}

public class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.ToTable("ExpenseCategories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Code).IsRequired().HasMaxLength(32);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(128);
        builder.Property(x => x.Description).HasMaxLength(500);

        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.ExpenseNumber).IsRequired().HasMaxLength(32);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.ReferenceNumber).HasMaxLength(128);
        builder.Property(x => x.Payee).HasMaxLength(200);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(500);
        builder.Property(x => x.ReversalReason).HasMaxLength(500);

        builder.HasIndex(x => x.ExpenseNumber).IsUnique();
        builder.HasIndex(x => x.ExpenseDateUtc);

        builder.HasOne(x => x.ExpenseCategory)
            .WithMany(c => c.Expenses)
            .HasForeignKey(x => x.ExpenseCategoryId);

        builder.HasOne(x => x.Attachment)
            .WithMany()
            .HasForeignKey(x => x.AttachmentId);
    }
}

public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("Attachments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.EntityType).IsRequired().HasMaxLength(64);
        builder.Property(x => x.FileName).IsRequired().HasMaxLength(255);
        builder.Property(x => x.ContentType).IsRequired().HasMaxLength(128);
        builder.Property(x => x.StoragePath).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Sha256Hash).IsRequired().HasMaxLength(64);

        builder.HasIndex(x => new { x.EntityType, x.EntityId });
    }
}
