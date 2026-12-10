using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatResultSlotMonser : MonoBehaviour
{
    [SerializeField] Image Image;
    [SerializeField] TextMeshProUGUI Name;
    [SerializeField] TextMeshProUGUI Level;
    [SerializeField] TextMeshProUGUI Exp;
    [SerializeField] Slider ExpBar;
    [SerializeField] GameObject LevelUpPanel;
    [SerializeField] float fillSpeed = 3f;
    public IEnumerator Setup(CombatSlotMonster monster, ExpSnapshot before, float gained)
    {
        if (monster == null) yield break;

        Image.sprite = monster.Monster.FrontImage;
        Name.text = monster.Monster.Name;
        Exp.text = gained > 0f ? $"+{gained:0} EXP" : "";
        Level.SetText(before.Level.ToString(), before.Level);

        ExpBar.minValue = 0f;
        ExpBar.maxValue = 1f;                          // thanh theo tỉ lệ
        ExpBar.value = before.Exp / before.MaxExp;     // bắt đầu từ vị trí cũ, không phải 0

        float levelUps = monster.Level - before.Level;   // model đã quyết định, UI chỉ đọc
        for (int i = 0; i < levelUps; i++)
        {
            yield return FillTo(1f);
            ExpBar.value = 0f;
            float lv = before.Level + i + 1;
            Level.SetText(lv.ToString(), lv);
            LevelUpPanel.SetActive(true);
        }

        yield return FillTo(monster.CurrentExp / monster.MaxExp);   // đoạn cuối ở cấp mới
    }

    IEnumerator FillTo(float target)
    {
        while (ExpBar.value < target)
        {
            ExpBar.value = Mathf.MoveTowards(ExpBar.value, target, fillSpeed * Time.deltaTime);
            yield return null;
        }
    }
    public void OnChangeExp(float currentExp, float maxExp)
    {
        ExpBar.value = currentExp;
        ExpBar.maxValue = maxExp;
    }
    public void OnChangeLevel(float level)
    {
        Level.SetText(level.ToString(), level);
    }
}