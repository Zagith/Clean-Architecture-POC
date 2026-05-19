using CQRS.MarketTelemetry.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRS.MarketTelemetry.Infrastructure.Persistence.Configurations;

internal sealed class MarketSnapshotConfiguration : IEntityTypeConfiguration<MarketSnapshot>
{
    public void Configure(EntityTypeBuilder<MarketSnapshot> builder)
    {
        builder.ToTable("market_snapshots");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
               .ValueGeneratedNever();

        builder.Property(x => x.AssetSymbol)
               .IsRequired()
               .HasMaxLength(20)
               .HasColumnName("asset_symbol");

        builder.Property(x => x.Price)
               .HasPrecision(18, 8)
               .HasColumnName("price");

        builder.Property(x => x.RsiValue)
               .HasPrecision(8, 4)
               .HasColumnName("rsi_value");

        builder.Property(x => x.Timestamp)
               .HasColumnName("timestamp");

        builder.Property(x => x.CalculatedAction)
               .HasConversion<string>()
               .HasMaxLength(10)
               .HasColumnName("calculated_action");
    }
}
