using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Persistence.Context.Configs;

internal class UnitMetricConfig : IEntityTypeConfiguration<UnitMetric>
{
    public void Configure(EntityTypeBuilder<UnitMetric> builder)
    {
        builder.ToTable("unit_metrics");
        builder.HasKey(x => x.Id);
    }
}