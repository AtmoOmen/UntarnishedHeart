using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration.Migrators;

internal sealed class PresetStepV4ToV5Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 4;

    public override int ToVersion => 5;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        var actions  = new JsonArray();

        foreach (var phaseKey in new[] { "EnterActions", "BodyActions", "ExitActions" })
        {
            if (migrated[phaseKey] is not JsonArray phaseActions)
                continue;

            var phaseOffset = actions.Count;

            foreach (var actionNode in phaseActions)
            {
                if (actionNode is not JsonObject actionObject)
                {
                    actions.Add(actionNode?.DeepClone());
                    continue;
                }

                var migratedAction = (JsonObject)actionObject.DeepClone();

                if (IsJumpToAction(migratedAction))
                {
                    var phaseIndex = JsonNodeHelper.ReadInt(migratedAction["ActionIndex"], -1);
                    migratedAction["ActionIndex"] = phaseIndex < 0 ?
                                                        -1 :
                                                        phaseOffset + phaseIndex;
                }

                actions.Add(migratedAction);
            }
        }

        migrated.Remove("EnterActions");
        migrated.Remove("BodyActions");
        migrated.Remove("ExitActions");
        migrated["Actions"] = actions;
        migrated["Version"] = 5;
        return migrated;
    }

    private static bool IsJumpToAction
    (
        JsonObject actionObject
    )
    {
        var typeID = JsonNodeHelper.ReadString(actionObject["TypeId"]);

        return string.Equals
                   (typeID, "JumpToAction", StringComparison.Ordinal) ||
               string.Equals(JsonNodeHelper.ReadString(actionObject["Kind"]), "JumpToAction", StringComparison.Ordinal);
    }
}
