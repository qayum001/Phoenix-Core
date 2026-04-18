using MediatR;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Teams.Commands;

public record CreateTeamCommand(CreateTeamDto Dto) : IRequest<TeamDto>;

internal class CreateTeamCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateTeamCommand, TeamDto>
{
    public async Task<TeamDto> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var id = Guid.NewGuid();
        var team = Team.Create(id, dto.Name, dto.TeamType);

        await context.Teams.AddAsync(team, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return new(team);
    }
}