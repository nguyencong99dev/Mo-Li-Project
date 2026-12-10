using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public abstract class CombatState
{
    protected CombatController Controller;
    protected SBattleContext Context;
    public SCombatState StateAction;
    public CombatSlotMonster Actor => Context.Actor;
    public CombatSlotMonster Target => Context.Target;
    public List<CombatSlotMonster> TurnOrder => Controller.TurnOrder;
    public CombatState(CombatController ctrl, SBattleContext ctx)
    {
        Controller = ctrl;
        Context = ctx;
    }
    public virtual Task EnterState(SBattleContext ctx)
    {

        return Task.CompletedTask;
    }
    public abstract Task UpdateState();
    public abstract Task ExitState();

    public BattleState SetEventState(CombatState state)
    {
        return state switch
        {
            CombatStartState => BattleState.BattleStart,
            CombatPlayerState => BattleState.PlayerTurn,
            CombatEnemyState => BattleState.EnemyTurn,
            CombatExcuteState => BattleState.ExecuteAction,
            CombatEndState => BattleState.BattleEnd,
            _ => BattleState.CheckBattleEnd,
        };
    }
}