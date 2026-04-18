using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Phoenix.Core.Api.Test.Setups;
using Phoenix.Core.Application.Incidents.Commands;
using Phoenix.Core.Application.Incidents.DTOs;
using Phoenix.Core.Application.Units.Commands;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Application.Units.Queries;
using Phoenix.Core.Application.Users.Commands;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Persistence.Context;
using DomainTypes = Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Api.Test.Incidents;

public class IncidentTests(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
    [Fact]
    public async Task CreateIncidentOnBusinessUnit_GetAllDependedTechUnitsToPickOne_IncidentIsCreatedForBusinessUnitWithOneTechUnitAsErrorEmitter()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetService<IMediator>() ?? throw new NullReferenceException("Mediator is null");
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        
        var createUnitSeverityCommand = new CreateUnitSeverityCommand("Major", "Many fails", 0.3);
        var unitSeverity = await mediator.Send(createUnitSeverityCommand);
        
        var severityFromDb = await dbContext.UnitSeverities.FirstOrDefaultAsync(e => e.Id == unitSeverity.Id);
        Assert.NotNull(severityFromDb);

        var createUserDto = new CreateUserDto("Name", "Surname", "email@asd.com", "login",
            "password", "role", "1212121212");
        var createUnitCommand = new CreateUserCommand(createUserDto);
        var user = await mediator.Send(createUnitCommand);
        
        var createTechUnitDto = new CreateUnitDto("TechUnit", "Tech unit", unitSeverity.Id,
            DomainTypes.UnitType.Technical, null,
            DomainTypes.UnitConsumerType.Employee, []);
        var techUnit = await mediator.Send(new CreateUnitCommand(createTechUnitDto));
        
        Assert.NotNull(techUnit);
        Assert.NotNull(await dbContext.Units.FirstOrDefaultAsync(e => e.Id == techUnit.Id));

        var unitDependence = new UnitDependenceDto(techUnit.Id, DomainTypes.UnitDependencyType.Hard);
        var createBusinessUnitDto = new CreateUnitDto("BusinessUnit", "Business unit", unitSeverity.Id,
            DomainTypes.UnitType.Business, null,
            DomainTypes.UnitConsumerType.Employee, [unitDependence]);
        
        var businessUnit = await mediator.Send(new CreateUnitCommand(createBusinessUnitDto));
        Assert.NotNull(await dbContext.Units.FirstOrDefaultAsync(e => e.Id == businessUnit.Id));

        var getBusinessUnitDependsOnUnitsQuery = new GetBusinessUnitHardDependedUnitsQuery(businessUnit.Id);
        var businessUnitDependsOnUnits = await mediator.Send(getBusinessUnitDependsOnUnitsQuery);
        
        Assert.NotEmpty(businessUnitDependsOnUnits);
        Assert.Contains(businessUnitDependsOnUnits, e => e.Id == techUnit.Id);
        
        var chosenRootCauseUnit = businessUnitDependsOnUnits.FirstOrDefault(e => e.Id == techUnit.Id); 
        Assert.NotNull(chosenRootCauseUnit);

        var createIncidentSeverityCommand = new CreateIncidentSeverityCommand("Incident Severity", "Incident Severity", 0.3);
        var incidentSeverity = await mediator.Send(createIncidentSeverityCommand);
        Assert.NotNull(await dbContext.IncidentSeverities.FirstOrDefaultAsync(e => e.Id == incidentSeverity.Id));
        
        var createIncidentDto = new CreateIncidentDto("Incident On Business Unit",
            "Incident", incidentSeverity.Id, user.Id, user.Id, businessUnit.Id, chosenRootCauseUnit.Id);
        
        var incidentId = await mediator.Send(new CreateIncidentCommand(createIncidentDto));
        var incident = await dbContext.Incidents
            .Include(incident => incident.AffectedUnit)
            .Include(e => e.ErrorEmitter)
            .FirstOrDefaultAsync(e => e.Id == incidentId);
        
        Assert.NotNull(incident);
        Assert.Equal(incident.AffectedUnit.Id, businessUnit.Id);
        Assert.Equal(incident.ErrorEmitter.Id, techUnit.Id);
        
        await transaction.RollbackAsync();
    }
}
