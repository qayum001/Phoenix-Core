using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Domain.Incidents;
using Phoenix.Core.Domain.Releases;
using Phoenix.Core.Domain.Shifts;
using Phoenix.Core.Domain.Units;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Common;

public interface IApplicationDbContext
{
    public DbSet<User> Users { get; }
    public DbSet<TeamUser> TeamUsers { get; }
    public DbSet<TeamUserRole> TeamUserRoles { get; }
    public DbSet<Unit> Units { get; }
    public DbSet<UnitSeverity> UnitSeverities { get; }
    public DbSet<UnitMetric> UnitMetrics { get; }
    public DbSet<UnitDependence> UnitDependencies { get; }
    public DbSet<Incident> Incidents { get; }
    public DbSet<IncidentImpact> IncidentImpacts { get; }
    public DbSet<IncidentGroup> IncidentGroups { get; }
    public DbSet<IncidentSeverity> IncidentSeverities { get; }
    public DbSet<IncidentImpactType> IncidentImpactTypes { get; }
    public DbSet<Team> Teams { get; }
    public DbSet<Shift> Shifts { get; }
    public DbSet<Release> Releases { get; }
    public DbSet<ReleaseApprover> ReleaseApprovers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}