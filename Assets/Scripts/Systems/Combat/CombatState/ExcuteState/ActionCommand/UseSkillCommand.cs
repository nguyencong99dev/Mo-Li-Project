using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CastSkillCommand : CombatCommand
{
    public CastSkillCommand(CombatController ctrl, SBattleContext ctx) : base(ctrl, ctx) { }
    public override async Task Execute(SBattleContext ctx)
    {
        Context.Queue.EnqueueParallel(
            new AttackMovementAction(Actor.transform, Target.transform),
            new DelegateAction(() => Actor.CastSkill(Context.Skill.mpCost)));

        Context.Queue.EnqueueLast(new SpawnDialogueAction(
            Target.transform, vfx: Context.Skill.AnimationClip));

        foreach (var e in Context.Skill._effects)
        {
            if (!e.payload.CanApply(Actor, Target)) continue;

            if (!e.Effect.CanAddEffect) Context.Queue.EnqueueLast(new ApplyDamageAction(Actor, Target, e));
            else
            {
                Context.Queue.EnqueueLast(new SpawnDialogueAction(Target.transform, vfx: e.Effect.AnimationClip));
                Context.Queue.EnqueueLast(new DelegateAction(() => Target.CheckEffectDuration(e)));
            }
        }
        await Context.Queue.RunUntilEmpty(Context);
    }
}