using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Persistence.Context.Configs;

public class IncidentImpactConfig : IEntityTypeConfiguration<IncidentImpact>
{
    public void Configure(EntityTypeBuilder<IncidentImpact> builder)
    {
        builder.ToTable("incident_impacts");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Title)
            .HasConversion(e => e.Value, e => new TextValue(e));
        builder.Property(x => x.Description)
            .HasConversion(e => e.Value, e => new TextValue(e));
    }
}