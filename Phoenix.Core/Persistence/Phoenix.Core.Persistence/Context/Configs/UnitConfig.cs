using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Persistence.Context.Configs;

internal class UnitConfig : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("units");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .HasConversion(e => e.Value, e => new TextValue(e));
        builder.Property(x => x.Description)
            .HasConversion(e => e.Value, e => new TextValue(e));
        
        builder.HasMany(e => e.SubUnits)
            .WithOne(e => e.ParentUnit)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.Teams)
            .WithMany();
        
        builder.HasMany(x => x.Metrics)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Dependencies)
            .WithOne()
            .HasForeignKey(e => e.DependedUnitId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}