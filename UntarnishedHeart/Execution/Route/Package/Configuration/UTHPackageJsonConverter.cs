using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Route.Package.Configuration;

public sealed class UTHPackageJsonConverter : JsonConverter<UTHPackage>
{
    public override UTHPackage? Read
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

        var migrated = UTHPackageJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated, options);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        UTHPackage            value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value, options).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        UTHPackage            value,
        JsonSerializerOptions options
    ) =>
        new()
        {
            ["Version"]     = UTHPackageJSONMigrator.CurrentJSONVersion,
            ["RouteFile"]   = value.RouteFile,
            ["PresetFiles"] = JsonSerializer.SerializeToNode(value.PresetFiles, options)
        };

    internal static UTHPackage DeserializeCurrent
    (
        JsonObject            jsonObject,
        JsonSerializerOptions options
    ) =>
        new()
        {
            Version     = UTHPackageJSONMigrator.CurrentJSONVersion,
            RouteFile   = JsonNodeHelper.ReadString(jsonObject["RouteFile"], "route.json"),
            PresetFiles = JsonNodeHelper.ReadObject(jsonObject["PresetFiles"], options, new List<string>())
        };
}
