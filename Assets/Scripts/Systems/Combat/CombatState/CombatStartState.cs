using System.Numerics;
using System.Threading.Tasks;

public class CombatStartState : CombatState
{
    public CombatStartState(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }

    public override async Task EnterState(SBattleContext ctx)
    {

        UnityEngine.Debug.Log("Start State start");
        EventBus<SCombatState>.Publish(new SCombatState
        {
            State = SetEventState(this)
        });

        await Task.Delay(2000);

        Context.Queue.EnqueueLast(() => { TurnOrder.Find(x => !x.IsPlayerMonster).SetMonsterActive(true); });
        if (TurnOrder.Find(x => !x.IsPlayerMonster).Status == MonsterStatus.Dead) ctx.Queue.EnqueueLast(async _ => await TurnOrder.Find(x => !x.IsPlayerMonster).ActiveAnimation("SwitchIn"));
        else ctx.Queue.EnqueueLast(async _ => await TurnOrder.Find(x => !x.IsPlayerMonster).ActiveAnimation("Appear"));

        Context.Queue.EnqueueLast(new SpawnMonsterAction(TurnOrder.Find(x => x.IsPlayerMonster)));

        await Context.Queue.RunUntilEmpty(Context);

        await Controller.ChangeState(new CombatCheckSate(Controller, Context));
    }
    public override async Task UpdateState() { }
    public override async Task ExitState()
    {
        UnityEngine.Debug.Log("Start State end");
        await Task.CompletedTask;
    }

}