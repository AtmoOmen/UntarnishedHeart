using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.ExecuteAction.Configuration.Migrators;

internal sealed class ExecuteActionV1ToV2Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 1;

    public override int ToVersion => 2;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        migrated.Remove("WaitForArrival");
        return migrated;
    }
}
