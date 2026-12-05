using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using OmenTools.Interop.Game.Models;
using UntarnishedHeart.Execution.Enums;
using UntarnishedHeart.Execution.Preset;

namespace UntarnishedHeart.Execution.Route;

public sealed class DutyOptions : IEquatable<DutyOptions>
{
    [JsonPropertyName("LeaderMode")]
    public bool LeaderMode { get; set; }

    [JsonPropertyName("AutoRecommendGear")]
    public bool AutoRecommendGear { get; set; }

    [JsonPropertyName("RunTimes")]
    public int RunTimes { get; set; } = 1;

    [JsonPropertyName("ContentEntryType")]
    public ContentEntryType ContentEntryType { get; set; } = ContentEntryType.Normal;

    [JsonPropertyName("ContentsFinderOption")]
    public ContentsFinderOption ContentsFinderOption { get; set; } = ContentsFinderOption.Get();

    internal PresetExecutorRunOptions ToRunOptions() =>
        new(RunTimes, LeaderMode, AutoRecommendGear, ContentEntryType, ContentsFinderOption);

    public bool Equals
    (
        DutyOptions? other
    )
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return LeaderMode        == other.LeaderMode        &&
               AutoRecommendGear == other.AutoRecommendGear &&
               RunTimes          == other.RunTimes          &&
               ContentEntryType  == other.ContentEntryType  &&
               ContentsFinderOption.Equals(other.ContentsFinderOption);
    }

    public override bool Equals
    (
        object? obj
    ) => Equals(obj as DutyOptions);

    [SuppressMessage("ReSharper", "NonReadonlyMemberInGetHashCode")]
    public override int GetHashCode() => HashCode.Combine(LeaderMode, AutoRecommendGear, RunTimes, ContentEntryType, ContentsFinderOption);

    public static DutyOptions Copy
    (
        DutyOptions source
    ) =>
        new()
        {
            LeaderMode           = source.LeaderMode,
            AutoRecommendGear    = source.AutoRecommendGear,
            RunTimes             = source.RunTimes,
            ContentEntryType     = source.ContentEntryType,
            ContentsFinderOption = source.ContentsFinderOption
        };
}
