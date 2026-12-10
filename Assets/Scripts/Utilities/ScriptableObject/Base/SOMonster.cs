using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "New Monster", menuName = "Character/Monster")]
public class SOMonster : ScriptableObject
{
    public string ID;
    public string Name;
    public Sprite FrontImage;
    public Sprite BackImage;
    public int HPPerLV;
    public int MPPerLV;
    public int SpeedPerLV;
    public float ExpAward;
    public float GoldAward;
    public List<MonsterDropData> ItemDropTable; 
    public List<SOSkill> Skills = new();
    public RuntimeAnimatorController RuntimeAnimator;
}
[System.Serializable]
public class MonsterDropData
{
    public SOItem item;
    [Range(0f, 1f)]
    public float dropRate;
    public int minAmount;
    public int maxAmount;
}