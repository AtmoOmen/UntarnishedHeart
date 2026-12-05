using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration;

public sealed class PresetJsonConverter : JsonConverter<Preset>
{
    public override Preset? Read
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

        var migrated = PresetJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated, options);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        Preset                value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value, options).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        Preset                value,
        JsonSerializerOptions options
    ) =>
        new()
        {
            ["Version"]           = PresetJSONMigrator.CurrentJSONVersion,
            ["ID"]                = value.ID,
            ["Name"]              = value.Name,
            ["Remark"]            = value.Remark,
            ["Zone"]              = value.Zone,
            ["Steps"]             = JsonSerializer.SerializeToNode(value.Steps, options),
            ["AutoOpenTreasures"] = value.AutoOpenTreasures,
            ["DutyDelay"]         = value.DutyDelay
        };

    internal static Preset DeserializeCurrent
    (
        JsonObject            jsonObject,
        JsonSerializerOptions options
    ) =>
        new()
        {
            Version           = PresetJSONMigrator.CurrentJSONVersion,
            ID                = JsonNodeHelper.ReadString(jsonObject["ID"]),
            Name              = JsonNodeHelper.ReadString(jsonObject["Name"]),
            Remark            = JsonNodeHelper.ReadString(jsonObject["Remark"]),
            Zone              = (ushort)Math.Max(0, JsonNodeHelper.ReadInt(jsonObject["Zone"])),
            Steps             = JsonNodeHelper.ReadObject(jsonObject["Steps"], options, new List<PresetStep>()),
            AutoOpenTreasures = JsonNodeHelper.ReadBool(jsonObject["AutoOpenTreasures"]),
            DutyDelay         = JsonNodeHelper.ReadInt(jsonObject["DutyDelay"], 500)
        };
}
