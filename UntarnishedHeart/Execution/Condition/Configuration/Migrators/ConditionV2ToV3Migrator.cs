using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration.Migrators;

internal sealed class ConditionV2ToV3Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 2;

    public override int ToVersion => 3;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    ) => (JsonObject)jsonObject.DeepClone();
}
