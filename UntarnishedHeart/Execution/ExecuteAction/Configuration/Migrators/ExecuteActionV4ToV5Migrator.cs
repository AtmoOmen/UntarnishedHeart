using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.ExecuteAction.Configuration.Migrators;

internal sealed class ExecuteActionV4ToV5Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 4;

    public override int ToVersion => 5;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();

        if (JsonNodeHelper.ReadString(migrated["TypeId"]) != "ExecutePreset")
            return migrated;

        if (JsonNodeHelper.IsNull(migrated["PresetID"]))
            migrated["PresetID"] = string.Empty;

        return migrated;
    }
}
