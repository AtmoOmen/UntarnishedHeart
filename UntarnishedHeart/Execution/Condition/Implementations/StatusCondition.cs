using Lumina.Excel.Sheets;
using System.Text.Json.Serialization;
using OmenTools.ImGuiOm.Widgets.Combos;
using OmenTools.Interop.Game.Lumina;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Windows;

namespace UntarnishedHeart.Execution.Condition;

[ConditionJsonType("Status", ConditionDetectType.Status)]
public sealed class StatusCondition : ConditionBase
{
    private readonly string statusComboID = $"Status_{Guid.NewGuid():N}";

    private StatusSelectCombo? statusCombo;

    [JsonIgnore]
    public override ConditionDetectType Kind => ConditionDetectType.Status;

    [JsonPropertyName("ComparisonType")]
    public PresenceComparisonType ComparisonType { get; set; } = PresenceComparisonType.Has;

    [JsonPropertyName("TargetType")]
    public ConditionTargetType TargetType { get; set; } = ConditionTargetType.Target;

    [JsonPropertyName("StatusId")]
    public uint StatusID { get; set; }

    public override bool Evaluate
    (
        in ConditionContext context
    )
    {
        var target    = ResolveTarget(context, TargetType);
        var hasStatus = target?.StatusList.HasStatus(StatusID) == true;
        return ComparisonType == PresenceComparisonType.Has ?
                   hasStatus :
                   !hasStatus;
    }

    protected override bool EqualsCore
    (
        ConditionBase other
    ) =>
        other is StatusCondition condition         &&
        ComparisonType == condition.ComparisonType &&
        TargetType     == condition.TargetType     &&
        StatusID       == condition.StatusID;

    protected override int GetCoreHashCode() => HashCode.Combine((int)ComparisonType, (int)TargetType, StatusID);

    public override ConditionBase DeepCopy() =>
        CopyBasePropertiesTo
        (
            new StatusCondition
            {
                ComparisonType = ComparisonType,
                TargetType     = TargetType,
                StatusID       = StatusID
            }
        );

    protected override void DrawBody()
    {
        DrawLabel("比较方式", KnownColor.LightSkyBlue.ToVector4());
        var comparisonCandidates = Enum.GetValues<PresenceComparisonType>();

        using (var combo = ImRaii.Combo("###ComparisonTypeCombo", ComparisonType.GetDescription(), ImGuiComboFlags.HeightLargest))
        {
            if (combo)
                ImGui.CloseCurrentPopup();
        }

        if (ImGui.IsItemClicked())
        {
            CollectionSelectorWindow.OpenEnum
            (
                "选择比较方式",
                "暂无可选比较方式",
                ComparisonType,
                value => ComparisonType = value,
                comparisonCandidates
            );
        }

        DrawLabel("作用对象", KnownColor.LightSkyBlue.ToVector4());
        var targetTypeCandidates = Enum.GetValues<ConditionTargetType>();

        using (var combo = ImRaii.Combo("###TargetTypeCombo", TargetType.GetDescription(), ImGuiComboFlags.HeightLargest))
        {
            if (combo)
                ImGui.CloseCurrentPopup();
        }

        if (ImGui.IsItemClicked())
        {
            CollectionSelectorWindow.OpenEnum
            (
                "选择作用对象",
                "暂无可选作用对象",
                TargetType,
                value => TargetType = value,
                targetTypeCandidates
            );
        }

        DrawLabel("状态", KnownColor.LightSkyBlue.ToVector4());
        statusCombo            ??= new(statusComboID);
        statusCombo.SelectedID =   StatusID;
        if (statusCombo.DrawRadio())
            StatusID = statusCombo.SelectedID;

        DrawLabel("状态 ID", KnownColor.LightSkyBlue.ToVector4());
        var statusID = StatusID;
        if (ImGui.InputUInt("###StatusIdInput", ref statusID))
            StatusID = statusID;

        if (LuminaGetter.TryGetRow(StatusID, out Status row))
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"({row.Name})");
        }
    }
}
