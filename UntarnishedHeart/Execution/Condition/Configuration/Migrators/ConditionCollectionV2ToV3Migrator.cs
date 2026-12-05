using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration.Migrators;

internal sealed class ConditionCollectionV2ToV3Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 2;

    public override int ToVersion => 3;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated        = (JsonObject)jsonObject.DeepClone();
        var executeTypeText = JsonNodeHelper.ReadString(migrated["ExecuteType"]);

        if (string.Equals(executeTypeText, "Sustain", StringComparison.OrdinalIgnoreCase))
        {
            migrated["ExecuteType"] = nameof(ConditionExecuteType.Repeat);
            migrated["Negate"]      = migrated["Conditions"] is JsonArray { Count: > 0 };
        }
        else
            migrated["Negate"] = false;

        migrated["Version"] = 3;
        return migrated;
    }
}
