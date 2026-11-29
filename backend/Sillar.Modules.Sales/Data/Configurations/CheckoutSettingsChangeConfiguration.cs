using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sillar.Modules.Sales.Domain;

namespace Sillar.Modules.Sales.Data.Configurations;

internal sealed class CheckoutSettingsChangeConfiguration : IEntityTypeConfiguration<CheckoutSettingsChange>
{
    public void Configure(EntityTypeBuilder<CheckoutSettingsChange> b)
    {
        b.ToTable("checkout_settings_changes", t =>
            t.HasCheckConstraint("ck_checkout_settings_changes_actor", "btrim(actor_name) <> '' AND actor_local_id > 0 AND btrim(actor_home_node) <> ''"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        b.Property(x => x.Version).HasColumnName("version");
        b.HasIndex(x => x.Version).IsUnique();
        b.Property(x => x.PaymentDueHours).HasColumnName("payment_due_hours");
        b.Property(x => x.YapePhone).HasColumnName("yape_phone").HasMaxLength(9);
        b.Property(x => x.YapeHolder).HasColumnName("yape_holder").HasMaxLength(200);
        b.Property(x => x.PaymentInstructions).HasColumnName("payment_instructions").HasMaxLength(4000);
        b.Property(x => x.ActorName).HasColumnName("actor_name").HasMaxLength(300);
        b.Property(x => x.ActorLocalId).HasColumnName("actor_local_id");
        b.Property(x => x.ActorHomeNode).HasColumnName("actor_home_node").HasMaxLength(100);
        b.Property(x => x.ChangedAt).HasColumnName("changed_at");
    }
}
