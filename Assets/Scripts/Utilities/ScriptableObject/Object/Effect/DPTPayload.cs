using UnityEngine;
using System;
using System.Threading.Tasks;

[Serializable]
public class DPTPayload : EffectPayload
{
    public int duration;
    public float damagePerTurn;
    public float canHitPercent;
    public override bool CanApply(CombatSlotMonster a, CombatSlotMonster t)
    {
        var randomRoll = UnityEngine.Random.Range(0f, 100f);
        if (randomRoll <= canHitPercent) return true;
        return false;
    }
    public override void Apply(CombatSlotMonster a, CombatSlotMonster t)
    {
        t.TakeDame(a.Monster.ID, damagePerTurn);
    }

}