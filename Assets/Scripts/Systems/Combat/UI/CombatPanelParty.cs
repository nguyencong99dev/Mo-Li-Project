using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatPanelParty : MonoBehaviour
{
    [SerializeField] CombatSlotParty SlotParty;
    [SerializeField] Transform PartyPanel;
    [SerializeField] Button CancelButton;
    [SerializeField] GameObject ButtonPanel;
    [SerializeField] Button SwapButton;
    [SerializeField] GameObject MainButtonPanel;
    private CombatSlotMonster SelectedMonster;
    private readonly List<CombatSlotParty> CurrentSlots = new();
    private bool IsInit = false;
    void Awake()
    {
        CancelButton.onClick.AddListener(HandleCancelButton);
        SwapButton.onClick.AddListener(HandleSwapButton);
    }

    public void InitMonster( List<CombatSlotMonster> party,CombatSlotMonster activeMonster, bool isPlayerTurn = false )
    {
        if (IsInit == false)
        {
            for (int i = 0; i <= party.Count; i++)
            {
                CombatSlotParty partyMember = Instantiate(SlotParty, PartyPanel);
                CurrentSlots.Add(partyMember);
            }
            IsInit = true;
        }
        ButtonPanel.SetActive(false);
        if (isPlayerTurn == false) return;
        int index = 0;
        foreach (CombatSlotMonster monster in party)
        {
            if (monster == null || activeMonster.Monster.ID == monster.Monster.ID) continue;
            CurrentSlots[index].OnCombatMonsterChanged += HandleSelection;
            CurrentSlots[index].Setup(monster);
            index++;
        }
    }

    private void HandleSelection(CombatSlotParty monster)
    {
        SelectedMonster = monster.Monster;
        ButtonPanel.transform.position = transform.position + Vector3.left * 3.5f;
        ButtonPanel.SetActive(true);
    }

    private void HandleSwapButton()
    {
        if (SelectedMonster == null) return;

        EventBus<SBattleContext>.Publish(new SBattleContext
        {
            Action = ActionType.Switch,
            Monster = SelectedMonster,
        });

        HandleCancelButton();
    }

    private void HandleCancelButton()
    {
        ButtonPanel.SetActive(false);
        gameObject.SetActive(false);
        MainButtonPanel.SetActive(true);
    }
}