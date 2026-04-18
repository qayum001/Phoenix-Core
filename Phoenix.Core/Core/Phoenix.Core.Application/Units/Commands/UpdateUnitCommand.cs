using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Application.Units.Exceptions;

namespace Phoenix.Core.Application.Units.Commands;

public record UpdateUnitCommand(UpdateUnitDto Dto) : IRequest<UnitDto>;

internal class UpdateUnitCommandHandler(IApplicationDbContext context) : IRequestHandler<UpdateUnitCommand, UnitDto>
{
    public async Task<UnitDto> Handle(UpdateUnitCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var unit = await context.Units.FirstOrDefaultAsync(e => e.Id == dto.UnitId, cancellationToken);
        if (unit is null)
            throw new UnitNotFoundException("Unit not found while updating");
        
        if (dto.NewName.HasValue)
            unit.UpdateName(dto.NewName.Value);
        if (dto.NewSeverityId is not null)
        {
            var newSeverity = await context.UnitSeverities.FirstOrDefaultAsync(e => e.Id == dto.NewSeverityId, cancellationToken);
            if (newSeverity is null)
                throw new NotFoundException("Unit severity not found while updating");
            unit.UpdateSeverity(newSeverity);
        }
            

        if (dto.SubUnitIds.HasValue)
        {
            var subUnits = await context.Units
                .Where(e => dto.SubUnitIds.Value.Contains(e.Id))
                .ToListAsync(cancellationToken);
            subUnits.ForEach(e => unit.AddSubUnit(e));
        }
        
        await context.SaveChangesAsync(cancellationToken);
        
        return new(unit);
    }
}