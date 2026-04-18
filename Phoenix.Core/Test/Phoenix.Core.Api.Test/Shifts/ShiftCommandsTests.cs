using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Phoenix.Core.Api.Test.Setups;
using Phoenix.Core.Application.Common.Responses;
using Phoenix.Core.Application.Shifts.Commands;
using Phoenix.Core.Application.Shifts.DTOs;
using Phoenix.Core.Application.Shifts.Queries;
using Phoenix.Core.Application.Teams.Commands;
using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Application.Users.Commands;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Domain.Shifts;
using Phoenix.Core.Persistence.Context;
namespace Phoenix.Core.Api.Test.Shifts;

public class ShiftCommandsTests(CustomWebApplicationFactory<Program> factory)
    : IClassFixture<CustomWebApplicationFactory<Program>>
{
    
    [Fact]
    public async Task AddShiftCommand_AddsNewShiftForUser_ShouldAddNewShift()
    {
        // Env
        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetService<IMediator>() ?? throw new NullReferenceException("Mediator is null");
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        
        // Arrange
        var teamDto = await mediator.Send(new CreateTeamCommand(new CreateTeamDto("Team 1", Phoenix.Core.Domain.Users.TeamType.Other)));
        var teamId = Guid.Parse(teamDto.Id);

        var userCreationDto =
            new CreateUserDto("asd", "asda", "asd1@email.com", "adsas1", "asdadasd", "asd", "+13413143434");
        
        var user = await mediator.Send(new CreateUserCommand(userCreationDto));
        
        await mediator.Send(new AddMemberCommand(teamId, user.Id, []));
        await mediator.Send(new MakeMemberAvailableForDutyCommand(teamId, user.Id));
        
        
        var startDate = DateTime.Today.AddDays(1);
        var endDate = DateTime.Today.AddDays(2);
        
        var createShiftDto = new CreateShiftDto(startDate, endDate, user.Id, teamId, DutyType.Primary);
        
        // Act
        var createShiftResponse = await mediator.Send(new AddShiftCommand(createShiftDto));
        var teamShifts = await mediator.Send(new GetTeamShiftsQuery(teamId));
        
        // Alert
        if (createShiftResponse.ResponseStatus == ResponseStatus.Failure)
            Assert.Fail(createShiftResponse.Message);
        
        Assert.NotNull(createShiftResponse.Value);
        Assert.Contains(teamShifts, p => p.Id == createShiftResponse.Value.Id);
        
        // Clean up
        await transaction.RollbackAsync();
    }
    
    [Fact]
    public async Task ComposeShiftForTeamCommand_ShouldComposeForTeamWithEmptyDutySchedule()
    {
        // Env
        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetService<IMediator>() ?? throw new NullReferenceException("Mediator is null");
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        
        // Arrange
        var teamDto = await mediator.Send(new CreateTeamCommand(new CreateTeamDto("Team 1", Phoenix.Core.Domain.Users.TeamType.Other)));
        var teamId = Guid.Parse(teamDto.Id);
        
        var userCreationDtos = new List<CreateUserDto>
        {
            new ("asd", "asda", "asd1@email.com", "adsas1", "asdadasd", "asd", "+13413143434"),
            new ("asd", "asda", "asd2@email.com", "adsas2", "asdadasd", "asd", "+13413143434"),
            new ("asd", "asda", "asd3@email.com", "adsas3", "asdadasd", "asd", "+13413143434"),
        };
        
        var usersIds = new List<Guid>();
        foreach (var userCreateCreationDto in userCreationDtos)
        {
            var newUser = await mediator.Send(new CreateUserCommand(userCreateCreationDto));
            usersIds.Add(newUser.Id);
            await mediator.Send(new AddMemberCommand(teamId, newUser.Id, []));
            await mediator.Send(new MakeMemberAvailableForDutyCommand(teamId, newUser.Id));
        }
        
        // Act
        await mediator.Send(new ComposeShiftForTeamCommand());
        
        var shifts = await dbContext.Shifts
            .Where(e => e.Team.Id == teamId)
            .Include(shift => shift.User)
            .ToListAsync(); 
        
        var primaries = shifts.Where(e => e.Type == DutyType.Primary).ToList();
        var secondaries = shifts.Where(e => e.Type == DutyType.Secondary).ToList();
        
        // Alert
        Assert.NotEmpty(shifts);
        Assert.InRange(secondaries.Count, primaries.Count, int.MaxValue);
        
        // Пока что дни на которые должны составляться дежурства заданы в коде.
        // Дежурства составляются на 14 дней вперёд от момента запроса.
        // Получаем 7 - 9 Primary дежурств
        Assert.InRange(primaries.Count, 7, 9); 

        // тут проверка на корректность составленного расписания дежурств для каждого участника команды
        foreach (var userAllShifts 
                 in usersIds
                     .Select(userId => shifts.Where(e => e.User.Id == userId && e.Type == DutyType.Primary)
                     .OrderBy(e => e.StartDateTime).ToList()))
        {
            for (var i = 1; i < userAllShifts.Count; i++)
            {
                var freeDays = userAllShifts[i].StartDateTime - userAllShifts[i - 1].EndDateTime;
                const int minimalGap = 4; // после каждого primary дежурства идёт 2 для secondary дежурства и после ещё 2 дня без дежурства => 4
                Assert.True(freeDays.Days >= minimalGap, 
                    $"User has back-to-back shifts with only {freeDays.Days} days off (min gap: {minimalGap} days).");
            }
        }
        
        // Clean up
        await transaction.RollbackAsync();
    }
    
    [Fact]
    public async Task ComposeShiftForTeamCommand_ShouldComposeShiftForTeamWithShifts()
    {
        // Env
        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetService<IMediator>() ?? throw new NullReferenceException("Mediator is null");
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        
        // Arrange
        var teamDto = await mediator.Send(new CreateTeamCommand(new CreateTeamDto("Team 1", Phoenix.Core.Domain.Users.TeamType.Other)));
        var teamId = Guid.Parse(teamDto.Id);
        
        var userCreationDtos = new List<CreateUserDto>
        {
            new ("asd", "asda", "asd1@email.com", "adsas1", "asdadasd", "asd", "+13413143434"),
            new ("asd", "asda", "asd2@email.com", "adsas2", "asdadasd", "asd", "+13413143434"),
            new ("asd", "asda", "asd3@email.com", "adsas3", "asdadasd", "asd", "+13413143434"),
        };
        
        var usersIds = new List<Guid>();
        foreach (var userCreateCreationDto in userCreationDtos)
        {
            var newUser = await mediator.Send(new CreateUserCommand(userCreateCreationDto));
            usersIds.Add(newUser.Id);
            await mediator.Send(new AddMemberCommand(teamId, newUser.Id, []));
            await mediator.Send(new MakeMemberAvailableForDutyCommand(teamId, newUser.Id));
            
            var startDate = DateTime.Today.AddDays(usersIds.Count + 1);
            var endDate = DateTime.Today.AddDays(usersIds.Count + 2);
            
            var createShiftDto = new CreateShiftDto(startDate, endDate, newUser.Id, teamId, DutyType.Primary);
            await mediator.Send(new AddShiftCommand(createShiftDto));
        }
        
        var teamShiftsBeforeComposing = await dbContext.Shifts
            .Where(e => e.Team.Id == teamId)
            .Include(x => x.User)
            .ToListAsync();
        
        var teamPrimaryShiftsBeforeComposingCount = teamShiftsBeforeComposing.Count(e => e.Type == DutyType.Primary);
        
        // Act
        await mediator.Send(new ComposeShiftForTeamCommand());
        
        var shifts = await dbContext.Shifts
            .Where(e => e.Team.Id == teamId)
            .Include(shift => shift.User)
            .ToListAsync();
        
        shifts.RemoveAll(e => teamShiftsBeforeComposing.Contains(e));
        var primaries = shifts.Where(e => e.Type == DutyType.Primary).ToList();
        var secondaries = shifts.Where(e => e.Type == DutyType.Secondary).ToList();
        
        var lastShiftBeforeComposingEndDate = teamShiftsBeforeComposing.OrderBy(e => e.EndDateTime).Last().EndDateTime;
        var firstAutoComposedShiftStartDate = shifts.OrderBy(e => e.StartDateTime).First().StartDateTime;
        
        // Alert
        Assert.NotEmpty(shifts);
        Assert.True(secondaries.Count >= primaries.Count - teamPrimaryShiftsBeforeComposingCount,
            $"Secondaries count is less than {primaries.Count} by {teamPrimaryShiftsBeforeComposingCount} because manually created shifts does not get Secondary shifts");
        
        // Пока что дни на которые должны составляться дежурства заданы в коде.
        // Дежурства составляются на 14 дней вперёд от момента запроса.
        // Получаем 7 - 9 Primary дежурств
        Assert.InRange(primaries.Count, 7, 9); 
        
        // тут проверка на корректность составленного расписания дежурств для каждого участника команды
        foreach (var userAllShifts 
                 in usersIds 
                     .Select(userId => shifts.Where(e => e.User.Id == userId && e.Type == DutyType.Primary)
                         .OrderBy(e => e.StartDateTime).ToList()))
        {
            for (var i = 1; i < userAllShifts.Count; i++)
            {
                var freeDays = userAllShifts[i].StartDateTime - userAllShifts[i - 1].EndDateTime;
                const int minimalGap = 4;
                Assert.True(freeDays.Days >= minimalGap, 
                    $"User has back-to-back shifts with only {freeDays.Days} days off (min gap: {minimalGap} days).");
            }
        }
        
        Assert.True(firstAutoComposedShiftStartDate - lastShiftBeforeComposingEndDate <= TimeSpan.FromDays(1),
            "Too long gap between last shift before composing and first new composed shift");
        
        // Clean up
        await transaction.RollbackAsync();
    }
}
