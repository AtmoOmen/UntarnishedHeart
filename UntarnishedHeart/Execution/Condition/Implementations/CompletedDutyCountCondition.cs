using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.Condition.Enums;

namespace UntarnishedHeart.Execution.Condition;

[ConditionJsonType("CompletedDutyCount", ConditionDetectType.CompletedDutyCount)]
public sealed class CompletedDutyCountCondition : RouteValueConditionBase
{
    [JsonIgnore]
    public override ConditionDetectType Kind => ConditionDetectType.CompletedDutyCount;

    protected override int GetCurrentValue
    (
        in ConditionContext context
    ) => context.CompletedDutyCount;

    protected override RouteValueConditionBase DeepCopyCore() =>
        new CompletedDutyCountCondition
        {
            ComparisonType = ComparisonType,
            ExpectedValue  = ExpectedValue
        };
}
