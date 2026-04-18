using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Releases;

namespace Phoenix.Core.Persistence.Context.Configs;

public class ReleaseApproverCfg : IEntityTypeConfiguration<ReleaseApprover>
{
    public void Configure(EntityTypeBuilder<ReleaseApprover> builder)
    {
        builder.ToTable("release_approvers");
        builder.HasKey(e => new { e.ReleaseId, e.UserId });
    }
}