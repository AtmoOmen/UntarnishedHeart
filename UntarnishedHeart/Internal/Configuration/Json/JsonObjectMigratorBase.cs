using System.Text.Json.Nodes;

namespace UntarnishedHeart.Internal.Configuration.Json;

internal abstract class JsonObjectMigratorBase
{
    public abstract int FromVersion { get; }

    public abstract int ToVersion { get; }

    public abstract JsonObject Migrate
    (
        JsonObject jsonObject
    );
}
