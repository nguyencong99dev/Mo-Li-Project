using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class AttackMovementAction : ICombatAction
{
    private readonly Transform _actor, _target;
    private const float _goTime = 0.5f, _backTime = 0.5f, _topDistance = 0.8f;
    public AttackMovementAction(Transform actor, Transform target)
    {
        _actor = actor;
        _target = target;
    }
    public async Task ExecuteAsync(SBattleContext ctx)
    {
        Vector3 origin = _actor.position;
        Vector3 dir = (_target.position - origin).normalized;
        Vector3 hitPos = _target.position - dir * _topDistance;   // dừng trước target, không đè lên

        if (origin != hitPos)
        {
            await CombatCalculator.MoveAsync(_actor, origin, hitPos, _goTime);

            await CombatCalculator.MoveAsync(_actor, hitPos, origin, _backTime);
        }
        await Task.CompletedTask;
    }
}
public class SpawnMonsterAction : ICombatAction
{
    private readonly CombatSlotMonster _target;
    private SOItem _itemThrow;
    private const string ITEM_THROW = "item_009";
    private FloatingItem floatingItem;
    public SpawnMonsterAction(CombatSlotMonster target)
    {
        _itemThrow = ManagerAssets.Instance.ItemDB.GetById(ITEM_THROW);
        _target = target;
    }
    public async Task ExecuteAsync(SBattleContext ctx)
    {
        ctx.Queue.EnqueueLast(async _ =>
        {
            floatingItem = await CombatVFXManager.Instance.PlayAsyncProjectile(t: _target.transform, item: _itemThrow);
        });
        ctx.Queue.EnqueueLast(() => { _target.SetMonsterActive(true); });
        ctx.Queue.EnqueueLast(new DelegateAction(async _ =>
        {
            await floatingItem.PlayAnimation("Hit");
        }));
        if(_target.Status == MonsterStatus.Dead)  ctx.Queue.EnqueueLast(async _ => await _target.ActiveAnimation("SwitchIn"));
        else  ctx.Queue.EnqueueLast(async _ => await _target.ActiveAnimation("Appear"));
        ctx.Queue.EnqueueLast(new DelegateAction(async _ =>
        {
            floatingItem.TriggerAnimator("Succeeded");
            CombatVFXManager.Instance.ReleaseItem(floatingItem);
        }));
    }
}
public class SpawnDialogueAction : ICombatAction
{
    private readonly Transform _target;
    private readonly AnimationClip _vfx;
    private readonly string _floatText;
    public SpawnDialogueAction(Transform target, AnimationClip vfx = null, string floatText = null)
    {

        _target = target;
        _vfx = vfx;
        _floatText = floatText;
    }
    public async Task ExecuteAsync(SBattleContext ctx)
    {
        var playVFX = CombatVFXManager.Instance.PlayAsyncVFX(_target, _vfx);
        var playText = CombatVFXManager.Instance.PlayAsyncFloatText(_target, _floatText);
        await Task.WhenAll(playVFX, playText);
    }
}


public class ApplyDamageAction : ICombatAction
{
    private readonly CombatSlotMonster _actor;
    private readonly CombatSlotMonster _target;
    private readonly EffectContext _effect;
    public ApplyDamageAction(CombatSlotMonster actor, CombatSlotMonster target, EffectContext effect)
    { _actor = actor; _target = target; _effect = effect; }

    public async Task ExecuteAsync(SBattleContext ctx)
    {
        float lastHP = _target.CurrentHP;
        _effect.payload.Apply(_actor, _target);
        float damage = Mathf.Abs(lastHP - _target.CurrentHP);
        ctx.Queue.EnqueueParallel(
            new SpawnDialogueAction(_target.transform, vfx: _effect.Effect.AnimationClip),
            new SpawnDialogueAction(_target.transform, floatText: damage.ToString()),
            new DelegateAction(async _ => await _target.ActiveAnimation("TakeDame")),
            new DelegateAction(() => _target.CheckEffectDuration(_effect))
        );
        if (_target.Status == MonsterStatus.Dead)
        {
            ctx.Queue.EnqueueLast(async _ =>
            {
                await _target.ActiveAnimation("Death");
                await Task.Delay(2000);
                _target.CheckStatusMonster();
            });
        }
    }
}
public class DelegateAction : ICombatAction
{
    readonly Func<SBattleContext, Task> _run;
    public DelegateAction(Func<SBattleContext, Task> run) => _run = run;
    public DelegateAction(Action run) : this(_ => { run(); return Task.CompletedTask; }) { }
    public Task ExecuteAsync(SBattleContext ctx) => _run(ctx);
}