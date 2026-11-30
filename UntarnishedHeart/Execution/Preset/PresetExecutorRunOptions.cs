using OmenTools.Interop.Game.Helpers;
using OmenTools.Interop.Game.Models;
using UntarnishedHeart.Execution.Common;
using UntarnishedHeart.Execution.Enums;

namespace UntarnishedHeart.Execution.Preset;

internal sealed class PresetExecutorRunOptions
(
    int                         maxRound,
    bool                        leaderMode,
    bool                        autoRecommendGear,
    ContentEntryType            contentEntryType,
    ContentsFinderOption        contentsFinderOption,
    ExecuteActionRuntimeCursor? startCursor = null
)
{
    public int MaxRound { get; } = maxRound;

    public bool LeaderMode { get; } = leaderMode;

    public bool AutoRecommendGear { get; } = autoRecommendGear;

    public ContentEntryType ContentEntryType { get; } = contentEntryType;

    public ContentsFinderOption ContentsFinderOption { get; } = contentsFinderOption;

    public ExecuteActionRuntimeCursor? StartCursor { get; } = startCursor == null ?
                                                                  null :
                                                                  new(startCursor.StepIndex, startCursor.ActionIndex);
}
