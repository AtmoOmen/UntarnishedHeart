using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration;

public sealed class ConditionCollectionJSONConverter : JsonConverter<ConditionCollection>
{
    public override ConditionCollection? Read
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

        var migrated = ConditionCollectionJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated, options);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        ConditionCollection   value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value, options).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        ConditionCollection   value,
        JsonSerializerOptions options
    ) =>
        new()
        {
            ["Version"]         = ConditionCollectionJSONMigrator.CurrentJSONVersion,
            ["Conditions"]      = JsonSerializer.SerializeToNode(value.Conditions, options),
            ["RelationType"]    = value.RelationType.ToString(),
            ["ExecuteType"]     = value.ExecuteType.ToString(),
            ["MinExecuteCount"] = value.MinExecuteCount,
            ["MaxExecuteCount"] = value.MaxExecuteCount,
            ["IntervalMs"]      = value.IntervalMs,
            ["Negate"]          = value.Negate
        };

    internal static ConditionCollection DeserializeCurrent
    (
        JsonObject            jsonObject,
        JsonSerializerOptions options
    ) =>
        new()
        {
            Conditions      = JsonNodeHelper.ReadObject(jsonObject["Conditions"], options, new List<ConditionBase>()),
            RelationType    = JsonNodeHelper.ReadEnum(jsonObject["RelationType"], ConditionRelationType.And),
            ExecuteType     = JsonNodeHelper.ReadEnum(jsonObject["ExecuteType"],  ConditionExecuteType.Wait),
            MinExecuteCount = (int)JsonNodeHelper.ReadUInt(jsonObject["MinExecuteCount"], 1),
            MaxExecuteCount = JsonNodeHelper.ReadInt(jsonObject["MaxExecuteCount"], 1),
            IntervalMs      = JsonNodeHelper.ReadInt(jsonObject["IntervalMs"]),
            Negate          = JsonNodeHelper.ReadBool(jsonObject["Negate"])
        };
}
