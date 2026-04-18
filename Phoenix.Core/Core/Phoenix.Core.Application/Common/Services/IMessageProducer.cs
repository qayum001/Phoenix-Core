using Phoenix.Core.Domain.Abstractions;

namespace Phoenix.Core.Application.Common.Services;

public interface IMessageProducer
{
    Task ProduceMessageAsync<T>(T message) where T : BaseEntity;
}