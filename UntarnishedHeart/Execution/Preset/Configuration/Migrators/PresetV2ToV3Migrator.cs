using System.Text.Json.Nodes;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration.Migrators;

internal sealed class PresetV2ToV3Migrator : JsonObjectMigratorBase
{
    public override int FromVersion => 2;

    public override int ToVersion => 3;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var migrated = (JsonObject)jsonObject.DeepClone();
        var id       = JsonNodeHelper.ReadString(migrated["ID"]);

        if (string.IsNullOrWhiteSpace(id))
            migrated["ID"] = Guid.NewGuid().ToString("D");

        return migrated;
    }
}
