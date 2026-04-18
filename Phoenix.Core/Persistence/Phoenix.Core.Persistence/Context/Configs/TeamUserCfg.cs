using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Persistence.Context.Configs;

public class TeamUserCfg : IEntityTypeConfiguration<TeamUser>
{
    public void Configure(EntityTypeBuilder<TeamUser> builder)
    {
        builder.ToTable("team_user");
        builder.HasKey(e => new { e.TeamId, e.UserId });

        builder.HasMany(e => e.Roles)
            .WithMany();
    }
}