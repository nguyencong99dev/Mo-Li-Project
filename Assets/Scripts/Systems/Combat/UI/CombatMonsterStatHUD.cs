using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.UI;
public class CombatMonsterStatHUD : MonoBehaviour
{
    [SerializeField] private Slider HpBar;
    [SerializeField] private Slider MpBar;
    [SerializeField] private TextMeshProUGUI NameText;
    [SerializeField] private TextMeshProUGUI LevelText;
    [SerializeField] private float FillSpeed = 200f;
    private Coroutine hpCoroutine;
    private Coroutine mpCoroutine;
    public void Setup(MonsterStats stats, bool isPlayerMonster)
    {
        if (stats == null) return;
        else
        {
            stats.OnHPChanged -= OnHpChanged;
            stats.OnMPChanged -= OnMpChanged;
        }

        OnHpChanged(stats.CurrentHP, stats.MaxHP);
        OnMpChanged(stats.CurrentMP, stats.MaxMP);

        stats.OnHPChanged += OnHpChanged;
        stats.OnMPChanged += OnMpChanged;

        NameText.text = stats.Monster.name.ToString();
        LevelText.SetText(stats.Level.ToString(), stats.Level);
        // if (isPlayerMonster) 
        gameObject.SetActive(false);
    }

    public void OnHpChanged(float current, float max)
    {
        if (HpBar == null) return;
        HpBar.maxValue = max;
        if (hpCoroutine != null)
        {
            StopCoroutine(hpCoroutine);
        }
        hpCoroutine = StartCoroutine(SmoothHpDecrease(HpBar, current));
    }

    private IEnumerator SmoothHpDecrease(Slider slider, float targetPoint)
    {
        while (!Mathf.Approximately(slider.value, targetPoint))
        {
            slider.value = Mathf.MoveTowards(slider.value, targetPoint, Time.deltaTime * FillSpeed);
            yield return null;
        }
        slider.value = targetPoint;
    }
    public void OnMpChanged(float current, float max)
    {
        if (MpBar == null) return;
        MpBar.maxValue = max;
        if (HpBar == null) return;
        HpBar.maxValue = max;
        if (mpCoroutine != null)
        {
            StopCoroutine(mpCoroutine);
        }
        mpCoroutine = StartCoroutine(SmoothHpDecrease(MpBar, current));
    }
}