using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration;

public sealed class ConditionJSONConverter : JsonConverter<ConditionBase>
{
    private const string TYPE_ID_PROPERTY_NAME = "TypeId";

    public override bool CanConvert
    (
        Type typeToConvert
    ) =>
        typeof(ConditionBase).IsAssignableFrom(typeToConvert);

    public override ConditionBase? Read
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

        var migrated = ConditionJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        ConditionBase         value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        ConditionBase value
    )
    {
        ArgumentNullException.ThrowIfNull(value);

        var options = PolymorphicJsonSerializerFactory.GetConcreteTypeOptions<ConditionBase>();
        var jsonObject = JsonSerializer.SerializeToNode(value, value.GetType(), options) as JsonObject ??
                         throw new InvalidOperationException($"无法序列化条件: {value.GetType().FullName}");

        jsonObject["Version"]             = ConditionJSONMigrator.CurrentJSONVersion;
        jsonObject[TYPE_ID_PROPERTY_NAME] = ConditionJsonTypeRegistry.Instance.GetTypeID(value);

        return jsonObject;
    }

    internal static JsonObject SerializeLegacyV2ToJSONObject
    (
        ConditionBase value
    )
    {
        var jsonObject = new JsonObject
        {
            ["Kind"]   = value.Kind.ToString(),
            ["Name"]   = value.Name,
            ["Remark"] = value.Remark
        };

        var options = PolymorphicJsonSerializerFactory.GetConcreteTypeOptions<ConditionBase>();

        switch (value)
        {
            case HealthCondition health:
                jsonObject["ComparisonType"] = health.ComparisonType.ToString();
                jsonObject["TargetType"]     = health.TargetType.ToString();
                jsonObject["Threshold"]      = health.Threshold;
                break;

            case StatusCondition status:
                jsonObject["ComparisonType"] = status.ComparisonType.ToString();
                jsonObject["TargetType"]     = status.TargetType.ToString();
                jsonObject["StatusId"]       = status.StatusID;
                break;

            case ActionCastCondition cast:
                jsonObject["ComparisonType"] = cast.ComparisonType.ToString();
                jsonObject["TargetType"]     = cast.TargetType.ToString();
                jsonObject["Action"]         = JsonSerializer.SerializeToNode(cast.Action, options);
                break;

            case ActionCooldownCondition cooldown:
                jsonObject["ComparisonType"] = cooldown.ComparisonType.ToString();
                jsonObject["Action"]         = JsonSerializer.SerializeToNode(cooldown.Action, options);
                break;
        }

        return jsonObject;
    }

    internal static ConditionBase DeserializeCurrent
    (
        JsonObject jsonObject
    )
    {
        var typeID = JsonNodeHelper.ReadString(jsonObject[TYPE_ID_PROPERTY_NAME]);
        if (string.IsNullOrWhiteSpace(typeID))
            throw new InvalidOperationException("条件缺少 TypeId");

        var runtimeType = ConditionJsonTypeRegistry.Instance.GetRuntimeType(typeID);
        var options     = PolymorphicJsonSerializerFactory.GetConcreteTypeOptions<ConditionBase>();

        var condition = jsonObject.Deserialize(runtimeType, options) as ConditionBase ??
                        throw new InvalidOperationException($"无法反序列化条件 TypeId: {typeID}");

        if (string.IsNullOrEmpty(condition.Name))
            condition.Name = condition.GetDefaultName();

        return condition;
    }

    internal static ConditionDetectType ReadConditionKind
    (
        JsonNode? node
    ) =>
        string.Equals(JsonNodeHelper.ReadString(node), nameof(ConditionDetectType.ActionCastStart), StringComparison.OrdinalIgnoreCase) ?
            ConditionDetectType.ActionCast :
            JsonNodeHelper.ReadEnum(node, ConditionDetectType.Health);
}
