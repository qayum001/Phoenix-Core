using MediatR;
using Microsoft.Extensions.Logging;

namespace Phoenix.Core.Application.Incidents.Queries;

public record TestRequest : IRequest;

internal class TestRequestHandler(ILogger<TestRequest> logger) : IRequestHandler<TestRequest>
{
    public Task Handle(TestRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Heart Beat at {DateTime.Now.ToLongTimeString()}", DateTime.Now.ToLongTimeString());
        return Task.CompletedTask;
    }
}