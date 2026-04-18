using Grpc.Core;
using Grpc.Net.Client;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Phoenix.Core.Api.Test.Setups;
using Phoenix.Core.Application.Units.Commands;

namespace Phoenix.Core.Api.Test.Units;

public class UnitServiceTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly GrpcChannel _channel;
    private readonly CustomWebApplicationFactory<Program> _factory;

    public UnitServiceTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        var client = factory.CreateDefaultClient(new Uri("http://localhost"));
        _channel = GrpcChannel.ForAddress(client.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = client
        });
    }

    private async Task<Id> CreateSeverityIdAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var severity = await mediator.Send(new CreateUnitSeverityCommand("Test Severity", "Test Severity", 0.5));
        return new Id { Id_ = severity.Id.ToString() };
    }

#region GetUnit
    
    [Fact]
    public async Task GetUnit_ShouldReturn_Unit()
    {
        var client = new UnitService.UnitServiceClient(_channel);
        var severityId = await CreateSeverityIdAsync();
        var request = new CreateUnitRequest
        {
            Name = "Unit A",
            Description = "Test desc",
            SeverityId = severityId,
            Type = Phoenix.UnitType.Technical,
            ConsumerType = Phoenix.UnitConsumerType.Employee,
            ParentId = new Id { Id_ = string.Empty }
        };
        
        var response = await client.CreateUnitAsync(request);
        
        var unitResponse = await client.GetUnitAsync(new Id { Id_ = response.Id });
        
        Assert.NotNull(response);
        Assert.NotNull(unitResponse);
        Assert.Equal(request.Name, unitResponse.Name);
        Assert.Equal(request.SeverityId.Id_, unitResponse.SeverityId.Id_);
        Assert.Equal(request.Type, unitResponse.Type);
    }

    [Fact]
    public async Task GetUnit_ShouldReturn_NotFoundException()
    {
        var client = new UnitService.UnitServiceClient(_channel);
        
        var ex = await Assert.ThrowsAsync<RpcException>( async () =>
            await client.GetUnitAsync(new Id { Id_ = Guid.NewGuid().ToString() }));
        
        Assert.Equal(StatusCode.NotFound, ex.StatusCode);
    }

    [Fact]
    public async Task GetUnit_ShouldReturn_InternalServerErrorException()
    {
        var client = new UnitService.UnitServiceClient(_channel);
        
        var ex = await Assert.ThrowsAsync<RpcException>( async () =>
            await client.GetUnitAsync(new Id { Id_ = "yrs ay yalb" }));
        
        Assert.Equal(StatusCode.Internal, ex.StatusCode);
    }

    [Fact]
    public async Task GetUnits_ShouldHandle_InternalServerError()
    {
        var client = new UnitService.UnitServiceClient(_channel);
        var severityId = await CreateSeverityIdAsync();
        var createRequest = new CreateUnitRequest
        {
            Name = "Unit A",
            Description = "Test desc",
            SeverityId = severityId,
            Type = Phoenix.UnitType.Technical,
            ConsumerType = Phoenix.UnitConsumerType.Employee,
            ParentId = new Id { Id_ = string.Empty }
        };

        var created = await client.CreateUnitAsync(createRequest);
        var response = await client.GetUnitsAsync(new Empty());

        Assert.NotNull(response);
        Assert.Contains(response.Units, unit => unit.Id == created.Id);
    }
#endregion

#region CreateUnit
    // Test for method CreateUnitAsync()
    // 1 - send request with valid data, should create unit in database, check it using GetUnitAsync()
    // 2 - try create unit with invalid data;
    // 3 - send request with invalid data to check validation
    
    [Fact]
    public async Task CreateUnit_ShouldReturnValidResponse_WhenDataIsValid()
    {
        var client = new UnitService.UnitServiceClient(_channel);
        var severityId = await CreateSeverityIdAsync();
        
        // Arrange
        var request = new CreateUnitRequest
        {
            Name = "Engineering",
            Description = "Handles all engineering tasks",
            SeverityId = severityId,
            Type = Phoenix.UnitType.Business,
            ConsumerType = Phoenix.UnitConsumerType.Employee,
            ParentId = new Id { Id_ = string.Empty }
        };
        
        
        
        // Act
        var response = await client.CreateUnitAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.False(string.IsNullOrWhiteSpace(response.Id));
        Assert.Equal(request.Name, response.Name);
        Assert.Equal(request.SeverityId.Id_, response.SeverityId.Id_);
        Assert.Equal(request.Type, response.Type);
    }
#endregion

#region RemoveUnit
    // Test for method DeleteUnitAsync()
    [Fact]
    public async Task RemoveUnit_ShouldRemove_UnitFromDatabase()
    {
        var client = new UnitService.UnitServiceClient(_channel);
        var severityId = await CreateSeverityIdAsync();
        var request = new CreateUnitRequest
        {
            Name = "Unit A",
            Description = "Test desc",
            SeverityId = severityId,
            Type = Phoenix.UnitType.Technical,
            ConsumerType = Phoenix.UnitConsumerType.Employee,
            ParentId = new Id { Id_ = string.Empty }
        };
        
        var response = await client.CreateUnitAsync(request);
        
        var unitResponse = await client.GetUnitAsync(new Id { Id_ = response.Id });
        
        await client.DeleteUnitAsync(new Id { Id_ = response.Id });
        
        var ex = await Assert.ThrowsAsync<RpcException>( async () =>
            await client.GetUnitAsync(new Id { Id_ = response.Id }));
        
        Assert.NotNull(response);
        Assert.NotNull(unitResponse);
        Assert.Equal(StatusCode.NotFound, ex.StatusCode);
    }
#endregion
}
