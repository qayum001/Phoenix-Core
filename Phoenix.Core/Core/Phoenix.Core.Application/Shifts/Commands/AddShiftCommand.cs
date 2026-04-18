using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Responses;
using Phoenix.Core.Application.Shifts.DTOs;
using Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.Application.Shifts.Commands;

/// <summary>
/// Add shift manually
/// </summary>
public record AddShiftCommand(CreateShiftDto Dto) : IRequest<Response<ShiftDto>>;

internal class AddShiftCommandHandler(IApplicationDbContext context) : IRequestHandler<AddShiftCommand, Response<ShiftDto>>
{
    public async Task<Response<ShiftDto>> Handle(AddShiftCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        
        if (dto.EndDate.CompareTo(DateTime.Now) < 0)
            return new (ResponseStatus.Failure,
                "End date cannot be earlier than current date");
        
        if (dto.StartDate.CompareTo(dto.EndDate) >= 0)
            return new (ResponseStatus.Failure,
                "Start date cannot be earlier than end date");
        
        var team = await context.Teams
            .FirstOrDefaultAsync(e => e.Id == dto.TeamId, cancellationToken);
        if (team == null)
            return new(ResponseStatus.Failure,
                "Team not found while create new shift");

        var teamUser = team.OnDutyMembers.FirstOrDefault(e => e.UserId == dto.UserId);
        if (teamUser == null)
            return new(ResponseStatus.Failure,
                "User not found while create new shift");

        var teamShifts = await context.Shifts
            .Where(e => e.Team.Id == dto.TeamId)
            .ToListAsync(cancellationToken);
        
        var hasCollisions = teamShifts.Any(e => e.User.Id == teamUser.UserId
                                                && CheckDateCollisions(e.StartDateTime, e.EndDateTime,
                                                    dto.StartDate, dto.EndDate));
        
        if (hasCollisions)
            return new (ResponseStatus.Failure,
                "New shift cannot be added due to Collisions with existing shifts");
        
        var shift = Shift.Create(dto.StartDate, dto.EndDate, team, teamUser.User, dto.DutyType);
        
        await context.Shifts.AddRangeAsync(shift);
        await context.SaveChangesAsync(cancellationToken);
        
        return new (ResponseStatus.Success, Value: new(shift));
    }
    
    private static bool CheckDateCollisions(DateTime left, DateTime right, DateTime start, DateTime end)
    {
        return left.Date.CompareTo(end) < 0 || right.Date.CompareTo(start) > 0;
    }
}