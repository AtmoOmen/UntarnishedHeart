using System.Text.Json;
using System.Text.Json.Nodes;

namespace UntarnishedHeart.Internal.Configuration.Json;

internal static class JsonNodeHelper
{
    internal static bool IsNull
    (
        JsonNode? node
    ) =>
        node is null || node.GetValueKind() == JsonValueKind.Null;

    internal static bool ReadBool
    (
        JsonNode? node,
        bool      fallback = false
    )
    {
        if (IsNull(node) || node is not JsonValue value)
            return fallback;

        if (value.TryGetValue<bool>(out var boolValue))
            return boolValue;

        if (value.TryGetValue<int>(out var intValue))
            return intValue != 0;

        if (value.TryGetValue<long>(out var longValue))
            return longValue != 0;

        if (value.TryGetValue<string>(out var stringValue) && bool.TryParse(stringValue, out var parsed))
            return parsed;

        return fallback;
    }

    internal static int ReadInt
    (
        JsonNode? node,
        int       fallback = 0
    )
    {
        if (IsNull(node) || node is not JsonValue value)
            return fallback;

        if (value.TryGetValue<int>(out var intValue))
            return intValue;

        if (value.TryGetValue<long>(out var longValue))
            return (int)longValue;

        if (value.TryGetValue<float>(out var floatValue))
            return (int)floatValue;

        if (value.TryGetValue<double>(out var doubleValue))
            return (int)doubleValue;

        if (value.TryGetValue<string>(out var stringValue) && int.TryParse(stringValue, out var parsed))
            return parsed;

        return fallback;
    }

    internal static uint ReadUInt
    (
        JsonNode? node,
        uint      fallback = 0
    )
    {
        if (IsNull(node) || node is not JsonValue value)
            return fallback;

        if (value.TryGetValue<uint>(out var uintValue))
            return uintValue;

        if (value.TryGetValue<ulong>(out var ulongValue))
            return (uint)ulongValue;

        if (value.TryGetValue<int>(out var intValue))
            return (uint)Math.Max(0, intValue);

        if (value.TryGetValue<long>(out var longValue))
            return (uint)Math.Max(0L, longValue);

        if (value.TryGetValue<string>(out var stringValue) && uint.TryParse(stringValue, out var parsed))
            return parsed;

        return (uint)MathF.Max(0f, ReadFloat(node, fallback));
    }

    internal static float ReadFloat
    (
        JsonNode? node,
        float     fallback = 0f
    )
    {
        if (IsNull(node) || node is not JsonValue value)
            return fallback;

        if (value.TryGetValue<float>(out var floatValue))
            return floatValue;

        if (value.TryGetValue<double>(out var doubleValue))
            return (float)doubleValue;

        if (value.TryGetValue<int>(out var intValue))
            return intValue;

        if (value.TryGetValue<long>(out var longValue))
            return longValue;

        if (value.TryGetValue<string>(out var stringValue) && float.TryParse(stringValue, out var parsed))
            return parsed;

        return fallback;
    }

    internal static string ReadString
    (
        JsonNode? node,
        string    fallback = ""
    )
    {
        if (IsNull(node) || node is not JsonValue value)
            return fallback;

        if (value.TryGetValue<string>(out var stringValue))
            return stringValue;

        return node.GetValueKind() is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False ?
                   node.ToString() :
                   fallback;
    }

    internal static T ReadObject<T>
    (
        JsonNode?             node,
        JsonSerializerOptions options,
        T                     fallback
    ) =>
        IsNull(node) ?
            fallback :
            node!.Deserialize<T>(options) ?? fallback;

    internal static TEnum ReadEnum<TEnum>
    (
        JsonNode? node,
        TEnum     fallback
    )
        where TEnum : struct, Enum
    {
        if (IsNull(node))
            return fallback;

        switch (node!.GetValueKind())
        {
            case JsonValueKind.Number:
            {
                try
                {
                    var raw            = ReadInt(node);
                    var enumType       = typeof(TEnum);
                    var underlyingType = Enum.GetUnderlyingType(enumType);
                    var converted      = Convert.ChangeType(raw, underlyingType);

                    if (Enum.IsDefined(enumType, converted))
                        return (TEnum)Enum.ToObject(enumType, converted);
                }
                catch (Exception)
                {
                    return fallback;
                }

                return fallback;
            }

            case JsonValueKind.String or JsonValueKind.True or JsonValueKind.False:
            {
                var text = ReadString(node);

                return Enum.TryParse<TEnum>(text, true, out var value) ?
                           value :
                           fallback;
            }

            default:
                return fallback;
        }
    }
}
