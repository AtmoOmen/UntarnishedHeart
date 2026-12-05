using System.Text.Json.Nodes;

namespace UntarnishedHeart.Internal.Configuration.Json;

internal abstract class VersionedJsonMigratorBase<T>
{
    protected virtual string DisplayName => typeof(T).Name;

    protected virtual string VersionPropertyName => "Version";

    protected abstract int CurrentVersion { get; }

    protected abstract int LegacyVersion { get; }

    protected abstract IReadOnlyDictionary<int, JsonObjectMigratorBase> Migrators { get; }

    public JsonObject MigrateToLatest
    (
        JsonObject jsonObject
    )
    {
        ArgumentNullException.ThrowIfNull(jsonObject);

        var current = (JsonObject)jsonObject.DeepClone();
        var version = ReadVersion(current);
        if (version > CurrentVersion)
            throw new InvalidOperationException($"不支持的 {DisplayName} 版本: {version}");

        while (version < CurrentVersion)
        {
            if (!Migrators.TryGetValue(version, out var migrator))
                throw new InvalidOperationException($"不支持的 {DisplayName} 版本: {version}");

            current                      = migrator.Migrate(current);
            current[VersionPropertyName] = migrator.ToVersion;
            version                      = migrator.ToVersion;
        }

        current[VersionPropertyName] = CurrentVersion;
        return current;
    }

    private int ReadVersion
    (
        JsonObject jsonObject
    )
    {
        if (!jsonObject.TryGetPropertyValue(VersionPropertyName, out var node) || node is null)
            return ResolveMissingVersion(jsonObject);

        if (node is not JsonValue value)
            throw new InvalidOperationException($"{DisplayName} 的版本字段无效");

        var isValid = value.TryGetValue<int>(out var version) ||
                      (value.TryGetValue<string>(out var text) && int.TryParse(text, out version));

        if (!isValid)
            throw new InvalidOperationException($"{DisplayName} 的版本字段无效");

        return version < LegacyVersion ?
                   throw new InvalidOperationException($"不支持的 {DisplayName} 版本: {version}") :
                   version;
    }

    protected virtual int ResolveMissingVersion
    (
        JsonObject jsonObject
    ) => LegacyVersion;
}
