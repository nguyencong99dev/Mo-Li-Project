using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class CombatController : MonoBehaviour
{
    [SerializeField] CombatDataManager DataManager;
    public List<CombatSlotMonster> TurnOrder => DataManager.TurnOrder;
    public List<CombatSlotMonster> PlayerParty => DataManager.SlotPlayerParty;
    public List<CombatSlotMonster> EnemyParty  => DataManager.SlotEnemyParty;
    public SBattleContext BattleContext = new();
    public CombatState _currentState;
    private CombatState LastState;
    private int CurrentTurnIndex = -1;
    public BattleReward BattleReward = new();
    async void Awake()
    {
        DataManager.TurnOrder.OrderBy(m => m.Speed).ToList();
        var Queue = new ActionQueue();
        BattleContext.Queue = Queue;
        foreach (var monter in PlayerParty)
        {
            monter.OnCheckStatusMonster += TryToLoseBattle;
        }
        foreach (var monter in EnemyParty)
        {
            monter.OnCheckStatusMonster += TryToWinBattle;
        }
        await ChangeState(new CombatStartState(this, BattleContext));
    }
    void Update()
    {
        // _currentState?.UpdateState();
    }
    public async Task ChangeState(CombatState newState)
    {
        LastState = _currentState;
        _currentState?.ExitState();
        if (_currentState is CombatEndState) return;
        _currentState = newState;
        await _currentState?.EnterState(BattleContext);
    }
    public void HandleChangeScene()
    {
        StartCoroutine(ManagerScene.Instance.LoadScene("World"));
        // SSaveData saveData = new();
        // foreach (var monter in PlayerMonster)
        // {
        //     saveData.saveData._party.PartyMembers.Add(new MonsterData
        //     {
        //         ID = monter.Monster.ID,
        //         _level = monter.Level,
        //         _exp = monter.CurrentExp,
        //         _currentHP = monter.CurrentHP,
        //         _currentMP = monter.CurrentMP,
        //     });

        // }
        // // foreach (var it in e.Monster.ItemDropTable)
        // // {
        // //     saveData.saveData._inventory.Inventory.Add(new ItemData
        // //     {
        // //         ItemId = monter.Monster.ID,
        // //         Quantity = 1
        // //     });
        // // }
    }
    public CombatSlotMonster CaculatorNextActor()
    {
        CurrentTurnIndex = (CurrentTurnIndex + 1) % TurnOrder.Count;
        return TurnOrder[CurrentTurnIndex];
    }
    public async void TryToLoseBattle()
    {
        var ActiveMonster = PlayerParty.Find(m => m.Status == MonsterStatus.Active);
        if (ActiveMonster == null)
        {
            BattleContext.Result = BattleResult.Lose;
            await ChangeState(new CombatEndState(this, BattleContext));
        }
    }
    public async void TryToWinBattle()
    {
        var ActiveMonster = EnemyParty.Find(m => m.Status == MonsterStatus.Active);
        if (ActiveMonster == null)
        {
            BattleReward = CombatCalculator.CalculateReward(DataManager.SlotEnemyParty, DataManager.SlotPlayerParty);
            BattleContext.Result = BattleResult.Win;
            await ChangeState(new CombatEndState(this, BattleContext));
        }
    }

}
