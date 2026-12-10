using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatPanelMonster : MonoBehaviour
{
    [SerializeField] CombatMonsterHUD MonsterHUD;
    [SerializeField] CombatMonsterStatHUD MonsterStatHUD;
    [SerializeField] CombatEffectStatus EffectStatus;
    [SerializeField] Transform DisplayMonsterStat;
    public CombatSlotMonster CombatMonster { get; private set; }
    public void InitParty(CombatSlotMonster monster)
    {

        if (monster == null) return;
        else
        {
            CombatMonster = monster;
            CombatMonster.OnEffectStatusChange -= HandleMonsterEffectStatus;
            CombatMonster.IsMonsterSelected -= HandleMonsterSelected;
            CombatMonster.TriggerAnimtion -= HandleActiveAnimation;
            CombatMonster.IsMonsterActive -= HandleActiveMonster;
            MonsterHUD.OnMonsterClick -= HandleMonsterSelection;
        }
        if (MonsterHUD == null) MonsterHUD = new();
        MonsterHUD.Setup(CombatMonster, CombatMonster.IsPlayerMonster);
        MonsterStatHUD.Setup(CombatMonster, CombatMonster.IsPlayerMonster);
        CombatMonster.transform = MonsterHUD.transform;
        MonsterHUD.OnMonsterClick += HandleMonsterSelection;
        CombatMonster.OnEffectStatusChange += HandleMonsterEffectStatus;
        CombatMonster.IsMonsterSelected += HandleMonsterSelected;
        CombatMonster.TriggerAnimtion += HandleActiveAnimation;
        CombatMonster.IsMonsterActive += HandleActiveMonster;
    }
    public void HandleMonsterSelection()
    {
        if (MonsterHUD.IsSelected == false)
        {
            EventBus<SBattleContext>.Publish(new SBattleContext
            {
                Target = CombatMonster,
            });
            MonsterHUD.IsSelected = true;
            return;
        }
        else EventBus<SBattleContext>.Publish(new SBattleContext { Confirm = true });
    }
    public void HandleMonsterEffectStatus(EffectContext ctx, ActionState action)
    {
        if (action == ActionState.Add)
        {
            EffectStatus.AddEffect(ctx);
        }
        else EffectStatus.RemoveEffect(ctx);
    }
    public void HandleActiveMonster(bool r)
    {
        MonsterStatHUD.gameObject.SetActive(r);
        MonsterHUD.gameObject.SetActive(r);
        if (r)
        {
            MonsterHUD.ApplyAnimatorParams();
            MonsterStatHUD.OnHpChanged(CombatMonster.CurrentHP, CombatMonster.MaxHP);
            MonsterStatHUD.OnMpChanged(CombatMonster.CurrentMP, CombatMonster.MaxMP);
        }
    }
    private void HandleMonsterSelected(bool result) => MonsterHUD.SetTargetActive(result);
    private async Task HandleActiveAnimation(string a) => await MonsterHUD.WaitForHitFrame(a);
}