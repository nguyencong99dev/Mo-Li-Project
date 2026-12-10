
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CombatUIManager : MonoBehaviour
{
    [SerializeField] CombatDataManager DataManager;
    [SerializeField] CombatPanelSkill PanelSkill;
    [SerializeField] CombatPanelInventory PanelInventory;
    [SerializeField] CombatPanelParty PanelPlayerParty;
    [SerializeField] CombatPanelMonster PlayerSlot;
    [SerializeField] CombatPanelMonster EnemySlot;
    [SerializeField] CombatResultHUD NotificationPanel;
    [SerializeField] Button AttackBtn;
    [SerializeField] Button PartyBtn;
    [SerializeField] Button ItemBtn;
    [SerializeField] Button FleeBtn;
    [SerializeField] GameObject ButtonPanel;
    private void Awake()
    {
        AttackBtn.onClick.AddListener(HandleAttackButton);
        ItemBtn.onClick.AddListener(HandleItemButton);
        PartyBtn.onClick.AddListener(HandlePartyButton);
        foreach (var monster in DataManager.TurnOrder)
        {
            if (monster.IsPlayerMonster) PlayerSlot.InitParty(monster);
            else EnemySlot.InitParty(monster);
        }
        foreach (var enemyMonster in DataManager.SlotEnemyParty)
        {
            enemyMonster.OnMonsterSwitch += HandleSwitchMonster;
        }
        foreach (var partyMonster in DataManager.SlotPlayerParty)
        {
            partyMonster.OnMonsterSwitch += HandleSwitchMonster;
        }
    }
    private void OnEnable()
    {
        EventBus<SCombatState>.Subscribe(HandleCombatState);
    }
    private void OnDisable()
    {
        EventBus<SCombatState>.Unsubscribe(HandleCombatState);
    }
    private async void HandleCombatState(SCombatState e)
    {
        ButtonPanel.SetActive(false);
        if (e.State == BattleState.ExecuteAction) return;
        NotificationPanel.gameObject.SetActive(true);
        if (e.State == BattleState.BattleEnd)
        {
            NotificationPanel.HandleEndBattle(DataManager.SlotPlayerParty, PlayerSlot.CombatMonster, e);
            return;
        }
        else NotificationPanel.CheckStateHUD(e.State);
        await Task.Delay(2000);
        NotificationPanel.gameObject.SetActive(false);
        if (e.State != BattleState.PlayerTurn) return;
        ButtonPanel.SetActive(true);
        if (PlayerSlot.CombatMonster.Status == MonsterStatus.Dead) AttackBtn.interactable = false;
    }

    private async void HandleSwitchMonster(CombatSlotMonster e)
    {
        if (e.IsPlayerMonster)
        {
            AttackBtn.interactable = true;
            PanelPlayerParty.gameObject.SetActive(false);
            PlayerSlot.InitParty(e);
        }
        else
        {
            EnemySlot.InitParty(e);
        }
    }
    private void HandleAttackButton()
    {
        PanelSkill.InitSkill(PlayerSlot.CombatMonster.GetMonsterSkill(), true);
        PanelSkill.gameObject.SetActive(true);
        ButtonPanel.SetActive(false);
    }
    private void HandleItemButton()
    {
        PanelInventory.InitInventoryItem(DataManager.Inventory);
        PanelInventory.gameObject.SetActive(true);
        ButtonPanel.SetActive(false);
    }
    private void HandlePartyButton()
    {
        
        PanelPlayerParty.InitMonster(DataManager.SlotPlayerParty, PlayerSlot.CombatMonster, true);
        PanelPlayerParty.gameObject.SetActive(true);
        ButtonPanel.SetActive(false);
    }
    private void OnDestroy()
    {
        AttackBtn.onClick.RemoveListener(HandleAttackButton);
        ItemBtn.onClick.RemoveListener(HandleItemButton);
        PartyBtn.onClick.RemoveListener(HandleItemButton);
    }
}