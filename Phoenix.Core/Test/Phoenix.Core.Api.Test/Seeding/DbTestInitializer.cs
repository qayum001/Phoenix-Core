/*using Phoenix.Core.Domain.Incidents;
using Phoenix.Core.Domain.Shifts;
using Phoenix.Core.Domain.Units;
using Phoenix.Core.Domain.Users;
using Phoenix.Core.Persistence.Context;

namespace Phoenix.Core.Api.Test.Seeding;

public class DbTestInitializer
{
    private readonly Random _random = new();
    
    /// <summary>
    /// Adds base set of data to context
    /// </summary>
    /// <param name="context"></param>
    public void Initialize(ApplicationDbContext context)
    {
        GenerateUsers(context);
        GenerateTeams(context);
        GenerateUnits(context);
        GenerateUnitMetrics(context);
        GenerateFactors(context);
        GenerateIncidents(context);
        GenerateIncidentGroups(context);
    }

    private void GenerateUsers(ApplicationDbContext context)
    {
        var usersCount = _random.Next(5, 20);

        for (var i = 0; i < usersCount; i++)
        {
            var id = Guid.NewGuid();
            var user = new User(id, $"test{i}@test.com", "password", $"login{i}",
                "name", "surname", "role", $"12312311{i}", false);
            context.Users.Add(user);
        }
        
        context.SaveChanges();
    }

    private static void GenerateTeams(ApplicationDbContext context)
    {
        var users = context.Users.ToList();
        var teams = new List<Team>();
        var len = users.Count;
        
        for (var i = 0; i < len / 2; i++)
        {
            var user = users[i];
            var id = Guid.NewGuid();
            var team = Team.Create(id, "team" + i, TeamType.Other);
            team.AddMember(user, []);
            teams.Add(team);
            users.Remove(user);
        }

        foreach (var user in users)
        {
            var id = Guid.NewGuid();
            var team = Team.Create(id, "team", TeamType.Other);
            team.AddMember(user, []);
            teams.Add(team);
        }
        
        teams.ForEach(team => team.ShiftComposingType = ShiftComposingType.AllDay);
        
        context.Teams.AddRange(teams);
        
        context.SaveChanges();
    }

    private void GenerateUnits(ApplicationDbContext context)
    {
        var unitsCount = _random.Next(5, 20);
        
        for (var i = 0; i < unitsCount; i++)
        {
            var unit = Unit.Create("unit" + i, "base", "asd", "type", null);
            context.Units.Add(unit);
        }
        
        context.SaveChanges();
    }
    
    private void GenerateUnitMetrics(ApplicationDbContext context)
    {
        var units = context.Units.ToList();
        
        units.ForEach(e =>
        {
            var metric = UnitMetric.Create(e.Id, Guid.NewGuid(), _random.Next(1, 5));
            context.UnitMetrics.Add(metric);
        });
        
        context.SaveChanges();
    }

    private static void GenerateFactors(ApplicationDbContext context)
    {
        var severity = new Factor(Guid.NewGuid(), "severity", "description",1, FactorType.Severity);
        var influenceLevel = new Factor(Guid.NewGuid(), "influenceLevel", "description",1, FactorType.InfluenceLevel);
        
        context.Factors.Add(severity);
        context.Factors.Add(influenceLevel);
        
        context.SaveChanges();
    }
    
    private void GenerateIncidents(ApplicationDbContext context)
    {
        var incidentsCount = _random.Next(5, 20);
        
        var influenceLevel = context.Factors.FirstOrDefault(e => e.Type == FactorType.InfluenceLevel)
            ?? throw new NullReferenceException();
        
        var severity = context.Factors.FirstOrDefault(e => e.Type == FactorType.Severity)
            ?? throw new NullReferenceException();
        
        var users = context.Users.ToList();
        
        var units = context.Units.ToList();
        
        for (var i = 0; i < incidentsCount; i++)
        {
            var reporter = users[_random.Next(users.Count)]; 
            var unit = units[_random.Next(units.Count)];
            
            var incident = Incident.Create("incident" + i, "description", "status", severity,
                influenceLevel, reporter, null, unit);
            
            context.Incidents.Add(incident);
        }
        
        context.SaveChanges();
    }

    private void GenerateIncidentGroups(ApplicationDbContext context)
    {
        var incidentGroupsCount = _random.Next(1, 4);
        
        var incidents = context.Incidents.ToList();
        
        for (var i = 0; i < incidentGroupsCount; i++)
        {
            var incidentsForGroup = incidents.Where(e => _random.NextDouble() > 0.5).ToList();
            
            var incidentGroup = IncidentGroup.Create(Guid.NewGuid(), "incidentGroup" + i, incidentsForGroup, null);
            context.IncidentGroups.Add(incidentGroup);
        }
        
        context.SaveChanges();
    }
}*/
