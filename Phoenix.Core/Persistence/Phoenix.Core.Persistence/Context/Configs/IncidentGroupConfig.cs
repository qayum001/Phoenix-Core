using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Persistence.Context.Configs;

public class IncidentGroupConfig : IEntityTypeConfiguration<IncidentGroup>
{
    public void Configure(EntityTypeBuilder<IncidentGroup> builder)
    {
        builder.ToTable("incident_groups");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .HasConversion(e => e.Value, e => new TextValue(e));
        
        builder.HasMany(e => e.Incidents)
            .WithOne();
    }
}