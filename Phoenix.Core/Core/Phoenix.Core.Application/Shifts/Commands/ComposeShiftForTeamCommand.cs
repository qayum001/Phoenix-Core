using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Domain.Shifts;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Shifts.Commands;

public class ComposeShiftForTeamCommand : IRequest;

internal class ComposeShiftForTeamCommandHandler(IApplicationDbContext context) : IRequestHandler<ComposeShiftForTeamCommand>
{
    public async Task Handle(ComposeShiftForTeamCommand request, CancellationToken cancellationToken)
    {
        var teams = await context.Teams.ToListAsync(cancellationToken);

        foreach (var team in teams.Where(team => team.OnDutyMembers.Count != 0))
        {
            var teamDuties = await context.Shifts
                .Where(e => e.Team.Id == team.Id)
                .ToListAsync(cancellationToken);
            
            switch (team.ShiftComposingType)
            {
                case ShiftComposingType.AllDay:
                    var newShifts = ComposeFullDayDuties(team, teamDuties);
                    if (newShifts.Count != 0)
                        await context.Shifts.AddRangeAsync(newShifts, cancellationToken);
                    break;
                case ShiftComposingType.Unspecified:
                case ShiftComposingType.WorkingHours:
                    continue;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static List<Shift> ComposeFullDayDuties(Team team, List<Shift> teamDuties)
    {
        const int minUsersCountToComposeShifts = 3;
        if (team.OnDutyMembers.Count < minUsersCountToComposeShifts)
            return [];

        const int shiftSetupTimeInHours = 14; // 14:00 
        const int shiftDurationInHours = 48;
        const int dutyCoverageInDays = 14;

        var coverageDate = DateTime.Today.AddDays(dutyCoverageInDays);
        var hoursToCover = coverageDate.Subtract(DateTime.Today).TotalHours;
        var dutiesToAdd = Math.Ceiling(hoursToCover / shiftDurationInHours);

        if (teamDuties.Count == 0)
        {
            var currentLastAddedShiftDate = DateTime.UtcNow;
            while (!IsPeriodCoveredWithShifts(teamDuties, coverageDate))
            {
                var primaryShifts = ComposePrimaryShifts(team, currentLastAddedShiftDate, shiftDurationInHours,
                    team.OnDutyMembers.Select(e => e.User).ToList());
                teamDuties.AddRange(primaryShifts);

                currentLastAddedShiftDate = teamDuties.MaxBy(e => e.EndDateTime)!.EndDateTime;
            }

            teamDuties
                .AddRange(ComposeSecondaryShiftsByPrimaries(teamDuties, team, shiftSetupTimeInHours, shiftDurationInHours));
            return teamDuties;
        }

        var newDuties = new List<Shift>();

        var newOnDutyMembers = team.OnDutyMembers.Where(m => teamDuties.All(s => s.User.Id != m.UserId)).ToList();
        if (newOnDutyMembers.Count != 0)
        {
            var clp = teamDuties.MaxBy(e => e.EndDateTime)!.EndDateTime;
            var newShiftStartDate =
                new DateTime(clp.Year, clp.Month, clp.Day) + TimeSpan.FromHours(shiftSetupTimeInHours);

            newDuties.AddRange(ComposePrimaryShifts(team, newShiftStartDate, shiftDurationInHours,
                    newOnDutyMembers.Select(e => e.User).ToList()));
        }

        teamDuties.AddRange(newDuties);
        var users = teamDuties
            .OrderBy(e => e.EndDateTime)
            .Where(e => e.Type == DutyType.Primary)
            .Select(e => e.User).ToList();

        while (dutiesToAdd > newDuties.Count)
        {
            var clp = newDuties.MaxBy(e => e.EndDateTime)
                      ?? teamDuties.MaxBy(e => e.EndDateTime)!;

            newDuties.AddRange(ComposePrimaryShifts(team, clp.EndDateTime, shiftDurationInHours, users));
        }

        newDuties.AddRange(ComposeSecondaryShiftsByPrimaries(newDuties, team, shiftSetupTimeInHours, shiftDurationInHours));
        return newDuties;
    }

    private static bool IsPeriodCoveredWithShifts(List<Shift> shifts, DateTime coverageDate)
    {
        if (shifts.Count == 0) return false;
        var orderedShifts = shifts.MaxBy(e => e.EndDateTime);
        return coverageDate.CompareTo(orderedShifts?.EndDateTime) < 0;
    }

    private static List<Shift> ComposePrimaryShifts(Team team, DateTime clasd, int shiftDurationInHours,
        List<User> availableUsers)
    {
        return availableUsers.Select((user, index) => 
            {
                var startDate = index == 0 
                    ? clasd 
                    : clasd.AddHours(shiftDurationInHours * index);
                var endDate = startDate.AddHours(shiftDurationInHours);
                return Shift.Create(startDate, endDate, team, user, DutyType.Primary);
            }).OrderBy(e => e.StartDateTime).ToList();
    }

    private static List<Shift> ComposeSecondaryShiftsByPrimaries(List<Shift> primaryShifts, Team team,
        int shiftSetupTimeInHours, int shiftDurationInHours)
    {
        return primaryShifts.Select(shift => 
        {
            var startDate = new DateTime(shift.EndDateTime.Year, shift.EndDateTime.Month, shift.EndDateTime.Day)
                            + TimeSpan.FromHours(shiftSetupTimeInHours);
            var endDate = startDate.AddHours(shiftDurationInHours);
            return Shift.Create(startDate, endDate, team, shift.User, DutyType.Secondary);
        }).ToList();
    }
}