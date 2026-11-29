using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sillar.Modules.Sales.Domain;
using Sillar.Shared.Data.Replication;

namespace Sillar.Modules.Sales.Data.Configurations;

internal sealed class OrderPaymentNoticeConfiguration : IEntityTypeConfiguration<OrderPaymentNotice>
{
    public void Configure(EntityTypeBuilder<OrderPaymentNotice> b)
    {
        b.ToTable("order_payment_notices", t => {
            t.HasCheckConstraint("ck_order_payment_notices_request", "request_id <> '00000000-0000-0000-0000-000000000000'");
            t.HasCheckConstraint("ck_order_payment_notices_author", "btrim(reported_by_name) <> '' AND reported_by_customer_account_local_id > 0 AND btrim(reported_by_customer_account_home_node) <> ''");
            t.HasCheckConstraint("ck_order_payment_notices_reference", "reference IS NULL OR btrim(reference) <> ''");
        });
        b.HasKey(x => x.OrderPaymentNoticeId).HasName("pk_order_payment_notices");
        b.Property(x => x.OrderPaymentNoticeId).HasColumnName("order_payment_notice_id").ValueGeneratedNever();
        b.Property(x => x.OrderId).HasColumnName("order_id");
        b.Property(x => x.RequestId).HasColumnName("request_id");
        b.Property(x => x.Reference).HasColumnName("reference").HasMaxLength(200);
        b.Property(x => x.ReportedAt).HasColumnName("reported_at");
        b.Property(x => x.WasLate).HasColumnName("was_late");
        b.Property(x => x.ReportedByName).HasColumnName("reported_by_name").IsRequired();
        b.Property(x => x.ReportedByCustomerAccountLocalId).HasColumnName("reported_by_customer_account_local_id");
        b.Property(x => x.ReportedByCustomerAccountHomeNode).HasColumnName("reported_by_customer_account_home_node").IsRequired();
        b.MapReplication();
        b.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_order_payment_notices_order");
        b.HasIndex(x => new { x.OrderId, x.RequestId }).IsUnique().HasDatabaseName("uq_order_payment_notices_request");
        b.HasAlternateKey(x => new { x.OrderId, x.OrderPaymentNoticeId }).HasName("uq_order_payment_notices_order_identity");
    }
}
