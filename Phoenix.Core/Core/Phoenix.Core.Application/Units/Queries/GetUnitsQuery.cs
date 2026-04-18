using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Units.DTOs;

namespace Phoenix.Core.Application.Units.Queries;

public record GetUnitsQuery : IRequest<List<UnitDto>>;

internal class GetUnitsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetUnitsQuery, List<UnitDto>>
{
    public async Task<List<UnitDto>> Handle(GetUnitsQuery request, CancellationToken cancellationToken)
    {
        var units = await context.Units
            .Include(e => e.Severity)
            .Include(e => e.SubUnits)
            .Include(e => e.Teams)
            .ToListAsync(cancellationToken);
        return units.Select(e => new UnitDto(e)).ToList();
    }
}
