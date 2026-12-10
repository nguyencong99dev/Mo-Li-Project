using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CombatExcuteState : CombatState
{
    public CombatExcuteState(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }

    public override async Task EnterState(SBattleContext ctx)
    {
        UnityEngine.Debug.Log("Action State Start");

        EventBus<SCombatState>.Publish(new SCombatState
        {
            State = SetEventState(this)
        });

        CombatCommand Command = ToCommand(Controller, Context);

        await Command.Execute(Context);

        await Controller.ChangeState(new CombatCheckSate(Controller, Context));
    }
    public override async Task UpdateState() { }
    public override async Task ExitState()
    {
        UnityEngine.Debug.Log("Action State End");
    }
    public CombatCommand ToCommand(CombatController controller, SBattleContext ctx)
    {
        switch (ctx.Action)
        {
            case ActionType.Skill: return new CastSkillCommand(controller, ctx);
            case ActionType.Item:
                var ActionTimming = ctx.Item._effects.Exists((e) => e.payload is TammingPayload);
                if (ctx.Action == ActionType.Item && ActionTimming) return new CaptureCommand(controller, ctx);
                else return new UseItemCommand(controller, ctx);
            case ActionType.Switch: return new SwitchCommand(controller, ctx);
            case ActionType.Flee: return new FleeCommand(controller, ctx);
            default: throw new System.ArgumentOutOfRangeException($"Chưa cấu hình Command cho {ctx.Action}");
        }
    }
}