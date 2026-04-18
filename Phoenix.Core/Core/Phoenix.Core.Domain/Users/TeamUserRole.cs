using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;

namespace Phoenix.Core.Domain.Users;

public class TeamUserRole : BaseEntity // done
{
    public TextValue RoleName { get; private set; }
    
    private TeamUserRole(Guid id) : base(id) { }

    public TeamUserRole(Guid id, string roleName) : this(id)
    {
        RoleName = new (roleName);
    }
}