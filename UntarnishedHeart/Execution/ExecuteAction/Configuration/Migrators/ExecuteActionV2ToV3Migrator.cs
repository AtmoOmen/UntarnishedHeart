using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.ExecuteAction.Enums;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.ExecuteAction.Configuration.Migrators;

internal sealed class ExecuteActionV2ToV3Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 2;

    public override int ToVersion => 3;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        var kindText = JsonNodeHelper.ReadString(migrated["Kind"]);

        if (kindText is "RestartCurrentStep" or "RestartCurrentAction")
            throw new InvalidOperationException($"执行动作 {kindText} 需要在步骤迁移中处理");

        var kind = JsonNodeHelper.ReadEnum(migrated["Kind"], ExecuteActionKind.Wait);
        migrated["TypeId"] = ExecuteActionJsonTypeRegistry.Instance.GetTypeID(kind);
        migrated.Remove("Kind");

        return migrated;
    }
}
