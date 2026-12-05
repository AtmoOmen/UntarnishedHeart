using System.Text.Json.Nodes;
using Dalamud.Game.ClientState.Conditions;
using UntarnishedHeart.Execution.Condition.Enums;
using UntarnishedHeart.Execution.ExecuteAction.Enums;
using UntarnishedHeart.Execution.Preset.Enums;
using UntarnishedHeart.Internal.Configuration.Json;

namespace UntarnishedHeart.Execution.Preset.Configuration.Migrators;

internal sealed class PresetStepV2ToV3Migrator : JsonObjectMigratorBase
{
    private static readonly ConditionFlag[] BusyFlags =
    [
        ConditionFlag.Occupied,
        ConditionFlag.Occupied30,
        ConditionFlag.Occupied33,
        ConditionFlag.Occupied38,
        ConditionFlag.Occupied39,
        ConditionFlag.OccupiedInCutSceneEvent,
        ConditionFlag.OccupiedInEvent,
        ConditionFlag.OccupiedInQuestEvent,
        ConditionFlag.OccupiedSummoningBell,
        ConditionFlag.WatchingCutscene,
        ConditionFlag.WatchingCutscene78,
        ConditionFlag.BetweenAreas,
        ConditionFlag.BetweenAreas51,
        ConditionFlag.InThatPosition,
        ConditionFlag.TradeOpen,
        ConditionFlag.Crafting,
        ConditionFlag.Unconscious,
        ConditionFlag.MeldingMateria,
        ConditionFlag.Gathering,
        ConditionFlag.OperatingSiegeMachine,
        ConditionFlag.CarryingItem,
        ConditionFlag.CarryingObject,
        ConditionFlag.BeingMoved,
        ConditionFlag.Emoting,
        ConditionFlag.RidingPillion,
        ConditionFlag.Mounting,
        ConditionFlag.Mounting71,
        ConditionFlag.ParticipatingInCustomMatch,
        ConditionFlag.PlayingLordOfVerminion,
        ConditionFlag.ChocoboRacing,
        ConditionFlag.PlayingMiniGame,
        ConditionFlag.Performing,
        ConditionFlag.PreparingToCraft,
        ConditionFlag.Fishing,
        ConditionFlag.Transformed,
        ConditionFlag.UsingHousingFunctions
    ];

    public override int FromVersion => 2;

    public override int ToVersion => 3;

    public override JsonObject Migrate
    (
        JsonObject jsonObject
    )
    {
        var name         = JsonNodeHelper.ReadString(jsonObject["Note"]);
        var remark       = string.Empty;
        var enterActions = new JsonArray();
        var bodyActions  = new JsonArray();
        var exitActions  = new JsonArray();

        if (JsonNodeHelper.ReadBool(jsonObject["StopInCombat"], true))
        {
            enterActions.Add
            (
                CreateWaitGateAction
                (
                    CreateSingleCondition
                    (
                        "GameCondition",
                        new JsonObject
                        {
                            ["Flag"]           = nameof(ConditionFlag.InCombat),
                            ["ComparisonType"] = nameof(PresenceComparisonType.NotHas)
                        }
                    )
                )
            );
        }

        if (JsonNodeHelper.ReadBool(jsonObject["StopWhenBusy"]))
            enterActions.Add(CreateWaitGateAction(CreateBusyConditionCollection()));

        if (JsonNodeHelper.ReadBool(jsonObject["StopWhenAnyAlive"]))
        {
            enterActions.Add
            (
                CreateWaitGateAction
                (
                    CreateSingleCondition
                    (
                        nameof(ConditionDetectType.PartyAllDead),
                        new JsonObject
                        {
                            ["ComparisonType"] = nameof(PresenceComparisonType.Has)
                        }
                    )
                )
            );
        }

        var position = jsonObject["Position"];

        if (position is JsonObject { Count: > 0 } positionObject && !IsZeroPosition(positionObject))
        {
            bodyActions.Add
            (
                CreateAction
                (
                    ExecuteActionKind.MoveToPosition,
                    new JsonObject
                    {
                        ["Position"]       = position.DeepClone(),
                        ["MoveType"]       = jsonObject["MoveType"]?.DeepClone() ?? JsonValue.Create("传送"),
                        ["WaitForArrival"] = JsonNodeHelper.ReadBool(jsonObject["WaitForGetClose"])
                    }
                )
            );
        }

        var selector = CreateSelector(jsonObject);

        if (selector != null)
        {
            if (JsonNodeHelper.ReadBool(jsonObject["WaitForTargetSpawn"]))
            {
                bodyActions.Add
                (
                    CreateWaitGateAction
                    (
                        CreateSingleCondition
                        (
                            "NearbyTarget",
                            new JsonObject
                            {
                                ["ComparisonType"] = nameof(PresenceComparisonType.Has),
                                ["Selector"]       = selector.DeepClone()
                            }
                        )
                    )
                );
            }

            if (JsonNodeHelper.ReadBool(jsonObject["WaitForTarget"], true))
            {
                bodyActions.Add
                (
                    CreateAction
                    (
                        ExecuteActionKind.SelectTarget,
                        new JsonObject
                        {
                            ["Selector"]  = selector.DeepClone(),
                            ["Condition"] = CreateRepeatSelectCondition(selector)
                        }
                    )
                );
            }
            else bodyActions.Add(CreateAction(ExecuteActionKind.SelectTarget, new JsonObject { ["Selector"] = selector.DeepClone() }));

            if (JsonNodeHelper.ReadBool(jsonObject["InteractWithTarget"]))
            {
                var interactSelector = JsonNodeHelper.ReadBool(jsonObject["InteractNeedTargetAnything"], true) ?
                                           new JsonObject { ["Kind"] = nameof(TargetSelectorKind.CurrentTarget) } :
                                           (JsonObject)selector.DeepClone();

                bodyActions.Add
                (
                    CreateAction
                    (
                        ExecuteActionKind.InteractTarget,
                        new JsonObject
                        {
                            ["Selector"]              = interactSelector,
                            ["OpenObjectInteraction"] = true
                        }
                    )
                );
            }
        }

        if (JsonNodeHelper.ReadBool(jsonObject["InteractWithNearestObject"]))
            bodyActions.Add(CreateAction(ExecuteActionKind.InteractNearestObject, new JsonObject()));

        if (!string.IsNullOrWhiteSpace(JsonNodeHelper.ReadString(jsonObject["Commands"])))
        {
            bodyActions.Add
            (
                CreateAction
                (
                    ExecuteActionKind.TextCommand,
                    new JsonObject
                    {
                        ["Commands"]  = JsonNodeHelper.ReadString(jsonObject["Commands"]),
                        ["Condition"] = jsonObject["Condition"]?.DeepClone() ?? CreateEmptyConditionCollection()
                    }
                )
            );
        }

        var delay = JsonNodeHelper.ReadInt(jsonObject["Delay"], 5000);
        if (delay > 0)
            exitActions.Add(CreateAction(ExecuteActionKind.Wait, new JsonObject { ["Milliseconds"] = delay }));

        var jumpToIndex = JsonNodeHelper.ReadInt(jsonObject["JumpToIndex"], -1);
        if (jumpToIndex >= 0)
            exitActions.Add(CreateAction(ExecuteActionKind.JumpToStep, new JsonObject { ["StepIndex"] = jumpToIndex }));

        return new JsonObject
        {
            ["Version"]      = 3,
            ["Name"]         = name,
            ["Remark"]       = remark,
            ["EnterActions"] = enterActions,
            ["BodyActions"]  = bodyActions,
            ["ExitActions"]  = exitActions
        };
    }

    private static bool IsZeroPosition
    (
        JsonObject position
    ) =>
        JsonNodeHelper.ReadFloat(position["X"] ?? position["x"]) == 0f &&
        JsonNodeHelper.ReadFloat(position["Y"] ?? position["y"]) == 0f &&
        JsonNodeHelper.ReadFloat(position["Z"] ?? position["z"]) == 0f;

    private static JsonObject? CreateSelector
    (
        JsonObject jsonObject
    )
    {
        var dataID = JsonNodeHelper.ReadUInt(jsonObject["DataID"]);
        if (dataID == 0)
            return null;

        return new JsonObject
        {
            ["Kind"]              = nameof(TargetSelectorKind.ByObjectKindAndDataID),
            ["ObjectKind"]        = jsonObject["ObjectKind"]?.DeepClone() ?? JsonValue.Create("BattleNpc"),
            ["DataId"]            = dataID,
            ["RequireTargetable"] = JsonNodeHelper.ReadBool(jsonObject["TargetNeedTargetable"], true)
        };
    }

    private static JsonObject CreateBusyConditionCollection()
    {
        var conditions = new JsonArray();

        foreach (var busyFlag in BusyFlags)
        {
            conditions.Add
            (
                CreateCondition
                (
                    "GameCondition",
                    new JsonObject
                    {
                        ["Flag"]           = busyFlag.ToString(),
                        ["ComparisonType"] = nameof(PresenceComparisonType.NotHas)
                    }
                )
            );
        }

        return new JsonObject
        {
            ["Version"]         = 3,
            ["Conditions"]      = conditions,
            ["RelationType"]    = nameof(ConditionRelationType.And),
            ["ExecuteType"]     = nameof(ConditionExecuteType.Wait),
            ["MinExecuteCount"] = 1,
            ["MaxExecuteCount"] = 1,
            ["IntervalMs"]      = 0,
            ["Negate"]          = false
        };
    }

    private static JsonObject CreateRepeatSelectCondition
    (
        JsonObject selector
    ) =>
        new()
        {
            ["Version"] = 3,
            ["Conditions"] = new JsonArray
            (
                CreateCondition
                (
                    "HasSpecificTarget",
                    new JsonObject
                    {
                        ["ComparisonType"] = nameof(PresenceComparisonType.Has),
                        ["Selector"]       = selector.DeepClone()
                    }
                )
            ),
            ["RelationType"]    = nameof(ConditionRelationType.And),
            ["ExecuteType"]     = nameof(ConditionExecuteType.Repeat),
            ["MinExecuteCount"] = 1,
            ["MaxExecuteCount"] = 0,
            ["IntervalMs"]      = 100,
            ["Negate"]          = false
        };

    private static JsonObject CreateWaitGateAction
    (
        JsonObject conditionCollection
    ) =>
        CreateAction(ExecuteActionKind.Wait, new JsonObject { ["Milliseconds"] = 0, ["Condition"] = conditionCollection });

    private static JsonObject CreateSingleCondition
    (
        string     kind,
        JsonObject payload
    ) =>
        new()
        {
            ["Version"]         = 3,
            ["Conditions"]      = new JsonArray(CreateCondition(kind, payload)),
            ["RelationType"]    = nameof(ConditionRelationType.And),
            ["ExecuteType"]     = nameof(ConditionExecuteType.Wait),
            ["MinExecuteCount"] = 1,
            ["MaxExecuteCount"] = 1,
            ["IntervalMs"]      = 0,
            ["Negate"]          = false
        };

    private static JsonObject CreateCondition
    (
        string     kind,
        JsonObject payload
    )
    {
        var result = new JsonObject
        {
            ["Version"] = 3,
            ["Kind"]    = kind
        };

        foreach (var (key, value) in payload)
            result[key] = value?.DeepClone();

        return result;
    }

    private static JsonObject CreateAction
    (
        ExecuteActionKind kind,
        JsonObject        payload
    )
    {
        var result = new JsonObject
        {
            ["Version"]   = 1,
            ["Kind"]      = kind.ToString(),
            ["Condition"] = CreateEmptyConditionCollection()
        };

        foreach (var (key, value) in payload)
            result[key] = value?.DeepClone();

        return result;
    }

    private static JsonObject CreateEmptyConditionCollection() =>
        new()
        {
            ["Version"]         = 3,
            ["Conditions"]      = new JsonArray(),
            ["RelationType"]    = nameof(ConditionRelationType.And),
            ["ExecuteType"]     = nameof(ConditionExecuteType.Wait),
            ["MinExecuteCount"] = 1,
            ["MaxExecuteCount"] = 1,
            ["IntervalMs"]      = 0,
            ["Negate"]          = false
        };
}
