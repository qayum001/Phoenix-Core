using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Persistence.Context.Configs;

public class IncidentSeverityCfg : IEntityTypeConfiguration<IncidentSeverity>
{
    public void Configure(EntityTypeBuilder<IncidentSeverity> builder)
    {
        builder.ToTable("incident_severity");
        builder.HasKey(x => x.Id);

        builder.Property(e => e.Name)
            .HasConversion(e => e.Value, e => new (e)); 
        builder.Property(e => e.Description)
            .HasConversion(e => e.Value, e => new (e)); 
        builder.Property(e => e.Coefficient)
            .HasConversion(e => e.Value, e => new(e));
    }
}