using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Domain.Incidents;
using Phoenix.Core.Domain.Releases;
using Phoenix.Core.Domain.Shifts;
using Phoenix.Core.Domain.Units;
using Phoenix.Core.Domain.Users;
using Unit = Phoenix.Core.Domain.Units.Unit;

namespace Phoenix.Core.Persistence.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContext) : DbContext (dbContext), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TeamUser> TeamUsers => Set<TeamUser>();
    public DbSet<TeamUserRole> TeamUserRoles => Set<TeamUserRole>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<UnitSeverity> UnitSeverities => Set<UnitSeverity>();
    public DbSet<UnitDependence> UnitDependencies => Set<UnitDependence>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentImpact> IncidentImpacts => Set<IncidentImpact>();
    public DbSet<IncidentGroup> IncidentGroups => Set<IncidentGroup>();
    public DbSet<IncidentSeverity> IncidentSeverities => Set<IncidentSeverity>();
    public DbSet<IncidentImpactType> IncidentImpactTypes => Set<IncidentImpactType>();
    public DbSet<UnitMetric> UnitMetrics => Set<UnitMetric>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Release> Releases => Set<Release>();
    public DbSet<ReleaseApprover> ReleaseApprovers => Set<ReleaseApprover>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}