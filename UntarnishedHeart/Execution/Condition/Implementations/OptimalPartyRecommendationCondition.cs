using FFXIVClientStructs.FFXIV.Client.Game.UI;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition.Configuration;
using UntarnishedHeart.Execution.Condition.Enums;

namespace UntarnishedHeart.Execution.Condition;

[ConditionJsonType("OptimalPartyRecommendation", ConditionDetectType.OptimalPartyRecommendation)]
public sealed class OptimalPartyRecommendationCondition : RouteValueConditionBase
{
    [JsonIgnore]
    public override ConditionDetectType Kind => ConditionDetectType.OptimalPartyRecommendation;

    protected override unsafe int GetCurrentValue
    (
        in ConditionContext context
    ) => PlayerState.Instance()->PlayerCommendations;

    protected override RouteValueConditionBase DeepCopyCore() =>
        new OptimalPartyRecommendationCondition
        {
            ComparisonType = ComparisonType,
            ExpectedValue  = ExpectedValue
        };
}
