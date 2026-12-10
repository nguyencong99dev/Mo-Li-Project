using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class CombatPlayerState : CombatState
{
    public CombatPlayerState(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }

    public override async Task EnterState(SBattleContext ctx)
    {
        CombatSubState current = null;
        while ((current = ResolveSubState(current, Context)) != null)
        {
            await current.Execute();
            Context = current.Context;
        }
        Context.Actor = Actor;
        await Controller.ChangeState(new CombatExcuteState(Controller, Context));
    }
    public override async Task UpdateState() { }
    public override async Task ExitState()
    {
        Debug.Log("Player State End");
        foreach (CombatSlotMonster monster in TurnOrder)
        {
            monster.SetTargetActive(false);
            // monster.IsSelected = false;
        }
        await Task.CompletedTask;
    }
    CombatSubState ResolveSubState(CombatSubState current, SBattleContext ctx) => ctx switch
    {
        { Action: ActionType.None } => current as SelectSubStateAction ?? new SelectSubStateAction(this, ctx),
        { Target: null } => current as SelectTargetSubStateAction ?? new SelectTargetSubStateAction(this, ctx),
        { Confirm: false } => current as ConfirmActionSubStateAction ?? new ConfirmActionSubStateAction(this, ctx),
        _ => null
    };
}