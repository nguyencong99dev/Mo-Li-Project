using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatSlotParty : MonoBehaviour
{
    [SerializeField] Image MonsterImage;
    [SerializeField] TextMeshProUGUI MonsterName;
    [SerializeField] TextMeshProUGUI MonsterLevel;
    [SerializeField] Button MonsterBtn;
    [SerializeField] Slider HPBar;
    [SerializeField] Slider MPBar;
    [SerializeField] GameObject StatusPanel;
    [SerializeField] GameObject EmptyPanel;
    public event Action<CombatSlotParty> OnCombatMonsterChanged;
    public CombatSlotMonster Monster;
    public void Setup(CombatSlotMonster monster)
    {
        if (monster == null)
        {
            EmptyPanel.SetActive(true);
            StatusPanel.SetActive(false);
            return;
        }
        Monster = monster;
        EmptyPanel.SetActive(false);
        StatusPanel.SetActive(true);
        OnHpChanged(monster.CurrentHP, monster.MaxHP);
        OnMpChanged(monster.CurrentMP, monster.MaxMP);

        monster.OnHPChanged += OnHpChanged;
        monster.OnMPChanged += OnMpChanged;

        if (MonsterBtn != null)
        {
            MonsterBtn.onClick.RemoveListener(HandleClick);
            MonsterBtn.onClick.AddListener(HandleClick);
        }

        MonsterImage.sprite = monster.Monster.FrontImage;
        MonsterName.text = monster.Monster.Name;
        MonsterLevel.SetText(monster.Level.ToString(), monster.Level);
        if (monster.Status == MonsterStatus.Dead)
        {
            gameObject.GetComponent<Image>().color = new Color(r: 87, g: 87, b: 87);
            MonsterBtn.interactable = false;
        }
    }
    private void HandleClick() => OnCombatMonsterChanged?.Invoke(this);

    private void OnHpChanged(float current, float max)
    {
        if (HPBar == null) return;
        HPBar.maxValue = max;
        HPBar.value = current;

    }
    private void OnMpChanged(float current, float max)
    {
        if (MPBar == null) return;
        MPBar.maxValue = max;
        MPBar.value = current;
    }
}
