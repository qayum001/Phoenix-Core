using System.Text.Json;
using Confluent.Kafka;

namespace Phoenix.Core.MessageBroker.Serializers;

public class JsonAsyncSerializer<T> : IAsyncSerializer<T>
{
    private readonly JsonSerializerOptions _options = new();
    
    public Task<byte[]> SerializeAsync(T data, SerializationContext context)
    {
        return Task.FromResult(JsonSerializer.SerializeToUtf8Bytes(data, _options));
    }
}