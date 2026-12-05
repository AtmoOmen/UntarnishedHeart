using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration.Migrators;

internal sealed class ConditionCollectionV1ToV2Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 1;

    public override int ToVersion => 2;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();

        var executeTypeText = JsonNodeHelper.ReadString(migrated["ExecuteType"]);
        if (string.Equals(executeTypeText, "Pass", StringComparison.OrdinalIgnoreCase))
            migrated["ExecuteType"] = nameof(ConditionExecuteType.Skip);

        migrated["MinExecuteCount"] ??= 1;
        migrated["MaxExecuteCount"] ??= executeTypeText is "Repeat" ?
                                            0 :
                                            1;

        if (migrated["IntervalMs"] is null && migrated["TimeValue"] is { } timeValue)
            migrated["IntervalMs"] = JsonNodeHelper.ReadInt(timeValue);

        migrated.Remove("TimeValue");
        return migrated;
    }
}
