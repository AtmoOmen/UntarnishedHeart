using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Execution.Condition.Legacy;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration.Migrators;

internal sealed class ConditionV1ToV2Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 1;

    public override int ToVersion => 2;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = ConditionBase.MigrateLegacyV1ToV2
        (
            JsonNodeHelper.ReadEnum(jsonObject["DetectType"],     ConditionDetectType.Health),
            JsonNodeHelper.ReadEnum(jsonObject["ComparisonType"], ConditionComparisonType.LessThan),
            JsonNodeHelper.ReadEnum(jsonObject["TargetType"],     ConditionTargetType.Target),
            JsonNodeHelper.ReadFloat(jsonObject["Value"])
        );

        return ConditionJSONConverter.SerializeLegacyV2ToJSONObject(migrated);
    }
}
