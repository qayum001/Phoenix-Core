using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Persistence.Context.Configs;

public class TeamConfig : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("teams");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasConversion(e => e.Value, e => new TextValue(e));
        
        builder.Ignore(e => e.OnDutyMembers);
        builder.Ignore(e => e.DutyAllowedMembers);
        
        builder.HasMany(x => x.Members)
            .WithOne(e => e.Team)
            .HasForeignKey(e => e.TeamId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.Type).HasConversion<string>().HasColumnType("text");
    }
}