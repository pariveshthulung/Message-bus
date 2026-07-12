using System.Text.Json;
using Shared.RabbitMQ.Abstractions;

namespace Shared.RabbitMQ.Serialization;

public sealed class JsonMessageSerializer : IMessageSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public byte[] Serialize<T>(T message)
    {
        return JsonSerializer.SerializeToUtf8Bytes(message, Options);
    }

    public T Deserialize<T>(ReadOnlyMemory<byte> body)
    {
        return JsonSerializer.Deserialize<T>(body.Span, Options)!
            ?? throw new InvalidOperationException("Unable to deserialize message.");
    }
}
