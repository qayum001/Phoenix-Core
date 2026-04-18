using Grpc.Net.Client;
using Phoenix.Core.Api.Test.Setups;

namespace Phoenix.Core.Api.Test.Incidents;

public class IncidentGroupServiceTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly GrpcChannel _channel;
    private readonly CustomWebApplicationFactory<Program> _factory;
    //private readonly DbTestInitializer _dbTestInitializer = new();
    private readonly Random _random = new();
    
    public IncidentGroupServiceTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        var client = factory.CreateDefaultClient(new Uri("http://localhost"));
        _channel = GrpcChannel.ForAddress(client.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = client
        });
    }

    
}