using MediatR;

namespace Phoenix.Core.Domain.Incidents.Events;

// TODO: Need to update all groups that might be closed by this incindent closing
public class IncidentClosedDomainEvent(Incident incident) : INotification { }