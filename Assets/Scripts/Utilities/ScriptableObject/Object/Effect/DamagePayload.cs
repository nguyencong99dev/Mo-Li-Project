using UnityEngine;
using System;
using System.Threading.Tasks;


[Serializable]
public class DamagePayload : EffectPayload
{
    public float damage;

    public override bool CanApply(CombatSlotMonster a, CombatSlotMonster t)
    {
        return true;
    }
    public override void Apply(CombatSlotMonster a, CombatSlotMonster t)
    {
        // symbolize 
        float defend = 10f;
        float finalDamage = damage - defend;

        t.TakeDame(a.Monster.ID, finalDamage);
    }

}