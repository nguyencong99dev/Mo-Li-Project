using System;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatSlotItem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI itemQty;
    [SerializeField] Button button;
    public event Action<SOItem> OnCombatItemChanged;
    public void SetValueData(SOItem itemdata, int quantity)
    {
        itemName.text = itemdata.itemName;
        itemQty.SetText(quantity.ToString(), quantity);
        button.onClick.AddListener(() => OnCombatItemChanged?.Invoke(itemdata));
    }
}