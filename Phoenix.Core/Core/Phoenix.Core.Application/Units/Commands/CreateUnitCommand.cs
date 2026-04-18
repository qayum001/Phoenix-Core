using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Domain.Units;
using Unit = Phoenix.Core.Domain.Units.Unit;

namespace Phoenix.Core.Application.Units.Commands;

public record CreateUnitCommand(CreateUnitDto Dto) : IRequest<UnitDto>;

internal class CreateUnitCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateUnitCommand, UnitDto>
{
    public async Task<UnitDto> Handle(CreateUnitCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        Unit? parentUnit = null;
        
        if (dto.ParentId.HasValue) 
            parentUnit = await context.Units.FirstOrDefaultAsync(e => e.Id == dto.ParentId.Value, cancellationToken);
        
        var unitId = Guid.NewGuid();
        var dependencies = dto.DependedOnUnits
            .Select(d => new UnitDependence(unitId, d.DependedById, d.DependencyType)).ToList(); 
        
        var severity = await context.UnitSeverities.FirstOrDefaultAsync(e => e.Id == dto.SeverityId, cancellationToken);
        if (severity is null)
            throw new NotFoundException("Unit severity not found while creating unit");
        
        var unit = Unit.Create(unitId, dto.Name, dto.Description, severity,
            dto.UnitConsumerType, dto.Type, parentUnit, dependencies);
        
        await context.Units.AddAsync(unit, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return new(unit);
    }
}