using System.Data.Common;
using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Phoenix.Core.Domain.Abstractions;

namespace Phoenix.Core.Persistence.Context;

public class TransactionInterceptor(IMediator mediator, ILogger logger) : IDbTransactionInterceptor 
{
    public async Task TransactionCommittedAsync(
        DbTransaction transaction,
        TransactionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context is null)
            return;
        
        var entities = context.ChangeTracker
            .Entries<IDomainEventProvider>()
            .Where(e=> e.Entity.GetDomainEvents().Count != 0)
            .Select(e => e.Entity).ToList();
        
        var events = entities.SelectMany(e => e.GetDomainEvents()).ToList();
        
        foreach (var entity in entities)
            entity.ClearEvents();
        
        foreach (var notification in events)
            await mediator.Publish(notification, cancellationToken);
        
        logger.LogInformation("Events dispatched: {events.Count}", events.Count);
    }
}