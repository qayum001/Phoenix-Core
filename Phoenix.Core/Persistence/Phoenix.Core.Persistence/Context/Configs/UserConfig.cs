using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Persistence.Context.Configs;

internal class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Email)
            .HasConversion(e => e.Value, e => new (e));
        builder.Property(e => e.Login)
            .HasConversion(e => e.Value, e => new (e));
        builder.Property(e => e.Name)
            .HasConversion(e => e.Value, e => new (e));
        builder.Property(e => e.Surname)
            .HasConversion(e => e.Value, e => new (e));
        builder.Property(e => e.Password)
            .HasConversion(e => e.Value, e => new (e));
        builder.Property(e => e.Role)
            .HasConversion(e => e.Value, e => new (e));
        builder.Property(e => e.Phone)
            .HasConversion(e => e.Value, e => new (e));
    }
}