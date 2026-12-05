using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Windows;

namespace UntarnishedHeart.Execution.Condition;

[ConditionJsonType("Health", ConditionDetectType.Health)]
public sealed class HealthCondition : ConditionBase
{
    [JsonIgnore]
    public override ConditionDetectType Kind => ConditionDetectType.Health;

    [JsonPropertyName("ComparisonType")]
    public NumericComparisonType ComparisonType { get; set; } = NumericComparisonType.LessThan;

    [JsonPropertyName("TargetType")]
    public ConditionTargetType TargetType { get; set; } = ConditionTargetType.Target;

    [JsonPropertyName("Threshold")]
    public float Threshold { get; set; }

    public override bool Evaluate
    (
        in ConditionContext context
    )
    {
        var target = ResolveTarget(context, TargetType);
        if (target is null || target.MaxHp <= 0)
            return false;

        var healthPercent = (float)target.CurrentHp / target.MaxHp * 100f;
        return CompareNumeric(ComparisonType, healthPercent, Threshold);
    }

    protected override bool EqualsCore
    (
        ConditionBase other
    ) =>
        other is HealthCondition condition                                    &&
        ComparisonType                            == condition.ComparisonType &&
        TargetType                                == condition.TargetType     &&
        Math.Abs(Threshold - condition.Threshold) <= EQUALITY_TOLERANCE;

    protected override int GetCoreHashCode() => HashCode.Combine((int)ComparisonType, (int)TargetType, Threshold);

    public override ConditionBase DeepCopy() =>
        CopyBasePropertiesTo
        (
            new HealthCondition
            {
                ComparisonType = ComparisonType,
                TargetType     = TargetType,
                Threshold      = Threshold
            }
        );

    protected override void DrawBody()
    {
        DrawLabel("比较方式", KnownColor.LightSkyBlue.ToVector4());
        var comparisonCandidates = Enum.GetValues<NumericComparisonType>();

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

        DrawLabel("百分比", KnownColor.LightSkyBlue.ToVector4());
        var threshold = Threshold;
        if (ImGui.InputFloat("%###ValueInput", ref threshold))
            Threshold = threshold;
    }
}
