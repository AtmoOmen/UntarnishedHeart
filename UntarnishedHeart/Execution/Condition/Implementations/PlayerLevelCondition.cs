using System.Text.Json.Serialization;
using OmenTools.OmenService;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.Condition.Enums;

namespace UntarnishedHeart.Execution.Condition;

[ConditionJsonType("PlayerLevel", ConditionDetectType.PlayerLevel)]
public sealed class PlayerLevelCondition : RouteValueConditionBase
{
    [JsonIgnore]
    public override ConditionDetectType Kind => ConditionDetectType.PlayerLevel;

    protected override int GetCurrentValue
    (
        in ConditionContext context
    ) => LocalPlayerState.CurrentLevel;

    protected override RouteValueConditionBase DeepCopyCore() =>
        new PlayerLevelCondition
        {
            ComparisonType = ComparisonType,
            ExpectedValue  = ExpectedValue
        };
}
