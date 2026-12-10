using System;
using System.Threading.Tasks;
using UnityEngine;


[Serializable]
public class RestorePayload : EffectPayload
{
    public float amount;
    public override bool CanApply(CombatSlotMonster a, CombatSlotMonster t)
    {
        return true;
    }
    public override void Apply(CombatSlotMonster a, CombatSlotMonster t)
    {
        a.RestoreHP(amount);
    }
}