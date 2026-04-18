using MediatR;

namespace Phoenix.Core.Domain.Incidents.Events;

public record IncidentCreatedDomainEvent(Incident Incident) : INotification;