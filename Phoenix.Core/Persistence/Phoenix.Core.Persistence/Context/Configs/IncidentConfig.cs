using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Persistence.Context.Configs;

internal class IncidentConfig : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("incidents");
        builder.HasKey(c => c.Id);

        builder.Property(e => e.Title)
            .HasConversion(e => e.Value, e => new TextValue(e));
        builder.Property(e => e.Description)
            .HasConversion(e => e.Value, e => new TextValue(e));
        
        builder.HasMany(e => e.IncidentImpacts)
            .WithOne(i => i.Incident)
            .HasForeignKey(i => i.IncidentId);

        builder.Property(e => e.Status).HasConversion<string>().HasColumnType("text");
    }
}