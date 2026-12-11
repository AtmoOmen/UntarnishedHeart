using System.Text.Json.Serialization;
using OmenTools.ImGuiOm.Widgets.Combos;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;
using UntarnishedHeart.Execution.ExecuteAction.Enums;
using UntarnishedHeart.Windows;

namespace UntarnishedHeart.Execution.ExecuteAction.Implementations;

[ExecuteActionJsonType("SwitchClassJob", ExecuteActionKind.SwitchClassJob)]
public sealed class SwitchClassJobAction : ExecuteActionBase
{
    private readonly string jobComboID = $"SwitchClassJob_{Guid.NewGuid():N}";

    private JobSelectCombo? jobCombo;

    [JsonPropertyName("Mode")]
    public SwitchClassJobMode Mode { get; set; } = SwitchClassJobMode.ByClassJob;

    [JsonPropertyName("JobId")]
    public uint JobID { get; set; }

    [JsonPropertyName("GearsetId")]
    public int GearsetID { get; set; }

    [JsonIgnore]
    public override ExecuteActionKind Kind => ExecuteActionKind.SwitchClassJob;

    public override void Draw
    (
        ExecuteActionDrawContext context
    )
    {
        ImGui.SetNextItemWidth(240f * GlobalUIScale);
        var modeCandidates = Enum.GetValues<SwitchClassJobMode>();

        using (var combo = ImRaii.Combo("切换方式###SwitchClassJobModeCombo", Mode.GetDescription(), ImGuiComboFlags.HeightLargest))
        {
            if (combo)
                ImGui.CloseCurrentPopup();
        }

        if (ImGui.IsItemClicked())
        {
            CollectionSelectorWindow.OpenEnum
            (
                "选择切换方式",
                "暂无可选切换方式",
                Mode,
                value => Mode = value,
                modeCandidates
            );
        }

        switch (Mode)
        {
            case SwitchClassJobMode.ByClassJob:
            {
                jobCombo            ??= new(jobComboID);
                jobCombo.SelectedID =   JobID;
                ImGui.SetNextItemWidth(240f * GlobalUIScale);
                if (jobCombo.DrawRadio())
                    JobID = jobCombo.SelectedID;
                break;
            }

            case SwitchClassJobMode.ByGearsetID:
            {
                var gearsetID = GearsetID;
                ImGui.SetNextItemWidth(240f * GlobalUIScale);
                if (ImGui.InputInt("套装编号###SwitchClassJobGearsetIDInput", ref gearsetID))
                    GearsetID = Math.Clamp(gearsetID, 0, 99);
                break;
            }
        }
    }

    protected override bool EqualsCore
    (
        ExecuteActionBase other
    ) =>
        other is SwitchClassJobAction action &&
        Mode      == action.Mode             &&
        JobID     == action.JobID            &&
        GearsetID == action.GearsetID;

    protected override int GetCoreHashCode() => HashCode.Combine((int)Mode, JobID, GearsetID);

    public override ExecuteActionBase DeepCopy() =>
        CopyBasePropertiesTo
        (
            new SwitchClassJobAction
            {
                Mode      = Mode,
                JobID     = JobID,
                GearsetID = GearsetID
            }
        );
}
