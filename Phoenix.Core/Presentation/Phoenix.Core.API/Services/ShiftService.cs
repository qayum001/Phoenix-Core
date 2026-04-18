using Grpc.Core;
using MediatR;
using Phoenix.Core.Application.Common.Responses;
using Phoenix.Core.Application.Shifts.Commands;
using Phoenix.Core.Application.Shifts.DTOs;
using Phoenix.Core.Application.Shifts.Queries;
using DomainTypes = Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.API.Services;

public class ShiftService(IMediator mediator) : Phoenix.ShiftService.ShiftServiceBase
{
    public override async Task<ShiftResponse> CreateShift(CreateShiftRequest request, ServerCallContext context)
    {
        var requestDto = RequestToCreateShiftDto(request);
        var (responseStatus, message, shift) = await mediator.Send(new AddShiftCommand(requestDto));

        if (shift == null)
            throw new RpcException(new Grpc.Core.Status(StatusCode.NotFound, message));

        if (responseStatus == ResponseStatus.Failure)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, message));
        }
        
        return ShiftToResponse(shift);
    }
    
    public override async Task<Empty> DeleteShift(Id request, ServerCallContext context)
    {
        try
        {
            var id = Guid.Parse(request.Id_);
            await mediator.Send(new DeleteShiftCommand(id));

            return new ();
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }
    
    public override async Task<ShiftListResponse> GetTeamShifts(Id request, ServerCallContext context)
    {
        try
        {
            var id = Guid.Parse(request.Id_);
            var shifts = await mediator.Send(new GetTeamShiftsQuery(id));

            var response = new ShiftListResponse();
            response.Shifts.AddRange(shifts.Select(ShiftToResponse).ToList());

            return response;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    private static DomainTypes.DutyType GetDutyType(ShiftType duty)
    {
        return duty switch
        {
            ShiftType.Primary => DomainTypes.DutyType.Primary,
            ShiftType.Secondary => DomainTypes.DutyType.Secondary,
            ShiftType.Shadow => DomainTypes.DutyType.Shadow,
            _ => throw new ArgumentOutOfRangeException(nameof(duty), duty, null)
        };
    }
    
    private static ShiftType GetShiftType(DomainTypes.DutyType duty)
    {
        return duty switch
        {
            DomainTypes.DutyType.Primary => ShiftType.Primary,
            DomainTypes.DutyType.Secondary => ShiftType.Secondary,
            DomainTypes.DutyType.Shadow => ShiftType.Shadow,
            _ => throw new ArgumentOutOfRangeException(nameof(duty), duty, null)
        };
    }
    
    private static ShiftResponse ShiftToResponse(ShiftDto shiftDto)
    {
        return new ShiftResponse
        {
            ShiftId = new () { Id_ = shiftDto.Id.ToString() },
            UserId = new () { Id_ = shiftDto.User.Id.ToString() },
            TeamId = new () { Id_ = shiftDto.Team.Id },
            StartDate = new DateTimeOffset(shiftDto.StartTime).ToUnixTimeSeconds(),
            EndDate = new DateTimeOffset(shiftDto.EndTime).ToUnixTimeSeconds(),
            ShiftType = GetShiftType(shiftDto.DutyType),
        };
    }
    
    private static CreateShiftDto RequestToCreateShiftDto(CreateShiftRequest request)
    {
        var userId = Guid.Parse(request.UserId.Id_);
        var teamId = Guid.Parse(request.TeamId.Id_);
        var startDate = DateTimeOffset.FromUnixTimeSeconds(request.StartDate).UtcDateTime;
        var endDate = DateTimeOffset.FromUnixTimeSeconds(request.EndDate).UtcDateTime;
        var type = GetDutyType(request.ShiftType);
        return new CreateShiftDto(startDate, endDate, userId, teamId, type);
    }
}
