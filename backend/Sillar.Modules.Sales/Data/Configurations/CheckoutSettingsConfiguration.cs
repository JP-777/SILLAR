using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sillar.Modules.Sales.Domain;

namespace Sillar.Modules.Sales.Data.Configurations;

internal sealed class CheckoutSettingsConfiguration : IEntityTypeConfiguration<CheckoutSettings>
{
    public void Configure(EntityTypeBuilder<CheckoutSettings> b)
    {
        b.ToTable("checkout_settings", t =>
        {
            t.HasCheckConstraint("ck_checkout_settings_singleton", "id = 1");
            t.HasCheckConstraint("ck_checkout_settings_hours", "payment_due_hours BETWEEN 1 AND 720");
            t.HasCheckConstraint("ck_checkout_settings_yape", "(yape_phone IS NULL AND yape_holder IS NULL) OR (yape_phone IS NOT NULL AND yape_phone ~ '^9[0-9]{8}$' AND yape_holder IS NOT NULL AND btrim(yape_holder) <> '')");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.PaymentDueHours).HasColumnName("payment_due_hours").HasDefaultValue(48);
        b.Property(x => x.YapePhone).HasColumnName("yape_phone").HasMaxLength(9);
        b.Property(x => x.YapeHolder).HasColumnName("yape_holder").HasMaxLength(200);
        b.Property(x => x.PaymentInstructions).HasColumnName("payment_instructions").HasMaxLength(4000);
        b.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken().HasDefaultValueSql("gen_random_uuid()");
    }
}
