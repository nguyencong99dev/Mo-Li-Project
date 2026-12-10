using System.Threading.Tasks;
using UnityEngine;

public class UseItemCommand : CombatCommand
{
    public UseItemCommand(CombatController controller, SBattleContext ctx) : base(controller, ctx) { }
    public override async Task Execute(SBattleContext ctx)
    {
        var floatingItem = await CombatVFXManager.Instance.PlayAsyncProjectile(t: Target.transform, item: Context.Item);
        foreach (var e in Context.Item._effects)
        {
            Context.Queue.EnqueueLast(async _ => await Target.ActiveAnimation("React"));
            if (!e.payload.CanApply(Actor, Target)) continue;

            if (!e.Effect.CanAddEffect) Context.Queue.EnqueueLast(new ApplyDamageAction(Actor, Target, e));
            else
            {
                Context.Queue.EnqueueParallel(
                    new SpawnDialogueAction( Target.transform, vfx: e.Effect.AnimationClip),
                    new DelegateAction(() => Target.AddEffect(e)
                ));
            }
        }
        await Context.Queue.RunUntilEmpty(Context);
    }
}