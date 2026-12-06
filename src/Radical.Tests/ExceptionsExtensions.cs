using MessagePack;
using System;
using System.IO;

namespace Radical.Tests;

public static class ExceptionsExtensions
{
    // Some exceptions (e.g. MissingContractAttributeException) expose a System.Type
    // property, which MessagePack v4 refuses to serialize unless explicitly opted in.
    // TypeFormatterFactory is obsolete as a warning for untrusted data; test data is trusted.
#pragma warning disable CS0618
    static readonly MessagePackSerializerOptions ContractlessOptions =
        new(new MessagePackFormatterResolver(
            MessagePackFormatterFactory.Combine(
                new TypeFormatterFactory(),
                MessagePackFormatterFactory.Default.WithContractless())));
#pragma warning restore CS0618

    public static T SerializeAndDeserialize<T>(this T source) where T: Exception
    {
        var bytes = MessagePackSerializer.Serialize(source, ContractlessOptions);
        using MemoryStream ms = new(bytes);
            
        var ex = MessagePackSerializer.Deserialize<T>(ms, ContractlessOptions);
        return ex;
    }
}