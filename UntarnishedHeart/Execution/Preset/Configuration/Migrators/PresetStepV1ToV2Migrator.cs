using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration.Migrators;

internal sealed class PresetStepV1ToV2Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 1;

    public override int ToVersion => 2;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();

        if (migrated["Condition"] is null && migrated["CommandCondition"] is { } legacyCondition)
            migrated["Condition"] = legacyCondition.DeepClone();

        migrated.Remove("CommandCondition");
        return migrated;
    }
}
