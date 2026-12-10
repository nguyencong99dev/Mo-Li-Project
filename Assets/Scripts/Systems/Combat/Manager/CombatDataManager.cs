using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatDataManager : MonoBehaviour
{
    [HideInInspector]
    public List<CombatSlotMonster> SlotPlayerParty = new();
    [HideInInspector]
    public List<CombatSlotMonster> SlotEnemyParty = new();
    [HideInInspector]
    public List<CombatSlotMonster> TurnOrder = new();
    [HideInInspector]
    public List<ItemData> Inventory = new();
    void OnEnable()
    {
        EventBus<SPlayerParty>.Subscribe(InitPlayerParty);
        EventBus<SEncounterMonster>.Subscribe(InitEnemyParty);
        EventBus<SInventory>.Subscribe(InitInventory);
    }
    void OnDisable()
    {
        EventBus<SPlayerParty>.Unsubscribe(InitPlayerParty);
        EventBus<SEncounterMonster>.Unsubscribe(InitEnemyParty);
        EventBus<SInventory>.Unsubscribe(InitInventory);
    }
    public void InitPlayerParty(SPlayerParty data)
    {
        SlotPlayerParty.Clear();
        foreach (var monster in data.Party)
        {
            CombatSlotMonster monsterSlot = new(monster,true);
            SlotPlayerParty.Add(monsterSlot);
        }
        TurnOrder.Add(SlotPlayerParty[0]);
    }
    public void InitEnemyParty(SEncounterMonster data)
    {
        SlotEnemyParty.Clear();
        foreach (var monster in data.Party)
        {
            CombatSlotMonster monsterSlot = new(monster);
            SlotEnemyParty.Add(monsterSlot);
        }
        TurnOrder.Add(SlotEnemyParty[0]);
    }
    public void InitInventory(SInventory data)
    {
        Inventory = data.Inventory;
    }
}