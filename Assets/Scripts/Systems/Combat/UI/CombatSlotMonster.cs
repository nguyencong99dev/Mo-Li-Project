using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CombatSlotMonster : MonsterStats
{
    public MonsterStatus Status;
    public HashSet<string> DameContributors = new();
    public bool IsPlayerMonster;
    public Transform transform;
    public List<EffectEntry> ActiveEffects = new();
    public event Action<bool> IsMonsterActive;
    public event Action<bool> IsMonsterSelected;
    public event Action<EffectContext, ActionState> OnEffectStatusChange;
    public event Action<CombatSlotMonster> OnMonsterSwitch;
    public event Action OnCheckStatusMonster;
    public event Func<string, Task> TriggerAnimtion;
    public List<SOSkill> GetMonsterSkill() => Monster.Skills.Count > 0 ? Monster.Skills : null;
    public float GetMonsterExp() => CurrentExp;
    public CombatSlotMonster(MonsterData data, bool isPlayerMonster = false)
    {
        this.Monster = ManagerAssets.Instance.MonsterDB.GetById(data.ID);
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(data), this);
        IsPlayerMonster = isPlayerMonster;
    }
    public async Task TakeDame(string contributor, float amount)
    {
        if (amount > 0)
        {
            DameContributors.Add(contributor);
            CurrentHP = Math.Max(CurrentHP - amount, 0);
        }
        if (CurrentHP <= 0)
        {
            Status = MonsterStatus.Dead;
        }
    }
    public void RestoreHP(float amount)
    {
        CurrentHP = Math.Min(CurrentHP + amount, MaxHP);
    }
    public void CastSkill(float amount)
    {
        CurrentMP = Math.Max(CurrentMP - amount, 0);
    }
    public void AddExp(float amount)
    {
        CurrentExp = Math.Min(CurrentExp + amount, MaxExp);
        if (CurrentExp >= MaxExp)
        {
            Level++;
            CurrentExp = 0;
        }
    }

    public void Capture()
    {
        Status = MonsterStatus.Captured;
    }
    public void AddEffect(EffectContext e)
    {
        var existing = ActiveEffects.Find(x => x._effect.Effect.EffectId == e.Effect.EffectId);
        if (existing._effect != null)
        {
            existing._turnsRemaining = e.payload is DPTPayload p ? p.duration : 0;
        }
        else
        {
            var newEffect = new EffectEntry(e, e.payload is DPTPayload p ? p.duration : 0);
            ActiveEffects.Add(newEffect);
            OnEffectStatusChange?.Invoke(newEffect._effect, ActionState.Add);
        }
    }
    public void CheckEffectDuration(EffectContext e)
    {
        var existing = ActiveEffects.Find(x => x._effect.Effect.EffectId == e.Effect.EffectId);
        if (existing._effect != null)
        {
            existing._turnsRemaining--;
            if (existing._turnsRemaining <= 0)
            {
                ActiveEffects.Remove(existing);
                OnEffectStatusChange?.Invoke(existing._effect, ActionState.Remove);
            }
        }
    }
    public async Task ActiveAnimation(string a) => await TriggerAnimtion?.Invoke(a);
    public void SetTargetActive(bool r) => IsMonsterSelected?.Invoke(r);
    public void SetMonsterActive(bool r) => IsMonsterActive?.Invoke(r);
    public void SwitchMonster(CombatSlotMonster a) => OnMonsterSwitch?.Invoke(a);
    public void CheckStatusMonster() => OnCheckStatusMonster?.Invoke();
}