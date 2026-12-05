using System.Text.Json;
using Dalamud.Configuration;
using OmenTools.Dalamud;
using OmenTools.Interop.Game.Models;
using OmenTools.OmenService;
using UntarnishedHeart.Execution.Common;
using UntarnishedHeart.Execution.Enums;
using UntarnishedHeart.Execution.Preset;
using UntarnishedHeart.Execution.Route;
using UntarnishedHeart.Internal.Configuration;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Internal;

[Serializable]
public class PluginConfig : IPluginConfiguration
{
    public int Version { get; set; } = PluginConfigMigrator.LatestVersion;

    public bool                 LeaderMode           { get; set; }
    public bool                 AutoRecommendGear    { get; set; }
    public int                  RunTimes             { get; set; } = -1;
    public List<Preset>         Presets              { get; set; } = [];
    public ContentsFinderOption ContentsFinderOption { get; set; } = ContentsFinderOption.Get();
    public ContentEntryType     ContentEntryType     { get; set; } = ContentEntryType.Normal;

    // 运行路线相关配置
    public List<Route>   Routes               { get; set; } = [];
    public ExecutionMode CurrentExecutionMode { get; set; } = ExecutionMode.Preset;
    public int           SelectedPresetIndex  { get; set; } = -1;
    public int           SelectedRouteIndex   { get; set; } = -1;
    public bool          UnlockMainWindowSize { get; set; }

    private static PluginConfig? InstanceInternal;

    public static PluginConfig Instance()
    {
        if (InstanceInternal != null) return InstanceInternal;

        Reload();
        PluginConfigMigrator.Migrate(InstanceInternal);
        return InstanceInternal;
    }

    internal static void Reload()
    {
        var path = DService.Instance().PI.ConfigFile.FullName;

        try
        {
            InstanceInternal = File.Exists(path) ?
                                   JsonSerializer.Deserialize<PluginConfig>(File.ReadAllText(path), PluginJsonOptions.Compact) :
                                   null;
        }
        catch (Exception ex)
        {
            DLog.Error("加载配置失败, 将使用默认配置。", ex);
            InstanceInternal = null;
        }

        InstanceInternal ??= new()
        {
            Presets =
            [
                Preset.ExamplePreset0,
                Preset.ExamplePreset1,
                Preset.ExamplePreset2
            ]
        };

        InstanceInternal.Save();
    }

    internal void Save() =>
        SecureSaveHelper.Instance().WriteAllText
        (
            DService.Instance().PI.ConfigFile.FullName,
            JsonSerializer.Serialize(this, PluginJsonOptions.Indented)
        );

    internal PresetExecutorRunOptions CreatePresetRunOptions
    (
        ExecuteActionRuntimeCursor? startCursor = null
    ) =>
        new(RunTimes, LeaderMode, AutoRecommendGear, ContentEntryType, ContentsFinderOption, startCursor);
}
