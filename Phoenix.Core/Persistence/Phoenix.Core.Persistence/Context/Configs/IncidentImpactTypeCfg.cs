using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Persistence.Context.Configs;

public class IncidentImpactTypeCfg : IEntityTypeConfiguration<IncidentImpactType>
{
    public void Configure(EntityTypeBuilder<IncidentImpactType> builder)
    {
        builder.ToTable("incident_impact_type");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .HasConversion(e => e.Value, e => new (e)); 
        builder.Property(e => e.Description)
            .HasConversion(e => e.Value, e => new (e)); 
        builder.Property(e => e.Ratio)
            .HasConversion(e => e.Value, e => new (e)); 
    }
}