using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Releases;

namespace Phoenix.Core.Persistence.Context.Configs;

public class ReleaseCfg : IEntityTypeConfiguration<Release>
{
    public void Configure(EntityTypeBuilder<Release> builder)
    {
        builder.ToTable("releases");
        builder.HasKey(x => x.Id);

        builder.Property(e => e.Title)
            .HasConversion(e => e.Value, e => new(e));
        builder.Property(e => e.Description)
            .HasConversion(e => e.Value, e => new(e));
        builder.Property(e => e.Steps)
            .HasConversion(e => e.Value, e => new(e));
        
        builder.HasMany(e => e.Approvers)
            .WithOne(e => e.Release)
            .HasForeignKey(e => e.ReleaseId);
    }
}