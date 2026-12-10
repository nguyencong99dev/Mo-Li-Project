using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatPanelInventory : MonoBehaviour
{
    [SerializeField] CombatSlotItem SlotItem;
    [SerializeField] Transform InventoryPanel;
    [SerializeField] Button CancelButton;
    [SerializeField] GameObject ButtonPanel;
    void Awake()
    {
        CancelButton.onClick.AddListener(HandleCancelButton);
    }
    public void InitInventoryItem(List<ItemData> items)
    {
        foreach (var item in items)
        {
            SOItem _soItem = ManagerAssets.Instance.ItemDB.GetById(item.ItemId);
            if (_soItem.type != ItemType.Consumable) continue;
            CombatSlotItem slotCombatItem = Instantiate(SlotItem, InventoryPanel);
            slotCombatItem.OnCombatItemChanged += SetItemSelected;
            slotCombatItem.SetValueData(_soItem, item.qty);
        }
    }
    private void SetItemSelected(SOItem item)
    {
        EventBus<SBattleContext>.Publish(new SBattleContext
        {
            Action = ActionType.Item,
            Item = item,
        });
        HandleCancelButton();
    }
    private void HandleCancelButton()
    {
        gameObject.SetActive(false);
        ButtonPanel.SetActive(true);
    }
}