using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;
using UntarnishedHeart.Execution.ExecuteAction.Enums;
using UntarnishedHeart.Execution.ExecuteAction.Helpers;

namespace UntarnishedHeart.Execution.ExecuteAction.Implementations;

[ExecuteActionJsonType("LeaveDutyAndEndPreset", ExecuteActionKind.LeaveDutyAndEndPreset)]
public sealed class LeaveDutyAndEndAction : ExecuteActionBase
{
    [JsonIgnore]
    public override ExecuteActionKind Kind =>
        ExecuteActionKind.LeaveDutyAndEndPreset;

    public override void Draw
    (
        ExecuteActionDrawContext context
    ) =>
        ExecuteActionDrawHelper.DrawNoExtraParametersHint();

    protected override bool EqualsCore
    (
        ExecuteActionBase other
    ) =>
        other is LeaveDutyAndEndAction;

    protected override int GetCoreHashCode() => 0;

    public override ExecuteActionBase DeepCopy() =>
        CopyBasePropertiesTo(new LeaveDutyAndEndAction());
}
