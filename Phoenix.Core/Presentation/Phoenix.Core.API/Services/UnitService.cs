using Grpc.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.DTOs;
using Phoenix.Core.Application.Units.Commands;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Application.Units.Exceptions;
using Phoenix.Core.Application.Units.Queries;
using DomainTypes = Phoenix.Core.Domain.Units;

namespace Phoenix.Core.API.Services;

public class UnitService(IMediator mediator, IApplicationDbContext dbContext) : Phoenix.UnitService.UnitServiceBase
{
    public override async Task<UnitResponse> GetUnit(Id request, ServerCallContext context)
    {
        try
        {
            var id = Guid.Parse(request.Id_);
            var unit = await mediator.Send(new GetUnitQuery(id));
        
            return ConvertToUnitResponse(unit);
        }
        catch (UnitNotFoundException)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.NotFound, "Not Found"));
        }
        catch (Exception)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, "An unexpected error occurred."));
        }
    }
    
    public override async Task<UnitsResponse> GetUnits(Empty request, ServerCallContext context)
    {
        try
        {
            var units = await mediator.Send(new GetUnitsQuery());
            var response = new UnitsResponse();
            response.Units.Add(units.Select(ConvertToUnitResponse).ToList());
        
            return response;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<UnitResponse> CreateUnit(CreateUnitRequest request, ServerCallContext context)
    {
        try
        {
            var parentId = request.ParentId is null
                ? (Guid?)null
                : Guid.TryParse(request.ParentId.Id_, out var idResult) ? idResult : Guid.Empty;
            var severityId = await ResolveSeverityIdAsync(request.Severity, context.CancellationToken);
            
            var dto = new CreateUnitDto(request.Name, request.Description, severityId,
                MapUnitType(request.Type), parentId, DomainTypes.UnitConsumerType.Customer, []);

            var unit = await mediator.Send(new CreateUnitCommand(dto));

            return ConvertToUnitResponse(unit);
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<UnitResponse> UpdateUnit(UpdateUnitRequest request, ServerCallContext context)
    {
        try
        {
            var id = Guid.TryParse(request.Id?.Id_, out var idResult) ? idResult : Guid.Empty;
            var subUnitsUpdate = new UpdateValue<List<Guid>>(
                request.SubUnitsIds
                    .Select(e => Guid.TryParse(e.Id_, out var iGuid) ? iGuid : Guid.Empty)
                    .ToList(),
                request.SubUnitsIds.Count > 0);
            Guid? newSeverityId = request.HasSeverity
                ? await ResolveSeverityIdAsync(request.Severity, context.CancellationToken)
                : null;
        
            var dto = new UpdateUnitDto(id,
                new(request.Name?.Value ?? string.Empty, request.Name?.HasNewValue ?? false),
                newSeverityId,
                subUnitsUpdate);
        
            var unit = await mediator.Send(new UpdateUnitCommand(dto));
        
            return ConvertToUnitResponse(unit);
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<Empty> DeleteUnit(Id request, ServerCallContext context)
    {
        try
        {
            var id = Guid.TryParse(request.Id_, out var idResult) ? idResult : Guid.Empty;
            await mediator.Send(new DeleteUnitCommand(id));
        
            return new();
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<Empty> AddMetricToUnit(AddMetricToUnitRequest request, ServerCallContext context)
    {
        try
        {
            var unitId = Guid.TryParse(request.UnitId?.Id_, out var uId) ? uId : Guid.Empty;
            var metricId = Guid.TryParse(request.MetricId?.Id_, out var mId) ? mId : Guid.Empty;
        
            var command = new AddMetricToUnitCommand(unitId, metricId, request.InfluenceLevel);
            await mediator.Send(command);
        
            return new();
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<UnitResponse> AddTeamToUnit(AddTeamRequest request, ServerCallContext context)
    {
        try
        {
            var unitId = Guid.TryParse(request.UnitId?.Id_, out var uId) ? uId : Guid.Empty;
            var teamId = Guid.TryParse(request.TeamId?.Id_, out var tId) ? tId : Guid.Empty;
        
            var command = new AddTeamToUnitCommand(unitId, teamId);
            var unit = await mediator.Send(command);
        
            return ConvertToUnitResponse(unit);
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }
    
    private static UnitResponse ConvertToUnitResponse(UnitDto unit)
    {
        var response = new UnitResponse
        {
            Id = new Id { Id_ = unit.Id.ToString() },
            Name = unit.Name,
            Severity = unit.Severity.Coefficient,
            Type = MapUnitType(unit.Type),
        };
        
        response.SubUnitsIds.Add(unit.SubUnitsIds.Select(e => new Id { Id_ = e }));
        response.Teams.Add(unit.Teams.Select(e => new TeamResponse()
        {
            Id = new Id { Id_ = e.Id },
            Name = e.Name,
            Level = e.Level,
            Type = MapTeamType(e.Type),
        }));
        
        return response;
    }

    private static DomainTypes.UnitType MapUnitType(string unitType)
    {
        return unitType.Trim().ToLowerInvariant() switch
        {
            "technical" => DomainTypes.UnitType.Technical,
            "business" => DomainTypes.UnitType.Business,
            _ => DomainTypes.UnitType.Business
        };
    }

    private static string MapUnitType(DomainTypes.UnitType unitType)
    {
        return unitType switch
        {
            DomainTypes.UnitType.Technical => "Technical",
            DomainTypes.UnitType.Business => "Business",
            _ => "Business"
        };
    }

    private static string MapTeamType(Phoenix.Core.Domain.Users.TeamType teamType)
    {
        return teamType switch
        {
            Domain.Users.TeamType.SRE => "Sre",
            Domain.Users.TeamType.Support => "Support",
            Domain.Users.TeamType.Development => "Development",
            Domain.Users.TeamType.Business => "BusinessTeam",
            _ => "Other"
        };
    }

    private async Task<Guid> ResolveSeverityIdAsync(double coefficient, CancellationToken cancellationToken)
    {
        var severities = await dbContext.UnitSeverities
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var severity = severities.FirstOrDefault(e => e.Coefficient.Value == coefficient);
        if (severity is null)
            throw new RpcException(new Grpc.Core.Status(StatusCode.NotFound, "Unit severity not found."));

        return severity.Id;
    }
}
