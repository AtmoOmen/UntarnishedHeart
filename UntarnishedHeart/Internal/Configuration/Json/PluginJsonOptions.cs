using System.Text.Json;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;

namespace UntarnishedHeart.Internal.Configuration.Json;

internal static class PluginJsonOptions
{
    internal static JsonSerializerOptions Compact { get; } = Create(false);

    internal static JsonSerializerOptions Indented { get; } = Create(true);

    private static JsonSerializerOptions Create
    (
        bool indented
    )
    {
        var options = new JsonSerializerOptions
        (
            indented ?
                JsonSerializerOptions.GetSharedIndented() :
                JsonSerializerOptions.GetShared()
        );

        options.Converters.Add(new JsonStringEnumConverter());
        options.Converters.Add(new ConditionJSONConverter());
        options.Converters.Add(new ExecuteActionJSONConverter());

        return options;
    }
}
