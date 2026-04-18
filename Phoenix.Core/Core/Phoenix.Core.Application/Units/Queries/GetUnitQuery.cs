using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Application.Units.Exceptions;

namespace Phoenix.Core.Application.Units.Queries;

public record GetUnitQuery(Guid Id) : IRequest<UnitDto>;

internal class GetUnitQueryHandler(IApplicationDbContext context) : IRequestHandler<GetUnitQuery, UnitDto>
{
    public async Task<UnitDto> Handle(GetUnitQuery request, CancellationToken cancellationToken)
    {
        var unit = await context.Units
            .Include(e => e.Severity)
            .Include(e => e.SubUnits)
            .Include(e => e.Teams)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        
        if (unit == null)
            throw new UnitNotFoundException();
        
        return new (unit);
    }
}
