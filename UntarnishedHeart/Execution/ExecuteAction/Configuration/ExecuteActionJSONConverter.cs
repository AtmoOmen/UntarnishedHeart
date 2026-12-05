using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.ExecuteAction.Configuration;

public sealed class ExecuteActionJSONConverter : JsonConverter<ExecuteActionBase>
{
    private const string TYPE_ID_PROPERTY_NAME = "TypeId";

    public override bool CanConvert
    (
        Type typeToConvert
    ) =>
        typeof(ExecuteActionBase).IsAssignableFrom(typeToConvert);

    public override ExecuteActionBase? Read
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

        var migrated = ExecuteActionJSONMigrator.Instance.MigrateToLatest(jsonObject);
        return DeserializeCurrent(migrated);
    }

    public override void Write
    (
        Utf8JsonWriter        writer,
        ExecuteActionBase     value,
        JsonSerializerOptions options
    ) =>
        SerializeToJSONObject(value).WriteTo(writer);

    internal static JsonObject SerializeToJSONObject
    (
        ExecuteActionBase value
    )
    {
        ArgumentNullException.ThrowIfNull(value);

        var options = PolymorphicJsonSerializerFactory.GetConcreteTypeOptions<ExecuteActionBase>();
        var jsonObject = JsonSerializer.SerializeToNode(value, value.GetType(), options) as JsonObject ??
                         throw new InvalidOperationException($"无法序列化执行动作: {value.GetType().FullName}");

        jsonObject["Version"]             = ExecuteActionJSONMigrator.CurrentJSONVersion;
        jsonObject[TYPE_ID_PROPERTY_NAME] = ExecuteActionJsonTypeRegistry.Instance.GetTypeID(value);

        return jsonObject;
    }

    internal static ExecuteActionBase DeserializeCurrent
    (
        JsonObject jsonObject
    )
    {
        var typeID = JsonNodeHelper.ReadString(jsonObject[TYPE_ID_PROPERTY_NAME]);
        if (string.IsNullOrWhiteSpace(typeID))
            throw new InvalidOperationException("执行动作缺少 TypeId");

        var runtimeType = ExecuteActionJsonTypeRegistry.Instance.GetRuntimeType(typeID);
        var options     = PolymorphicJsonSerializerFactory.GetConcreteTypeOptions<ExecuteActionBase>();

        var action = jsonObject.Deserialize(runtimeType, options) as ExecuteActionBase ??
                     throw new InvalidOperationException($"无法反序列化执行动作 TypeId: {typeID}");

        if (string.IsNullOrEmpty(action.Name))
            action.Name = action.GetDefaultName();

        return action;
    }
}
