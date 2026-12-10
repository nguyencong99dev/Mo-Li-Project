using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatResultSlotItem : MonoBehaviour
{
    [SerializeField] Image Image;
    [SerializeField] TextMeshProUGUI Name;
    [SerializeField] TextMeshProUGUI Quatity;
    public void Setup(SOItem item, int qty)
    {
        if (item == null) return;
        Image.sprite = item.image;
        Name.text = item.name;
        Quatity.SetText(qty.ToString(), qty);
    }
}