using System.Threading.Tasks;

public class SwitchCommand : CombatCommand
{
    public SwitchCommand(CombatController controller, SBattleContext ctx) : base(controller, ctx) { }
    public override async Task Execute(SBattleContext ctx)
    {
        if (Actor.Status == MonsterStatus.Active)
        {
            Context.Queue.EnqueueLast(async _ => await Actor.ActiveAnimation("SwitchOut"));
        }
        Context.Queue.EnqueueLast(() =>
        {
            Controller.TurnOrder[Controller.TurnOrder.IndexOf(Actor)] = Context.Monster;
            Actor.SwitchMonster(Context.Monster);
            // Context.Actor = Context.Monster;
        });
        if (Actor.IsPlayerMonster)
        {
            Context.Queue.EnqueueLast(new SpawnMonsterAction(Actor));
        }
        else
        {
            Context.Queue.EnqueueLast(() => { Actor.SetMonsterActive(true); });
            if (Actor.Status == MonsterStatus.Dead) ctx.Queue.EnqueueLast(async _ => await Actor.ActiveAnimation("SwitchIn"));
            else ctx.Queue.EnqueueLast(async _ => await Actor.ActiveAnimation("Appear"));
        }
        await Context.Queue.RunUntilEmpty(Context);
    }
}