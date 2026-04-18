using MediatR;

namespace Phoenix.Core.Domain.Abstractions;

public class BaseEntity(Guid id) : IEntity, IEquatable<BaseEntity>, IDomainEventProvider
{
    private readonly List<INotification> _events = [];
    
    public Guid Id { get; } = id;
    
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public bool Equals(BaseEntity? other)
    {
        return other != null && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj switch
        {
            null => false,
            BaseEntity => obj is BaseEntity comparing && comparing.Id.Equals(Id),
            _ => false
        };
    }
    
    public IReadOnlyCollection<INotification> GetDomainEvents() => _events;
    public void AddEvent(INotification notification) => _events.Add(notification);
    public void RemoveEvent(INotification notification) => _events.Remove(notification);
    public void ClearEvents() => _events.Clear();
}