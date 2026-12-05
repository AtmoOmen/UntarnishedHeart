using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.ExecuteAction;
using UntarnishedHeart.Execution.Preset.Configuration;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset;

public sealed class PresetStepJsonConverter : JsonConverter<PresetStep>
{
    public override PresetStep? Read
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

        var migrated = PresetStepJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated, options);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        PresetStep            value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value, options).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        PresetStep            value,
        JsonSerializerOptions options
    ) =>
        new()
        {
            ["Version"] = PresetStepJSONMigrator.CurrentJSONVersion,
            ["Name"]    = value.Name,
            ["Remark"]  = value.Remark,
            ["Actions"] = JsonSerializer.SerializeToNode(value.Actions, options)
        };

    internal static PresetStep DeserializeCurrent
    (
        JsonObject            jsonObject,
        JsonSerializerOptions options
    ) =>
        new()
        {
            Name    = JsonNodeHelper.ReadString(jsonObject["Name"]),
            Remark  = JsonNodeHelper.ReadString(jsonObject["Remark"]),
            Actions = JsonNodeHelper.ReadObject(jsonObject["Actions"], options, new List<ExecuteActionBase>())
        };
}
