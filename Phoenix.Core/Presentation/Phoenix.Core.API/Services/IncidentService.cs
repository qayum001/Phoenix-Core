using Grpc.Core;
using MediatR;
using Phoenix.Core.API.Helpers;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Application.Incidents.Commands;
using Phoenix.Core.Application.Incidents.DTOs;
using Phoenix.Core.Application.Incidents.Queries;
using DomainTypes = Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.API.Services;

public class IncidentService(IMediator mediator) : Phoenix.IncidentService.IncidentServiceBase
{
    #region Incident Severity Endpoints

    public override async Task<IncidentSeverityResponse> CreateIncidentSeverity(CreateIncidentSeverityMessage request, ServerCallContext context)
    {
        try
        {
            var command = new CreateIncidentSeverityCommand(request.Name, request.Description, request.Coefficient);
            var incident = await mediator.Send(command);
        
            return ToSeverity(incident);
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<SeveritiesListResponse> GetAllIncidentSeverities(Empty request, ServerCallContext context)
    {
        try
        {
            var incidentSeverities = await mediator.Send(new GetAllIncidentSeveritiesQuery());
            
            var response = new SeveritiesListResponse();
            response.Severities.AddRange(incidentSeverities.Select(ToSeverity));
            
            return response;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<Empty> RemoveIncidentSeverity(Id request, ServerCallContext context)
    {
        try
        {
            var command = new RemoveIncidentSeverityCommand(Guid.Parse(request.Id_));
            await mediator.Send(command);
            return new Empty();
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<IncidentSeverityResponse> UpdateSeverity(UpdateIncidentSeverityCoefficientRequest request, ServerCallContext context)
    {
        try
        {
            var command = new UpdateIncidentSeverityCoefficientCommand(Guid.Parse(request.Id.Id_), request.Value);
            var updateSeverity = await mediator.Send(command);
            return ToSeverity(updateSeverity);
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    private static IncidentSeverityResponse ToSeverity(DomainTypes.IncidentSeverity incidentSeverity)
    {
        return new IncidentSeverityResponse
        {
            Id = new Id { Id_ = incidentSeverity.Id.ToString() },
            Name = incidentSeverity.Name.Value,
            Description = incidentSeverity.Description.Value,
            Coefficient = incidentSeverity.Coefficient.Value
        };
    }
    
    #endregion
    
    #region Incident Endpoints
    public override async Task<IncidentGroupResponse> CreateIncidentGroup(CreateIncidentGroupRequest request, ServerCallContext context)
    {
        var incidentsIds = request.IncidentsIds
            .Select(incidentId => Guid.Parse(incidentId.Id_))
            .ToList();
        
        var rootIncidentId = request.RootIncidentId is null 
            ? Guid.Empty 
            : Guid.Parse(request.RootIncidentId.Id_);
        
        var createDto = new CreateIncidentGroupDto(request.Name, incidentsIds, rootIncidentId);

        try
        {
            var resultDto = await mediator.Send(new CreateIncidentGroupCommand(createDto));
            var response = new IncidentGroupResponse()
            {
                Id = new() { Id_ = resultDto.Id.ToString() },
                Name = resultDto.Name,
                RootIncidentId = resultDto.RootIncidentDto is null 
                    ? null 
                    : new Id { Id_ = resultDto.RootIncidentDto.Id.ToString() },
            };

            response.IncidentsIds
                .AddRange(resultDto.Incidents
                    .Select(e => new Id { Id_ = e.Id.ToString() })
                    .ToList());
        
            return response;
        }
        catch (RpcException e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<IncidentResponse> CreateIncident(CreateIncidentRequest request, ServerCallContext context)
    {
        try
        {
            var reporterId = MetaData.GetIdFromContext(context);
            if (reporterId.Equals(Guid.Empty))
                throw new RpcException(new Grpc.Core.Status(StatusCode.InvalidArgument, "Invalid reporter ID"));

            var assigneeId = request.AssigneeId is not null && Guid.TryParse(request.AssigneeId.Id_, out var aId)
                ? aId
                : (Guid?)null;
            var unitId = Guid.TryParse(request.UnitId?.Id_, out var uId) ? uId : Guid.Empty;
            if (unitId == Guid.Empty)
                throw new RpcException(new Grpc.Core.Status(StatusCode.InvalidArgument, "Invalid unit ID"));

            var severityId = Guid.TryParse(request.SeverityId?.Id_, out var sId) ? sId : Guid.Empty;
            if (severityId == Guid.Empty)
                throw new RpcException(new Grpc.Core.Status(StatusCode.InvalidArgument, "Invalid severity ID"));

            var dto = new CreateIncidentDto(
                request.Title,
                request.Description,
                severityId,
                reporterId,
                assigneeId,
                unitId,
                unitId
            );

            var incidentId = await mediator.Send(new CreateIncidentCommand(dto));
            var incident = await mediator.Send(new GetIncidentQuery(incidentId));

            return IncidentToResponse(incident);
        }
        catch (NotFoundException e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.NotFound, e.Message));
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }
    
    public override async Task<IncidentResponse> GetIncident(Id request, ServerCallContext context)
    {
        try
        {
            var query = new GetIncidentQuery(Guid.Parse(request.Id_));
            var dto = await mediator.Send(query);

            return IncidentToResponse(dto);
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<IncidentListResponse> GetIncidents(Empty request, ServerCallContext context)
    {
        try
        {
            var query = new GetIncidentsQuery();
            var incidentDtos = await mediator.Send(query);

            var incidentListResponse = new IncidentListResponse();
        
            incidentListResponse.IncidentsIds.AddRange(
                incidentDtos.Select(dto => new Id { Id_ = dto.Id.ToString() }));

            return incidentListResponse;
        }
        catch (RpcException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }
    
    #endregion

    private static IncidentResponse IncidentToResponse(IncidentDto dto)
    {
        var response = new IncidentResponse
        {
            Id = new Id { Id_ = dto.Id.ToString() },
            Title = dto.Title,
            CreatedAt = ((DateTimeOffset)dto.CreatedAt).ToUnixTimeSeconds(),
            Description = dto.Description,
            SeverityId = new Id { Id_ = dto.Severity.Id.ToString() },
            ReporterId = new Id { Id_ = dto.Reporter.Id.ToString() },
            AffectedUnitId = new Id { Id_ = dto.AffectedUnit.Id },
            ErrorEmitterUnitId = new Id { Id_ = dto.RootCauseUnit.Id },
            Status = MapStatus(dto.Status),
        };

        if (dto.Assignee is not null)
            response.AssigneeId = new Id { Id_ = dto.Assignee.Id.ToString() };

        return response;
    }

    private static Phoenix.IncidentStatus MapStatus(DomainTypes.IncidentStatus status)
    {
        return status switch
        {
            DomainTypes.IncidentStatus.Pending => Phoenix.IncidentStatus.Pending,
            DomainTypes.IncidentStatus.Open => Phoenix.IncidentStatus.Open,
            DomainTypes.IncidentStatus.Resolved => Phoenix.IncidentStatus.Resolved,
            DomainTypes.IncidentStatus.Cancelled => Phoenix.IncidentStatus.Canceled,
            _ => Phoenix.IncidentStatus.Pending
        };
    }
}
