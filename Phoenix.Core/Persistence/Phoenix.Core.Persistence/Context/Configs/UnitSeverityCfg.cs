using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Persistence.Context.Configs;

public class UnitSeverityCfg : IEntityTypeConfiguration<UnitSeverity>
{
    public void Configure(EntityTypeBuilder<UnitSeverity> builder)
    {
        builder.ToTable("unit_severity");
        builder.HasKey(x => x.Id);
        
        builder.Property(e => e.Name)
            .HasConversion(e => e.Value, e => new (e)); 
        builder.Property(e => e.Description)
            .HasConversion(e => e.Value, e => new (e)); 
        builder.Property(x => x.Coefficient)
            .HasConversion(e => e.Value, e => new (e));
    }
}