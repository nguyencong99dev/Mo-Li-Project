using System;
using System.Threading.Tasks;
using UnityEngine;

public class CaptureCommand : CombatCommand
{
    public CaptureCommand(CombatController controller, SBattleContext ctx) : base(controller, ctx) { }
    public event Action<bool> IsCaptured;
    public override async Task Execute(SBattleContext ctx)
    {
        var floatingItem = await CombatVFXManager.Instance.PlayAsyncProjectile(t: Target.transform, item: Context.Item);
        foreach (var e in Context.Item._effects)
        {
            if (e.payload is TammingPayload tamming)
            {
                Context.Queue.EnqueueParallel(
                    new DelegateAction(async _ => await Target.ActiveAnimation("React")),
                    new DelegateAction(async _ => floatingItem.TriggerAnimator("Hit"))
                );
                Context.Queue.EnqueueLast(
                    new DelegateAction(async _ =>
                    {
                        floatingItem.TriggerAnimator("Start");
                        await Task.Delay(4000);
                    })
                );

                if (tamming.CanApply(t: Target))
                {
                    Context.Queue.EnqueueParallel(new DelegateAction(async _ =>
                        {
                            // floatingItem.OnCaptureEvent();
                            floatingItem.TriggerAnimator("Succeeded");
                            // await Task.Delay(1000);

                            floatingItem.TriggerAnimator("Exit");
                            CombatVFXManager.Instance.ReleaseItem(floatingItem);
                            await Target.ActiveAnimation("Accepted");
                            tamming.Apply(t: Target);
                            Target.CheckStatusMonster();
                        }),
                        new SpawnDialogueAction(Target.transform, floatText: "Succeeded")
                    );
                }
                else Context.Queue.EnqueueParallel(new DelegateAction(async _ =>{
                        await Target.ActiveAnimation("Denied");
                        CombatVFXManager.Instance.ReleaseItem(floatingItem);
                    }),
                    new SpawnDialogueAction(Target.transform, floatText: "Failed"));
                }
        }
        await Context.Queue.RunUntilEmpty(Context);
    }
}