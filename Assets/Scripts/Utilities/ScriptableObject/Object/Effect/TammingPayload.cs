using System;
using System.Threading.Tasks;
using UnityEngine;


[Serializable]
public class TammingPayload : EffectPayload
{
    public float canHitPercent;
    public override bool CanApply(CombatSlotMonster a = null, CombatSlotMonster t = null)
    {
        float CapturedPer = ( 3 * t.MaxHP - 2 * t.CurrentHP ) / 3 * t.MaxHP;
        float RandomRoll = UnityEngine.Random.Range(0f, 75f);
        float FinalPer = CapturedPer * canHitPercent;
        if (RandomRoll <= FinalPer) return true;
        return false;
    }
    public override void Apply(CombatSlotMonster a = null, CombatSlotMonster t = null)
    {
        t.Capture();
    }
}