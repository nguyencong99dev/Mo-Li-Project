using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatPanelSkill : MonoBehaviour
{
    [SerializeField] CombatSlotSkill CombatSlotSkill;
    [SerializeField] Transform SkillPanel;
    [SerializeField] Button CancelButton;
    [SerializeField] GameObject ButtonPanel;
    [SerializeField] private int poolSize = 5;
    private List<CombatSlotSkill> CurrentSlots = new();
    private GenericObjectPool<CombatSlotSkill> _poolSlotSkill;
    private void Start()
    {
        CancelButton.onClick.AddListener(HandleCancelButton);
    }
    public void InitSkill(List<SOSkill> _skills, bool isPlayerTurn = false)
    {
        _poolSlotSkill ??= new GenericObjectPool<CombatSlotSkill>(CombatSlotSkill, SkillPanel, poolSize);
        if (isPlayerTurn == false) return;
        foreach (var slot in CurrentSlots)
        {
            slot.OnCombatSkillChanged -= HandleSelection; // Hủy đăng ký event để tránh lỗi gọi trùng lặp
            _poolSlotSkill.Release(slot);
        }
        CurrentSlots.Clear();
        foreach (SOSkill skill in _skills)
        {
            CombatSlotSkill slotCombatSkill = _poolSlotSkill.Get();
            slotCombatSkill.OnCombatSkillChanged += HandleSelection;
            slotCombatSkill.SetSkillValue(skill);
            CurrentSlots.Add(slotCombatSkill);
        }
    }
    private void HandleSelection(CombatSlotSkill skill)
    {
        EventBus<SBattleContext>.Publish(new SBattleContext
        {
            Action = ActionType.Skill,
            Skill = skill.SkillData,
        });
        HandleCancelButton();
    }
    private void HandleCancelButton()
    {
        gameObject.SetActive(false);
        ButtonPanel.SetActive(true);
    }
}