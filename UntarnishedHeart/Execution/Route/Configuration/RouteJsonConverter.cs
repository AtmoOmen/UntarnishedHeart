using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Preset;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Route.Configuration;

public sealed class RouteJsonConverter : JsonConverter<Route>
{
    public override Route? Read
    (
        ref Utf8JsonReader    reader,
        Type                  typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            return null;

        if (JsonNode.Parse(ref reader) is not JsonObject jsonObject)
            return null;

        var migrated = RouteJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated, options);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        Route                 value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value, options).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        Route                 value,
        JsonSerializerOptions options
    ) =>
        new()
        {
            ["Version"] = RouteJSONMigrator.CurrentJSONVersion,
            ["Name"]    = value.Name,
            ["Remark"]  = value.Remark,
            ["Steps"]   = JsonSerializer.SerializeToNode(value.Steps, options)
        };

    internal static Route DeserializeCurrent
    (
        JsonObject            jsonObject,
        JsonSerializerOptions options
    ) =>
        new()
        {
            Version = RouteJSONMigrator.CurrentJSONVersion,
            Name    = JsonNodeHelper.ReadString(jsonObject["Name"]),
            Remark  = JsonNodeHelper.ReadString(jsonObject["Remark"]),
            Steps   = JsonNodeHelper.ReadObject(jsonObject["Steps"], options, new List<PresetStep>())
        };
}
