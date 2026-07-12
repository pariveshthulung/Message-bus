namespace Shared.RabbitMQ.Abstractions;

public interface IMessageSerializer
{
    byte[] Serialize<T>(T message);
    T Deserialize<T>(ReadOnlyMemory<byte> body);
}
