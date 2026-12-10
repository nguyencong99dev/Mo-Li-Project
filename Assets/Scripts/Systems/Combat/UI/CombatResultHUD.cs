using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatResultHUD : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Notif;
    [SerializeField] TextMeshProUGUI Title;
    [SerializeField] CombatResultSlotMonser ActiveSlot;
    [SerializeField] CombatResultSlotMonser PartySlot;
    [SerializeField] CombatResultSlotItem ItemSlot;
    [SerializeField] Transform SlotMonsterParent;
    [SerializeField] Transform SlotItemParent;
    [SerializeField] Button ButtonConfirm;
    private const string VICTORY = "Victory";
    private const string DEFEAT = "Defeat";
    void Awake()
    {
        ButtonConfirm.onClick.AddListener(HandleConfirmButton);
    }
    public void HandleEndBattle(List<CombatSlotMonster> party, CombatSlotMonster activeMonster, SCombatState result)
    {
        Notif.gameObject.SetActive(false);
        transform.GetChild(1).gameObject.SetActive(true);
        Title.text = result.Result == BattleResult.Win ? VICTORY : DEFEAT;

        PlayExp(ActiveSlot, activeMonster, result);

        foreach (CombatSlotMonster monster in party)
        {
            if (monster == null || activeMonster.Monster.ID == monster.Monster.ID) continue;
            PlayExp(Instantiate(PartySlot, SlotMonsterParent), monster, result);
        }

        foreach (KeyValuePair<SOItem, int> item in result.Reward.items)
        {
            CombatResultSlotItem _slot = Instantiate(ItemSlot, SlotItemParent);
            _slot.Setup(item.Key, item.Value);
        }
    }

    void PlayExp(CombatResultSlotMonser slot, CombatSlotMonster monster, SCombatState result)
    {
        float gained = GetMonsterExp(result.Reward, monster);
        var before = new ExpSnapshot { Level = monster.Level, Exp = monster.CurrentExp, MaxExp = monster.MaxExp };
        monster.AddExp(gained);   // model tự cộng EXP và lên cấp; `before` phải chụp TRƯỚC dòng này
        StartCoroutine(slot.Setup(monster, before, gained));
    }
    public void CheckStateHUD(BattleState state)
    {
        Notif.gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(false);
        switch (state)
        {
            case BattleState.BattleStart:
                Notif.text = "Battle Start";
                break;
            case BattleState.PlayerTurn:
                Notif.text = "Player Turn";
                break;
            case BattleState.EnemyTurn:
                Notif.text = "Enemy Turn";
                break;
        }
    }
    public int GetMonsterExp(BattleReward Reward, CombatSlotMonster monster)
    {
        return Reward.expByMonsterId.TryGetValue(monster.Monster.ID, out var exp) ? exp : 0;
    }
    public void HandleConfirmButton()
    {
        EventBus<SEndBattleConfirm>.Publish(new SEndBattleConfirm
        {
            Confirm = true
        });
    }
}
