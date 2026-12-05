using System.Collections.Concurrent;
using System.Text.Json;

namespace UntarnishedHeart.Internal.Configuration.Json;

internal static class PolymorphicJsonSerializerFactory
{
    public static JsonSerializerOptions GetConcreteTypeOptions<TBase>()
        where TBase : class =>
        OptionsCache.GetOrAdd(typeof(TBase), static type => Create(type));

    private static readonly ConcurrentDictionary<Type, JsonSerializerOptions> OptionsCache = [];

    private static JsonSerializerOptions Create
    (
        Type baseType
    )
    {
        var options = new JsonSerializerOptions(PluginJsonOptions.Compact);

        for (var index = options.Converters.Count - 1; index >= 0; index--)
        {
            if (options.Converters[index].CanConvert(baseType))
                options.Converters.RemoveAt(index);
        }

        return options;
    }
}
