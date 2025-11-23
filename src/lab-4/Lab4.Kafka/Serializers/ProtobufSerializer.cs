using Confluent.Kafka;
using Google.Protobuf;

namespace Lab4.Kafka.Serializers;

public class ProtobufSerializer<T> : ISerializer<T>, IDeserializer<T> where T : IMessage<T>, new()
{
    public byte[] Serialize(T data, SerializationContext context)
    {
        return data.ToByteArray();
    }

    public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull)
            throw new ArgumentNullException(nameof(data));

        var parser = new MessageParser<T>(() => new T());

        return parser.ParseFrom(data);
    }
}