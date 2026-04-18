using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Persistence.Context.Configs;

public class UnitDependenceCfg : IEntityTypeConfiguration<UnitDependence>
{
    public void Configure(EntityTypeBuilder<UnitDependence> builder)
    {
        builder.ToTable("unit_dependence");
        builder.HasKey(e => new { e.DependedUnitId, e.DependsOnUnitId });
    }
}