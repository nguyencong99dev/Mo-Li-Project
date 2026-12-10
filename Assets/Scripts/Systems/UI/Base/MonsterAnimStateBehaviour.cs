using UnityEngine;

public class MonsterAnimStateBehaviour : StateMachineBehaviour
{
    // public CombatMonsterHUD combatSlot;
    override public void OnStateEnter(Animator a, AnimatorStateInfo i, int l)
    {
        // var combatSlot = a.GetComponentInParent<CombatMonsterHUD>();
        // if (combatSlot) combatSlot.OnAnimationEnd(false);
    }
    override public void OnStateExit(Animator a, AnimatorStateInfo s, int l)
    {
        var combatSlot = a.GetComponentInParent<CombatMonsterHUD>();
        if (combatSlot) combatSlot.OnAnimationEnd(true);
        Debug.Log($"[Death EXIT] {a.name} normalizedTime={s.normalizedTime:F2} " +
                     $"active={a.gameObject.activeInHierarchy}\n{StackTraceUtility.ExtractStackTrace()}");
    }
}
