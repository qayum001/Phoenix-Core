using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Phoenix.Core.Application.Common.Services;
using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.MessageBroker.Serializers;

namespace Phoenix.Core.MessageBroker;

public class MessageProducer(IConfiguration configuration, ILogger<MessageProducer> logger, MessageMapper messageMapper) : IMessageProducer
{
    private readonly IProducer<string, object> _producer = new ProducerBuilder<string, object>(new ProducerConfig
    {
        BootstrapServers = configuration["Kafka:Host"]
    }).SetValueSerializer(new JsonAsyncSerializer<object>()).Build();
    
    public async Task ProduceMessageAsync<T>(T message) where T : BaseEntity
    {
        var topic = GetTopic(typeof(T).Name);
        if (topic is null)
            throw new NullReferenceException("Topic not found");

        var kafkaMessage = new Message<string, object>
        {
            Key = Guid.NewGuid().ToString(),
            Value =  messageMapper.ConvertToMessage(message)
        };
        
        var deliveryResult = await _producer.ProduceAsync(topic, kafkaMessage);

        logger.LogInformation("Message delivery result: {deliveryResult.Status}", deliveryResult.Status);
    }
    private string? GetTopic(string name)
    {
        return configuration["Kafka:Topics:" + name];
    }
}