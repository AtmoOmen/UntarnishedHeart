using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;
using UntarnishedHeart.Execution.ExecuteAction.Enums;
using UntarnishedHeart.Execution.ExecuteAction.Helpers;
using UntarnishedHeart.Execution.Preset.Helpers;

namespace UntarnishedHeart.Execution.ExecuteAction.Implementations;

[ExecuteActionJsonType("SelectTarget", ExecuteActionKind.SelectTarget)]
public sealed class SelectTargetAction : ExecuteActionBase
{
    [JsonPropertyName("Selector")]
    public TargetSelector Selector { get; set; } = new();

    [JsonIgnore]
    public override ExecuteActionKind Kind =>
        ExecuteActionKind.SelectTarget;

    public override void Draw
    (
        ExecuteActionDrawContext context
    ) =>
        ExecuteActionDrawHelper.DrawTargetSelector(Selector, "SelectTarget");

    protected override bool EqualsCore
    (
        ExecuteActionBase other
    ) =>
        other is SelectTargetAction action && Selector.Equals(action.Selector);

    protected override int GetCoreHashCode() =>
        Selector.GetHashCode();

    public override ExecuteActionBase DeepCopy() =>
        CopyBasePropertiesTo(new SelectTargetAction { Selector = TargetSelector.Copy(Selector) });
}
