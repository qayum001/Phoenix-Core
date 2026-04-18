using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Shifts.DTOs;

namespace Phoenix.Core.Application.Shifts.Queries;

public record GetTeamShiftsQuery(Guid TeamId) : IRequest<List<ShiftDto>>;

internal class GetTeamShiftsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetTeamShiftsQuery, List<ShiftDto>>
{
    public async Task<List<ShiftDto>> Handle(GetTeamShiftsQuery request, CancellationToken cancellationToken)
    {
        var shifts = await context.Shifts
            .Where(e => e.Team.Id == request.TeamId)
            .Select(e => new ShiftDto(e))
            .ToListAsync(cancellationToken);
        
        return shifts;
    }
}