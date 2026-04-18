using MediatR;

namespace Phoenix.Core.Domain.Abstractions;

public class KeylessEntity : IDomainEventProvider
{
    private readonly List<INotification> _events = [];
    
    public IReadOnlyCollection<INotification> GetDomainEvents() => _events;
    public void AddEvent(INotification notification) => _events.Add(notification);
    public void RemoveEvent(INotification notification) => _events.Remove(notification);
    public void ClearEvents() => _events.Clear();
}