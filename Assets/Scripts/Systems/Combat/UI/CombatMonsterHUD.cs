using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatMonsterHUD : MonoBehaviour
{
    [SerializeField] private Button TargetButton;
    [SerializeField] private GameObject TargetActive;
    [SerializeField] private Animator MonsterAnimator;
    [SerializeField] private float FillSpeed = 200f;
    public bool IsSelected = false;
    private const string IS_PLAYER_PARTY = "IsPlayerParty";
    public event Action OnMonsterClick;
    private TaskCompletionSource<bool> _tcs;
    public event Action<bool> IsAnimationDone;
    public event Action<MonsterStats, bool> OnMonsterSwitch;
    public bool IsPlayerMonster;
    public void Setup(MonsterStats stats, bool isPlayerMonster)
    {
        if (stats == null) return;
        IsSelected = false;
        IsPlayerMonster = isPlayerMonster;
        if (TargetButton != null)
        {
            TargetButton.onClick.RemoveAllListeners();
            TargetButton.onClick.AddListener(() => OnMonsterClick?.Invoke());
        }
        MonsterAnimator.runtimeAnimatorController = stats.Monster.RuntimeAnimator;
        if (isPlayerMonster == true)
        {
            MonsterAnimator.SetFloat(IS_PLAYER_PARTY, 1);
        }
        gameObject.SetActive(false);
    }
    public void ApplyAnimatorParams()
    {
        MonsterAnimator.SetFloat(IS_PLAYER_PARTY, IsPlayerMonster ? 1f : 0f);
    }
    public void SetTargetActive(bool value) => TargetActive.SetActive(value);
    public void OnAnimationEnd(bool result) => IsAnimationDone?.Invoke(result);
    public async Task WaitForHitFrame(string animator)
    {
        _tcs = new TaskCompletionSource<bool>();
        void OnHit(bool value)
        {
            _tcs?.TrySetResult(value);
        }
        IsAnimationDone += OnHit;
        try
        {
            MonsterAnimator.ResetTrigger(animator);
            MonsterAnimator.SetTrigger(animator);
            await _tcs.Task;
        }
        finally
        {
            IsAnimationDone -= OnHit;
        }
    }

}