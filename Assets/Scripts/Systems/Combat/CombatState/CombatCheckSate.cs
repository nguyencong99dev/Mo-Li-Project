using System.Collections;
using System.Threading.Tasks;

public class CombatCheckSate : CombatState
{
    public CombatCheckSate(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }

    public override async Task EnterState(SBattleContext ctx)
    {
        UnityEngine.Debug.Log("Start Check State");
        
        Context.Clear();

        Context.Actor = Controller.CaculatorNextActor();

        ApplyActiveEffect();

        EventBus<SCombatState>.Publish(new SCombatState
        {
            State = Actor.IsPlayerMonster ? BattleState.PlayerTurn : BattleState.EnemyTurn,
        });

        await Task.Delay(2000);

        if (Actor.IsPlayerMonster)
        {
            UnityEngine.Debug.Log("Player State Start");
            await Controller.ChangeState(new CombatPlayerState(Controller, Context));
        }
        else
        {
            UnityEngine.Debug.Log("Enemy State Start");
            await Controller.ChangeState(new CombatEnemyState(Controller, Context));
        }
    }
    public override async Task UpdateState() { }
    public override async Task ExitState()
    {
        UnityEngine.Debug.Log("End Check State");
        await Task.CompletedTask;
    }
    public async void ApplyActiveEffect()
    {
        if (Actor.ActiveEffects is not null)
        {
            var pending = Context;
            foreach (var e in Actor.ActiveEffects)
            {
                pending.Queue.EnqueueLast(new ApplyDamageAction(Actor, Actor, e._effect));
            }
            await pending.Queue.RunUntilEmpty(pending);
        }
    }
}