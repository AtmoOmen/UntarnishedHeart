using System.Collections.Frozen;
using System.Text.Json.Nodes;
using UntarnishedHeart.Execution.Condition.Configuration.Migrators;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Condition.Configuration;

internal sealed class ConditionJSONMigrator : VersionedJsonMigratorBase<ConditionBase>
{
    internal const int CurrentJSONVersion = 5;

    private static readonly FrozenDictionary<int, JsonObjectMigratorBase> MigratorsInternal =
        new JsonObjectMigratorBase[]
        {
            new ConditionV1ToV2Migrator(),
            new ConditionV2ToV3Migrator(),
            new ConditionV3ToV4Migrator(),
            new ConditionV4ToV5Migrator()
        }.ToFrozenDictionary(migrator => migrator.FromVersion);

    internal static ConditionJSONMigrator Instance { get; } = new();

    protected override string DisplayName => "条件";

    protected override int CurrentVersion => CurrentJSONVersion;

    protected override int LegacyVersion => 1;

    protected override IReadOnlyDictionary<int, JsonObjectMigratorBase> Migrators => MigratorsInternal;

    protected override int ResolveMissingVersion
    (
        JsonObject jsonObject
    ) =>
        jsonObject["TypeId"] is not null ? CurrentVersion
        : jsonObject["Kind"] is null     ? LegacyVersion
                                           : 2;
}
