using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration.Migrators;

internal sealed class ConditionV4ToV5Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 4;

    public override int ToVersion => 5;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        var kind     = ConditionJSONConverter.ReadConditionKind(migrated["Kind"]);

        migrated["TypeId"] = ConditionJsonTypeRegistry.Instance.GetTypeID(kind);
        migrated.Remove("Kind");

        return migrated;
    }
}
