using System;
using System.Threading.Tasks;

public abstract class CombatSubState
{
    public CombatPlayerState CombatPlayerState;
    public SBattleContext Context;
    public CombatSubState(CombatPlayerState state, SBattleContext ctx)
    {
        CombatPlayerState = state;
        Context = ctx;
    }
    public abstract Task<SubStateStatus> Execute();
    public void SetAction(SBattleContext action)
    {
        Context.Action  = action.Action;
        Context.Item    = action.Item != null ? action.Item : null;
        Context.Skill   = action.Skill != null ? action.Skill : null;
        Context.Monster = action.Monster ?? null;
    }
    public void ApplyInput(SBattleContext input)
    {
        if (input.Action != ActionType.None)
        {
            bool actionChanged = Context.Action != input.Action ||
                Context.Item != input.Item ||
                Context.Skill != input.Skill || Context.Monster != input.Monster;

            SetAction(input);
            if (actionChanged)
            {
                Context.Target = null;
                Context.Confirm = false;
            }
        }

        if (input.Target != null)
        {
            if (Context.Target != input.Target)
            {
                Context.Confirm = false;
            }

            Context.Target = input.Target;
        }
        
        if (input.Confirm && Context.Target != null)
        {
            Context.Confirm = true;
        }
    }
    public void ShowTargetUI(TargetType targetType)
    {
        foreach (CombatSlotMonster monster in CombatPlayerState.TurnOrder)
        {
            monster.SetTargetActive(false);
            if (monster == null) continue;
            bool canBeTargeted = CombatCalculator.IsValidTarget(monster, targetType);
            monster.SetTargetActive(canBeTargeted);
        }
    }

}