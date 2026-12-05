using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using UntarnishedHeart.Execution.Condition;
using UntarnishedHeart.Execution.ExecuteAction.Configuration;
using UntarnishedHeart.Execution.ExecuteAction.Enums;

namespace UntarnishedHeart.Execution.ExecuteAction;

public abstract class ExecuteActionBase : IEquatable<ExecuteActionBase>
{
    [JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("Remark")]
    public string Remark { get; set; } = string.Empty;

    [JsonPropertyName("Condition")]
    public ConditionCollection Condition { get; set; } = new();

    [JsonIgnore]
    public abstract ExecuteActionKind Kind { get; }

    public abstract void Draw
    (
        ExecuteActionDrawContext context
    );

    public abstract ExecuteActionBase DeepCopy();

    public string GetDefaultName() => Kind.GetDescription();

    public void ResetMetadata()
    {
        Name   = GetDefaultName();
        Remark = string.Empty;
    }

    public bool Equals
    (
        ExecuteActionBase? other
    )
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Kind   == other.Kind   &&
               Name   == other.Name   &&
               Remark == other.Remark &&
               EqualsCore(other)      &&
               Condition.Equals(other.Condition);
    }

    protected abstract bool EqualsCore
    (
        ExecuteActionBase other
    );

    public override bool Equals
    (
        object? obj
    ) => Equals(obj as ExecuteActionBase);

    [SuppressMessage("ReSharper", "NonReadonlyMemberInGetHashCode")]
    public override int GetHashCode() => HashCode.Combine((int)Kind, Name, Remark, GetCoreHashCode(), Condition);

    protected abstract int GetCoreHashCode();

    protected T CopyBasePropertiesTo<T>
    (
        T target
    )
        where T : ExecuteActionBase
    {
        target.Name      = Name;
        target.Remark    = Remark;
        target.Condition = ConditionCollection.Copy(Condition);
        return target;
    }

    internal static ExecuteActionBase CreateDefaultAction
    (
        ExecuteActionKind kind
    ) =>
        ExecuteActionJsonTypeRegistry.Instance.CreateDefault(kind);

    public static ExecuteActionBase Copy
    (
        ExecuteActionBase source
    ) => source.DeepCopy();
}
