using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration.Migrators;

internal sealed class PresetStepV5ToV6Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 5;

    public override int ToVersion => 6;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        var actions  = new JsonArray();

        if (migrated["Actions"] is JsonArray sourceActions)
        {
            for (var actionIndex = 0; actionIndex < sourceActions.Count; actionIndex++)
            {
                if (sourceActions[actionIndex] is not JsonObject actionObject)
                {
                    actions.Add(sourceActions[actionIndex]?.DeepClone());
                    continue;
                }

                actions.Add(MigrateAction(actionObject, actionIndex));
            }
        }

        migrated["Actions"] = actions;
        migrated["Version"] = 6;
        return migrated;
    }

    private static JsonObject MigrateAction
    (
        JsonObject actionObject,
        int        actionIndex
    )
    {
        var kind = ReadKind(actionObject);
        if (kind is null)
            return (JsonObject)actionObject.DeepClone();

        var migrated = (JsonObject)actionObject.DeepClone();

        if (string.Equals(kind, "RestartCurrentStep", StringComparison.Ordinal))
        {
            migrated["TypeId"]    = "JumpToStep";
            migrated["StepIndex"] = -1;
        }
        else if (string.Equals(kind, "RestartCurrentAction", StringComparison.Ordinal))
        {
            migrated["TypeId"]      = "JumpToAction";
            migrated["ActionIndex"] = actionIndex;
        }
        else
            return (JsonObject)actionObject.DeepClone();

        migrated.Remove("Kind");
        migrated["Version"] = ExecuteActionJSONMigrator.CurrentJSONVersion;
        return migrated;
    }

    private static string? ReadKind
    (
        JsonObject actionObject
    )
    {
        var typeID = JsonNodeHelper.ReadString(actionObject["TypeId"]);
        if (!string.IsNullOrWhiteSpace(typeID))
            return typeID;

        var kind = JsonNodeHelper.ReadString(actionObject["Kind"]);
        return string.IsNullOrWhiteSpace(kind) ?
                   null :
                   kind;
    }
}
