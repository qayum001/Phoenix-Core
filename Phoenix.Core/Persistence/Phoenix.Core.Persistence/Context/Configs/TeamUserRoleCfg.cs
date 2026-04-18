using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Persistence.Context.Configs;

public class TeamUserRoleCfg : IEntityTypeConfiguration<TeamUserRole>
{
    public void Configure(EntityTypeBuilder<TeamUserRole> builder)
    {
        builder.ToTable("team_user_role");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.RoleName)
            .HasConversion(e => e.Value, e => new(e));
    }
}