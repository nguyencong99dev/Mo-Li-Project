using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public struct SBattleContext
{
    public ActionType Action;
    public CombatSlotMonster Actor;
    public CombatSlotMonster Target;
    public SOItem Item;
    public SOSkill Skill;
    public CombatSlotMonster Monster;
    public ActionQueue Queue;
    public bool Confirm;
    public CancellationToken Token;
    public BattleResult Result;
    public void Clear()
    {
        Action = ActionType.None;
        Item = null;
        Skill = null;
        Monster = null;
        Queue.Clear();
        Confirm = false;
        Result = BattleResult.Ongoing;
    }
}
public struct SCombatHUD
{
    public HUDTypeDisplay Type;
    public Transform Actor;
    public Transform Target;
    public string floatText;
    public AnimationClip Vfx;
    public Sprite Image;
}
public struct SCombatState
{
    public BattleState State;
    public BattleResult Result;
    public BattleReward Reward;
    public bool IsFinishAction;
}
public struct SEndBattleConfirm
{
    public bool Confirm;
}
public interface ICombatAction
{
    public Task ExecuteAsync(SBattleContext ctx);

}
public interface IPlayerAction
{
    public Task ExecuteAsync(SBattleContext ctx);
}
public struct EffectEntry
{
    public readonly EffectContext _effect;
    public int _turnsRemaining;
    public EffectEntry(EffectContext effect, int turnsRemaining)
    {
        _effect = effect;
        _turnsRemaining = turnsRemaining;
    }
}
public interface ICombatItem
{
    public SOItem Item { get; }
    public Task WaitForHitFrame();
}
public class BattleReward
{
    public Dictionary<string, int> expByMonsterId = new();
    public Dictionary<SOItem, int> items = new();
}
public struct ExpSnapshot { public float Level; public float Exp, MaxExp; }