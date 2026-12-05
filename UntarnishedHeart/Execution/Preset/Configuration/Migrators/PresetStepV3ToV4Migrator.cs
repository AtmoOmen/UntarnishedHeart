using System.Numerics;
using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.Condition;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;
using UntarnishedHeart.Execution.ExecuteAction.Enums;
using UntarnishedHeart.Execution.ExecuteAction.Implementations;
using UntarnishedHeart.Execution.Models;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration.Migrators;

internal sealed class PresetStepV3ToV4Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 3;

    public override int ToVersion => 4;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        migrated["EnterActions"] = MigrateActionArray(migrated["EnterActions"]);
        migrated["BodyActions"]  = MigrateActionArray(migrated["BodyActions"]);
        migrated["ExitActions"]  = MigrateActionArray(migrated["ExitActions"]);
        return migrated;
    }

    private static JsonNode MigrateActionArray
    (
        JsonNode? node
    )
    {
        if (node is not JsonArray actions)
            return node?.DeepClone() ?? new JsonArray();

        var migrated = new JsonArray();

        foreach (var actionNode in actions)
        {
            if (actionNode is not JsonObject actionObject)
            {
                migrated.Add(actionNode?.DeepClone());
                continue;
            }

            foreach (var newAction in ExpandAction(actionObject))
                migrated.Add(newAction);
        }

        return migrated;
    }

    private static IEnumerable<JsonObject> ExpandAction
    (
        JsonObject actionObject
    )
    {
        if (JsonNodeHelper.ReadEnum(actionObject["Kind"], ExecuteActionKind.Wait) != ExecuteActionKind.MoveToPosition)
        {
            yield return (JsonObject)actionObject.DeepClone();
            yield break;
        }

        var migratedMoveAction = (JsonObject)actionObject.DeepClone();
        var waitForArrival     = JsonNodeHelper.ReadBool(migratedMoveAction["WaitForArrival"]);
        var position           = JsonNodeHelper.ReadObject(migratedMoveAction["Position"], PluginJsonOptions.Compact, default(Vector3));

        migratedMoveAction["TypeId"] = ExecuteActionJsonTypeRegistry.Instance.GetTypeID(ExecuteActionKind.MoveToPosition);
        migratedMoveAction.Remove("Kind");
        migratedMoveAction["Version"] = ExecuteActionJSONMigrator.CurrentJSONVersion;
        migratedMoveAction.Remove("WaitForArrival");

        yield return migratedMoveAction;

        if (!waitForArrival || position == default)
            yield break;

        yield return CreateArrivalWaitAction(position);
    }

    private static JsonObject CreateArrivalWaitAction
    (
        Vector3 position
    ) =>
        ExecuteActionJSONConverter.SerializeToJSONObject
        (
            new WaitMillisecondsAction
            {
                Milliseconds = 0,
                Condition    = CreatePositionRangeConditionCollection(position)
            }
        );

    private static ConditionCollection CreatePositionRangeConditionCollection
    (
        Vector3 position
    ) =>
        new()
        {
            Conditions = [CreatePositionRangeCondition(position)]
        };

    private static PositionRangeCondition CreatePositionRangeCondition
    (
        Vector3 position
    ) =>
        new()
        {
            ComparisonType = PresenceComparisonType.Has,
            Range          = CreatePositionRange(position)
        };

    private static PositionRange CreatePositionRange
    (
        Vector3 position
    ) =>
        new()
        {
            Center = position,
            Radius = 4f
        };
}
