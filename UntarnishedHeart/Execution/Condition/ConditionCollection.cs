using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Execution.Enums;
using UntarnishedHeart.Windows;
using UntarnishedHeart.Windows.Helpers;

namespace UntarnishedHeart.Execution.Condition;

[JsonConverter(typeof(ConditionCollectionJSONConverter))]
public sealed class ConditionCollection : IEquatable<ConditionCollection>
{
    public List<ConditionBase> Conditions { get; set; } = [];

    public ConditionRelationType RelationType { get; set; } = ConditionRelationType.And;

    public ConditionExecuteType ExecuteType { get; set; } = ConditionExecuteType.Wait;

    public int MinExecuteCount { get; set; } = 1;

    public int MaxExecuteCount { get; set; } = 1;

    public int IntervalMs { get; set; }

    public bool Negate { get; set; }

    private ConditionBase? conditionToCopy;

    public bool IsEmpty => Conditions.Count == 0;

    public bool Evaluate()
    {
        var context = ConditionContext.Create();
        return Evaluate(context);
    }

    public bool Evaluate
    (
        in ConditionContext context
    )
    {
        var result = Conditions.Count == 0 ||
                     RelationType switch
                     {
                         ConditionRelationType.And => EvaluateAnd(context),
                         ConditionRelationType.Or  => EvaluateOr(context),
                         _                         => false
                     };
        return Negate ?
                   !result :
                   result;
    }

    private bool EvaluateAnd
    (
        in ConditionContext context
    )
    {
        foreach (var condition in Conditions)
        {
            if (!condition.Evaluate(context))
                return false;
        }

        return true;
    }

    private bool EvaluateOr
    (
        in ConditionContext context
    )
    {
        foreach (var condition in Conditions)
        {
            if (condition.Evaluate(context))
                return true;
        }

        return false;
    }

    public bool Equals
    (
        ConditionCollection? other
    )
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return RelationType    == other.RelationType    &&
               ExecuteType     == other.ExecuteType     &&
               MinExecuteCount == other.MinExecuteCount &&
               MaxExecuteCount == other.MaxExecuteCount &&
               IntervalMs      == other.IntervalMs      &&
               Negate          == other.Negate          &&
               Conditions.SequenceEqual(other.Conditions);
    }

    public override bool Equals
    (
        object? obj
    ) => Equals(obj as ConditionCollection);

    [SuppressMessage("ReSharper", "NonReadonlyMemberInGetHashCode")]
    public override int GetHashCode() => HashCode.Combine
        ((int)RelationType, (int)ExecuteType, MinExecuteCount, MaxExecuteCount, IntervalMs, Negate, Conditions.Count);

    public void Draw()
    {
        ImGui.SetNextItemWidth(320f * GlobalUIScale);
        var executeTypeCandidates = Enum.GetValues<ConditionExecuteType>();

        using (var combo = ImRaii.Combo("执行方式###ExecuteTypeCombo", ExecuteType.GetDescription(), ImGuiComboFlags.HeightLargest))
        {
            if (combo)
                ImGui.CloseCurrentPopup();
        }

        if (ImGui.IsItemClicked())
        {
            CollectionSelectorWindow.OpenEnum
            (
                "选择执行方式",
                "暂无可选执行方式",
                ExecuteType,
                value => ExecuteType = value,
                executeTypeCandidates
            );
        }

        switch (ExecuteType)
        {
            case ConditionExecuteType.Repeat:
                DrawCountSettings();
                DrawRepeatDirectionSetting();
                break;
            case ConditionExecuteType.Skip:
            case ConditionExecuteType.Wait:
                MinExecuteCount = 1;
                MaxExecuteCount = 1;
                IntervalMs      = 0;
                Negate          = false;
                break;
        }

        ImGui.SetNextItemWidth(320f * GlobalUIScale);
        var relationTypeCandidates = Enum.GetValues<ConditionRelationType>();

        using (var combo = ImRaii.Combo("条件组合方式###RelationTypeCombo", RelationType.GetDescription(), ImGuiComboFlags.HeightLargest))
        {
            if (combo)
                ImGui.CloseCurrentPopup();
        }

        if (ImGui.IsItemClicked())
        {
            CollectionSelectorWindow.OpenEnum
            (
                "选择条件组合方式",
                "暂无可选条件组合方式",
                RelationType,
                value => RelationType = value,
                relationTypeCandidates
            );
        }

        ImGui.NewLine();

        if (ImGuiOm.ButtonIconWithText(FontAwesomeIcon.Plus, "添加新条件"))
            Conditions.Add(ConditionBase.CreateDefaultCondition(ConditionDetectType.Health));

        ImGui.Spacing();

        for (var i = 0; i < Conditions.Count; i++)
        {
            var condition = Conditions[i];
            var label     = BuildConditionLabel(i, condition);

            using var node = ImRaii.TreeNode($"{label}###Condition-{i}");

            if (node)
                condition.Draw(i, next => ReplaceCondition(condition, next));
            else
                DrawConditionContextMenu(i, condition);
        }
    }

    private void DrawCountSettings()
    {
        var minExecuteCount = MinExecuteCount;
        ImGui.SetNextItemWidth(160f * GlobalUIScale);
        if (ImGui.InputInt("最少执行次数###MinExecuteCountInput", ref minExecuteCount))
            MinExecuteCount = Math.Max(0, minExecuteCount);

        var maxExecuteCount = MaxExecuteCount;
        ImGui.SetNextItemWidth(160f * GlobalUIScale);
        if (ImGui.InputInt("最大执行次数 (0 表示不限)###MaxExecuteCountInput", ref maxExecuteCount))
            MaxExecuteCount = maxExecuteCount;

        var intervalMs = IntervalMs;
        ImGui.SetNextItemWidth(160f * GlobalUIScale);
        if (ImGui.InputInt("重复间隔 (ms)###IntervalMsInput", ref intervalMs))
            IntervalMs = Math.Max(0, intervalMs);
    }

    private void DrawRepeatDirectionSetting()
    {
        if (ImGui.RadioButton("条件不符合时重复###RepeatDirectionFalse", !Negate))
            Negate = false;

        ImGui.SameLine();
        if (ImGui.RadioButton("条件符合时重复###RepeatDirectionTrue", Negate))
            Negate = true;
    }

    private void DrawConditionContextMenu
    (
        int           index,
        ConditionBase condition
    )
    {
        var contextOperation = StepOperationType.Pass;

        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
            ImGui.OpenPopup($"ConditionContentMenu_{index}");

        using var context = ImRaii.ContextPopupItem($"ConditionContentMenu_{index}");
        if (!context) return;

        ImGui.Text(BuildConditionLabel(index, condition));
        ImGui.Separator();

        if (ImGui.MenuItem("复制"))
            conditionToCopy = ConditionBase.Copy(condition);

        if (conditionToCopy != null)
        {
            if (ImGui.MenuItem("粘贴至本条"))
                contextOperation = StepOperationType.Paste;

            if (ImGui.MenuItem("向上插入粘贴"))
                contextOperation = StepOperationType.PasteUp;

            if (ImGui.MenuItem("向下插入粘贴"))
                contextOperation = StepOperationType.PasteDown;
        }

        if (ImGui.MenuItem("删除"))
            contextOperation = StepOperationType.Delete;

        if (index > 0 && ImGui.MenuItem("上移"))
            contextOperation = StepOperationType.MoveUp;

        if (index < Conditions.Count - 1 && ImGui.MenuItem("下移"))
            contextOperation = StepOperationType.MoveDown;

        ImGui.Separator();

        if (ImGui.MenuItem("向上插入新条件"))
            contextOperation = StepOperationType.InsertUp;

        if (ImGui.MenuItem("向下插入新条件"))
            contextOperation = StepOperationType.InsertDown;

        ImGui.Separator();

        if (ImGui.MenuItem("复制并插入本条"))
            contextOperation = StepOperationType.PasteCurrent;

        CollectionOperationHelper.Apply
        (
            Conditions,
            index,
            contextOperation,
            createNew: () => ConditionBase.CreateDefaultCondition(ConditionDetectType.Health),
            createClipboardCopy: conditionToCopy == null ?
                                     null :
                                     () => ConditionBase.Copy(conditionToCopy),
            createCurrentCopy: () => ConditionBase.Copy(condition)
        );
    }

    private void ReplaceCondition
    (
        ConditionBase current,
        ConditionBase next
    )
    {
        for (var i = 0; i < Conditions.Count; i++)
        {
            if (!ReferenceEquals(Conditions[i], current))
                continue;

            Conditions[i] = next;
            return;
        }
    }

    private static string BuildConditionLabel
    (
        int           index,
        ConditionBase condition
    ) => $"{index}. {condition.Name}";

    public static ConditionCollection Copy
    (
        ConditionCollection source
    ) =>
        new()
        {
            Conditions      = [.. source.Conditions.Select(ConditionBase.Copy)],
            RelationType    = source.RelationType,
            ExecuteType     = source.ExecuteType,
            MinExecuteCount = source.MinExecuteCount,
            MaxExecuteCount = source.MaxExecuteCount,
            IntervalMs      = source.IntervalMs,
            Negate          = source.Negate
        };
}
