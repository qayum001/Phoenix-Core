using MediatR;

namespace Phoenix.Core.Domain.Abstractions;

public interface IDomainEventProvider
{
    IReadOnlyCollection<INotification> GetDomainEvents();
    public void AddEvent(INotification notification);
    public void RemoveEvent(INotification notification);
    public void ClearEvents();
}