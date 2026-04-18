using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Units.Exceptions;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.Commands;

public record AddMetricToUnitCommand(Guid UnitId, Guid MetricId, int InfluenceLevel) : IRequest;

internal class AddMetricToUnitCommandHandler(IApplicationDbContext context) : IRequestHandler<AddMetricToUnitCommand>
{
    public async Task Handle(AddMetricToUnitCommand request, CancellationToken cancellationToken)
    {
        var unit = await context.Units.FirstOrDefaultAsync(e => e.Id == request.UnitId, cancellationToken);
        if (unit is null)
            throw new UnitNotFoundException("Unit not found while adding metric to unit");
        
        var unitMetric = UnitMetric.Create(request.UnitId, request.MetricId, request.InfluenceLevel);
        unit.AddMetric(unitMetric);
        
        await context.SaveChangesAsync(cancellationToken);
    }
}
