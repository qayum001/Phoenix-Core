using MediatR;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.Commands;

public record CreateUnitSeverityCommand(string Name, string Description, double Coefficient) : IRequest<UnitSeverityDto>;

internal class CreateUnitSeverityCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateUnitSeverityCommand, UnitSeverityDto>
{
    public async Task<UnitSeverityDto> Handle(CreateUnitSeverityCommand request, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var severity = new UnitSeverity(id, request.Name, request.Description, request.Coefficient);
        
        await context.UnitSeverities.AddAsync(severity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return new(severity);
    }
}