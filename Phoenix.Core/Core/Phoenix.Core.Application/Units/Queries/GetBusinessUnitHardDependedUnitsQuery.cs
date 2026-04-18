using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Units.DTOs;

namespace Phoenix.Core.Application.Units.Queries;

public record GetBusinessUnitHardDependedUnitsQuery(Guid Id) : IRequest<List<UnitDto>>;

internal class GetBusinessUnitHardDependedUnitsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetBusinessUnitHardDependedUnitsQuery, List<UnitDto>>
{
    public async Task<List<UnitDto>> Handle(GetBusinessUnitHardDependedUnitsQuery request, CancellationToken cancellationToken)
    {
        var dependedOnUnitsIds = await context.UnitDependencies
            .Where(e => e.DependedUnitId == request.Id)
            .Select(e => e.DependsOnUnitId)
            .ToListAsync(cancellationToken);
        
        if (dependedOnUnitsIds.Count == 0)
            return [];
        
        var dependedOnUnits = await context.Units
            .Where(e => dependedOnUnitsIds.Contains(e.Id))
            .Select(e => new UnitDto(e)).ToListAsync(cancellationToken);

        return dependedOnUnits;
    }
}