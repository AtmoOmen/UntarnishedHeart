using System.IO.Compression;
using System.Text;
using System.Text.Json;
using UntarnishedHeart.Internal.Configuration.Json;
using PresetModel = UntarnishedHeart.Execution.Preset.Preset;

namespace UntarnishedHeart.Execution.Route.Package;

internal static class UTHPackageIO
{
    private const string ManifestFileName = "manifest.json";
    private const string RouteFileName    = "route.json";
    private const string PresetDirectory  = "presets";

    public static void Export
    (
        Route                      route,
        IReadOnlyList<PresetModel> presets,
        string                     filePath
    )
    {
        var manifest = new UTHPackage
        {
            RouteFile   = RouteFileName,
            PresetFiles = [.. presets.Select(preset => $"{PresetDirectory}/{preset.ID}.json")]
        };

        using var stream  = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create);

        WriteEntry(archive, ManifestFileName, JsonSerializer.Serialize(manifest, PluginJsonOptions.Indented));
        WriteEntry(archive, RouteFileName,    JsonSerializer.Serialize(route,    PluginJsonOptions.Indented));

        foreach (var preset in presets)
            WriteEntry(archive, $"{PresetDirectory}/{preset.ID}.json", JsonSerializer.Serialize(preset, PluginJsonOptions.Indented));
    }

    public static UTHPackageContent Read
    (
        string filePath
    )
    {
        using var archive = ZipFile.OpenRead(filePath);
        var manifest = JsonSerializer.Deserialize<UTHPackage>(ReadEntry(archive, ManifestFileName), PluginJsonOptions.Compact) ??
                       throw new InvalidOperationException("路线包清单无效");

        var route = JsonSerializer.Deserialize<Route>(ReadEntry(archive, manifest.RouteFile), PluginJsonOptions.Compact) ??
                    throw new InvalidOperationException("路线包内容无效");

        var presets = new List<PresetModel>();

        foreach (var presetFile in manifest.PresetFiles)
        {
            var preset = JsonSerializer.Deserialize<PresetModel>(ReadEntry(archive, presetFile), PluginJsonOptions.Compact) ??
                         throw new InvalidOperationException($"路线包预设内容无效: {presetFile}");
            presets.Add(preset);
        }

        return new UTHPackageContent(route, presets);
    }

    private static void WriteEntry
    (
        ZipArchive archive,
        string     entryName,
        string     content
    )
    {
        var       entry  = archive.CreateEntry(entryName);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }

    private static string ReadEntry
    (
        ZipArchive archive,
        string     entryName
    )
    {
        var entry = archive.GetEntry(entryName) ??
                    throw new InvalidOperationException($"路线包缺少文件: {entryName}");
        using var reader = new StreamReader(entry.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
